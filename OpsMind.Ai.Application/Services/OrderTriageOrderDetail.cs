using System.Globalization;
using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using OpsMind.Ai.Application.Config;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Contracts.OrderTriage;
using OpsMind.Ai.Application.Models.OrderTraiage;
using OpsMind.Ai.Application.Models.OrderTriage;
using OpsMind.Ai.Models.DTO.OrderTriage;

namespace OpsMind.Ai.Application.Services
{
    public class OrderTriageOrderDetail : IOrderTriageOrderDetail
    {
        private const int MaxModelAttempts = 3;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly ILlmClient _client;
        private readonly IOrderStore _orderStore;
        private readonly ILogger<OrderTriageOrderDetail> _logger;

        public OrderTriageOrderDetail(
            ILlmClient client,
            IOrderStore orderStore,
            ILogger<OrderTriageOrderDetail> logger)
        {
            _client = client;
            _orderStore = orderStore;
            _logger = logger;
        }

        public async Task<OrderTriageResponseDto> getOrderDetail(
            string order_id,
            CancellationToken cancellationToken = default)
        {
            var order = await _orderStore.getOrder(order_id);
            return await GenerateOrderResponseAsync(order, order_id, cancellationToken);
        }

        public async Task<OrderTriageResponseDto> getOrderDetail(
            Guid doc_id,
            string order_id,
            CancellationToken cancellationToken = default)
        {
            var order = await _orderStore.getOrder(doc_id, order_id);
            return await GenerateOrderResponseAsync(order, order_id, cancellationToken);
        }

        private async Task<OrderTriageResponseDto> GenerateOrderResponseAsync(
            OrderDetail? order,
            string order_id,
            CancellationToken cancellationToken)
        {
            if (order is null)
            {
                throw new KeyNotFoundException($"Order '{order_id}' was not found.");
            }

            var isDraft = string.Equals(
                order.agent,
                OrderTriageConfig.RouteMarcus,
                StringComparison.OrdinalIgnoreCase);
            using var activity = OrderTriageTelemetry.ActivitySource.StartActivity(
                isDraft ? "order-triage.draft" : "order-triage.escalate");
            activity?.SetTag("triage.order_id", order.order_id);
            activity?.SetTag("triage.route", order.route_to);
            activity?.SetTag("triage.category", order.issue_type);
            var functionName = isDraft
                ? "draft_customer_reply"
                : "prepare_escalation";
            var orderJson = JsonSerializer.Serialize(order);

            OrderTriageResponseDto? generated;
            string? generatedJson;
            string status;
            string? error;

            if ((order.ResponseModelCallStatus is "ok" or "retried")
                && !string.IsNullOrWhiteSpace(order.GeneratedResponseJson))
            {
                generatedJson = order.GeneratedResponseJson;
                generated = ParseResponse(generatedJson, order.order_id, isDraft, order);
                status = order.ResponseModelCallStatus;
                error = order.ResponseModelCallError;
            }
            else
            {
                (generated, generatedJson, status, error) =
                    await GenerateWithRetryAsync(
                        functionName,
                        orderJson,
                        order.order_id,
                        isDraft,
                        order,
                        cancellationToken);
            }

            order.ResponseModelCallStatus = status;
            order.ResponseModelCallError = error;
            order.GeneratedResponseJson = generatedJson;
            await _orderStore.saveOrder(order);
            activity?.SetTag("triage.response_model_status", status);

            if (generated is null)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "response_generation_fallback");
                _logger.LogError(
                    "Order response generation failed for {OrderId} after {Attempts} attempts. Error: {Error}",
                    order.order_id,
                    MaxModelAttempts,
                    error);
                throw new HttpRequestException(
                    $"Order response generation failed after {MaxModelAttempts} attempts.",
                    null,
                    HttpStatusCode.ServiceUnavailable);
            }

            generated.IsDraft = isDraft;
            generated.customer_tier = order.customer_tier;
            generated.doc_id = order.doc_id;
            generated.issue_category = order.issue_type;
            generated.UserNote = order.text_note;
            generated.route_to = order.route_to;
            generated.status = order.status;
            generated.agent = order.agent;
            generated.order_id = order.order_id;
            generated.priority = order.priority;
            generated.AuditRationale = order.audit_rationale;
            generated.InjectionDetected = order.InjectionDetected;
            generated.MatchedDirective = order.MatchedDirective;
            generated.ModelCallStatus = status;
            generated.ModelCallError = error;

            return generated;
        }

        private async Task<(OrderTriageResponseDto? Response, string? Json, string Status, string? Error)>
            GenerateWithRetryAsync(
                string functionName,
                string orderJson,
                string orderId,
                bool isDraft,
                OrderDetail order,
                CancellationToken cancellationToken)
        {
            string? lastError = null;

            for (var attempt = 1; attempt <= MaxModelAttempts; attempt++)
            {
                using var attemptActivity = OrderTriageTelemetry.ActivitySource.StartActivity(
                    isDraft
                        ? "order-triage.draft-attempt"
                        : "order-triage.escalation-attempt");
                attemptActivity?.SetTag("triage.order_id", orderId);
                attemptActivity?.SetTag("triage.attempt", attempt);
                try
                {
                    var responseJson = await _client.InvokeTriageFunctionAsync(
                        functionName,
                        orderJson,
                        cancellationToken);
                    if (string.IsNullOrWhiteSpace(responseJson))
                    {
                        throw new InvalidOperationException("The response-generation function returned no content.");
                    }

                    var response = ParseResponse(responseJson, orderId, isDraft, order);
                    var status = attempt == 1 ? "ok" : "retried";
                    attemptActivity?.SetTag("triage.response_model_status", status);
                    return (response, responseJson, attempt == 1 ? "ok" : "retried", null);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex) when (attempt < MaxModelAttempts)
                {
                    lastError = ex.Message;
                    attemptActivity?.SetStatus(ActivityStatusCode.Error, ex.GetType().Name);
                    _logger.LogWarning(
                        ex,
                        "Order response generation failed for {OrderId} (attempt {Attempt} of {MaxAttempts}); retrying.",
                        orderId,
                        attempt,
                        MaxModelAttempts);
                    await Task.Delay(
                        TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt)),
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                    attemptActivity?.SetStatus(ActivityStatusCode.Error, ex.GetType().Name);
                    _logger.LogError(
                        ex,
                        "Order response generation failed for {OrderId} after {MaxAttempts} attempts.",
                        orderId,
                        MaxModelAttempts);
                }
            }

            return (null, null, "fallback", lastError);
        }

        private static OrderTriageResponseDto ParseResponse(
            string responseJson,
            string expectedOrderId,
            bool isDraft,
            OrderDetail order)
        {
            if (isDraft)
            {
                var response = JsonSerializer.Deserialize<DraftGenerationResponse>(responseJson, JsonOptions)
                    ?? throw new JsonException("The draft response was empty.");
                ValidateOrderId(response.OrderId, expectedOrderId);
                ValidateDraftRefundPromise(
                    response,
                    order.issue_type,
                    order.text_note);
                return new OrderTriageResponseDto
                {
                    order_id = expectedOrderId,
                    Summary = response.Summary ?? string.Empty,
                    UpNext = response.UpNext ?? string.Empty,
                    priority = response.Priority ?? string.Empty
                };
            }

            var escalation = JsonSerializer.Deserialize<EscalationGenerationResponse>(responseJson, JsonOptions)
                ?? throw new JsonException("The escalation response was empty.");
            ValidateOrderId(escalation.OrderId, expectedOrderId);
            return new OrderTriageResponseDto
            {
                order_id = expectedOrderId,
                Summary = escalation.Summary ?? string.Empty,
                EscalationReason = escalation.EscalationReason ?? string.Empty,
                priority = escalation.Priority ?? string.Empty,
                RedFlags = escalation.RedFlags ?? Array.Empty<string>(),
                ResolveBy = escalation.ResolveBy
            };
        }

        private static void ValidateDraftRefundPromise(
            DraftGenerationResponse response,
            string? issueType,
            string? customerNote)
        {
            var draftText = $"{response.Summary} {response.UpNext}";
            var promisesRefund =
                Regex.IsMatch(
                    draftText,
                    @"\b(refund|reimbursement)\b.{0,40}\b(approved|processed|issued|sent|guaranteed|will be)\b",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
                || Regex.IsMatch(
                    draftText,
                    @"\b(we|i)\s+(have|will)\s+(already\s+)?issued\s+(you\s+)?(a\s+)?(refund|reimbursement)\b",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (!promisesRefund)
            {
                return;
            }

            var returnConditionIsKnown =
                customerNote?.Contains("unopened", StringComparison.OrdinalIgnoreCase) == true
                || customerNote?.Contains("unused", StringComparison.OrdinalIgnoreCase) == true;
            if (!string.Equals(issueType, "refund_request", StringComparison.OrdinalIgnoreCase)
                || !returnConditionIsKnown)
            {
                throw new JsonException(
                    "The draft promises a refund without an eligible refund category and return condition.");
            }
        }

        private static void ValidateOrderId(string? returnedOrderId, string expectedOrderId)
        {
            if (!string.Equals(returnedOrderId, expectedOrderId, StringComparison.OrdinalIgnoreCase))
            {
                throw new JsonException(string.Format(
                    CultureInfo.InvariantCulture,
                    "The response order ID did not match '{0}'.",
                    expectedOrderId));
            }
        }

    }
}

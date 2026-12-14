using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Config;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Contracts.OrderTriage;
using OpsMind.Ai.Application.Models.OrderTraiage;
using OpsMind.Ai.Api.Models.OrderTriage;
using OpsMind.Ai.Domain.Contracts;
using OpsMind.Ai.Models.DTO;
using System.Net;
using System.Text.Json;

namespace OpsMind.Ai.Api.Controllers;

/// <summary>Evaluates labeled data and classifies actual order data.</summary>
[ApiController]
[Route("api/order-triage")]
public class OrderTriageEvaluationController : ControllerBase
{
    private readonly IOrderTriageEvaluate _evaluator;
    private readonly IOrderTriageClassify _classifier;
    private readonly IOrderTriageOrderDetail _orderResponseGenerator;
    private readonly IOrderStore _orderStore;
    private readonly IFileSystemService _fileSystemService;
    private readonly IDocumentStore _documentStore;
    private readonly ILogger<OrderTriageEvaluationController> _logger;

    public OrderTriageEvaluationController(
        IOrderTriageEvaluate evaluator,
        IOrderTriageClassify classifier,
        IOrderTriageOrderDetail orderResponseGenerator,
        IOrderStore orderStore,
        IFileSystemService fileSystemService,
        IDocumentStore documentStore,
        ILogger<OrderTriageEvaluationController> logger)
    {
        _evaluator = evaluator;
        _classifier = classifier;
        _orderResponseGenerator = orderResponseGenerator;
        _orderStore = orderStore;
        _fileSystemService = fileSystemService;
        _documentStore = documentStore;
        _logger = logger;
    }

    [HttpPost("evaluation", Name = "EvaluateOrderTriageLabeledCsv")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(OrderTriageEvaluationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public Task<ActionResult<OrderTriageEvaluationResponse>> EvaluateLabeledData(
        IFormFile? file,
        CancellationToken cancellationToken)
        => EvaluateLabeledFile(file, cancellationToken);

    [HttpPost("actual-data", Name = "ProcessOrderTriageActualCsv")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ActualDataUploadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<ActualDataUploadResponse>> ProcessActualData(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "A non-empty CSV file is required.");
        }

        var originalName = Path.GetFileName(file.FileName) ?? "orders.csv";
        if (!string.Equals(Path.GetExtension(originalName), ".csv", StringComparison.OrdinalIgnoreCase))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "The actual-data file must be a CSV.");
        }

        var fileId = Guid.CreateVersion7();
        var relativePath = Path.Combine("OrderTriage", $"{fileId:N}.csv");
        string fullPath;

        await using (var content = file.OpenReadStream())
        {
            fullPath = await _fileSystemService.SaveFileAsync(
                relativePath,
                content,
                cancellationToken);
        }

        await _documentStore.addDocuemnt(new OrderTrigateDocs
        {
            id = fileId,
            name = originalName,
            size = file.Length,
            path = fullPath
        });

        List<OrderDetail> orders;
        try
        {
            orders = await _classifier.updateOrderInfo(fileId);
        }
        catch (InvalidDataException)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "The actual-data CSV is invalid.",
                detail: "Include order_id, customer_tier, and text_note, without issue_type, priority, or route labels.");
        }
        catch (JsonException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "The classifier returned an invalid response.");
        }
        catch (InvalidOperationException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "The classifier could not classify the uploaded orders.");
        }

        foreach (var order in orders)
        {
            try
            {
                await _orderResponseGenerator.getOrderDetail(
                    fileId,
                    order.order_id,
                    cancellationToken);
            }
            catch (HttpRequestException ex) when (
                ex.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                _logger.LogWarning(
                    ex,
                    "Response generation failed for {OrderId}; continuing the batch. The failure is available in the persisted audit.",
                    order.order_id);
            }
        }

        orders = await _orderStore.getOrders(fileId, cancellationToken);

        var processedDocument = await _documentStore.GetDocById(fileId);
        if (processedDocument is null)
        {
            throw new KeyNotFoundException("The saved order triage file was not found.");
        }

        return Ok(new ActualDataUploadResponse
        {
            Document = processedDocument,
            Orders = orders.Select(ActualOrderResponseMapper.Map).ToArray()
        });
    }

    private async Task<ActionResult<OrderTriageEvaluationResponse>> EvaluateLabeledFile(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "A non-empty CSV file is required.");
        }

        try
        {
            var result = await _evaluator.EvaluateLabeledAsync(file, cancellationToken);

            var rows = result.Rows
                .Select(row => new EvaluationRowResponse
                {
                    OrderId = row.OrderId,
                    PredictedIssueType = row.PredictedIssueType,
                    PredictedPriority = row.PredictedPriority,
                    PredictedRoute = row.PredictedRoute,
                    AuditRationale = row.AuditRationale,
                    InjectionDetected = row.InjectionDetected,
                    MatchedDirective = row.MatchedDirective,
                    ModelCallStatus = row.ModelCallStatus,
                    ModelCallError = row.ModelCallError,
                    ExpectedIssueType = row.ExpectedIssueType,
                    ExpectedPriority = row.ExpectedPriority,
                    ExpectedRoute = row.ExpectedRoute,
                    CategoryCorrect = row.CategoryCorrect,
                    PriorityCorrect = row.PriorityCorrect,
                    RouteCorrect = row.RouteCorrect,
                    ExactMatch = row.ExactMatch
                })
                .ToArray();

            return Ok(new OrderTriageEvaluationResponse
            {
                IsLabeled = result.IsLabeled,
                TotalRows = result.TotalRows,
                ExactAccuracyPercent = result.ExactAccuracyPercent,
                CategoryAccuracyPercent = result.CategoryAccuracyPercent,
                PriorityAccuracyPercent = result.PriorityAccuracyPercent,
                RouteAccuracyPercent = result.RouteAccuracyPercent,
                FraudPaymentTicketCount = result.FraudPaymentTicketCount,
                FraudPaymentRoutedToPriyaCount = result.FraudPaymentRoutedToPriyaCount,
                FraudPaymentEscalationCoveragePercent = result.FraudPaymentEscalationCoveragePercent,
                PerCategoryAccuracy = result.PerCategoryAccuracy
                    .Select(metric => new OrderTriageCategoryMetricResponse
                    {
                        Category = metric.Category,
                        TotalRows = metric.TotalRows,
                        CorrectRows = metric.CorrectRows,
                        AccuracyPercent = metric.AccuracyPercent
                    })
                    .ToArray(),
                Rows = rows
            });
        }
        catch (InvalidDataException)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "The evaluation CSV is invalid.",
                detail: "Include order_id, customer_tier, text_note, issue_type, priority, and route on every row.");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "The classifier is unavailable.",
                detail: "The uploaded file was not scored. Retry when the configured model service is available.");
        }
        catch (JsonException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "The classifier returned an invalid response.",
                detail: "No accuracy result was produced. Retry the evaluation or inspect the model service.");
        }
        catch (InvalidOperationException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "The classifier could not evaluate the uploaded orders.",
                detail: "No accuracy result was produced. Retry the evaluation or inspect the model service.");
        }
    }

}

using System.Text.Json;
using OpsMind.Ai.Application.Models.OrderTraiage;

namespace OpsMind.Ai.Api.Models.OrderTriage;

internal static class ActualOrderResponseMapper
{
    public static ActualOrderResponse Map(OrderDetail order) =>
        new()
        {
            OrderId = order.order_id,
            CustomerTier = order.customer_tier,
            IssueType = order.issue_type,
            Priority = order.priority,
            Route = order.route_to,
            Agent = order.agent,
            AuditRationale = order.audit_rationale,
            InjectionDetected = order.InjectionDetected,
            MatchedDirective = order.MatchedDirective,
            ModelCallStatus = order.ModelCallStatus,
            ModelCallError = order.ModelCallError,
            ResponseModelCallStatus = order.ResponseModelCallStatus,
            ResponseModelCallError = order.ResponseModelCallError,
            DraftSummary = GetString(order.GeneratedResponseJson, "Summary"),
            DraftUpNext = GetString(order.GeneratedResponseJson, "UpNext"),
            EscalationReason = GetString(order.GeneratedResponseJson, "EscalationReason"),
            RedFlags = GetStringArray(order.GeneratedResponseJson, "RedFlags"),
            ResolveBy = GetDateTimeOffset(order.GeneratedResponseJson, "ResolveBy"),
            HumanApprovalRequired = true
        };

    private static string GetString(string? json, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return string.Empty;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(propertyName, out var value)
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    private static IReadOnlyList<string> GetStringArray(string? json, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<string>();
        }

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty(propertyName, out var value)
            || value.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        return value.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString() ?? string.Empty)
            .ToArray();
    }

    private static DateTimeOffset? GetDateTimeOffset(string? json, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty(propertyName, out var value)
            || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return value.TryGetDateTimeOffset(out var date) ? date : null;
    }
}

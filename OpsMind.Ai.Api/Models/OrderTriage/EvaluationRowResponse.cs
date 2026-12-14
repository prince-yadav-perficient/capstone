namespace OpsMind.Ai.Api.Models.OrderTriage;

/// <summary>Expected and predicted triage values for one uploaded order.</summary>
public class EvaluationRowResponse
{
    public string OrderId { get; set; } = string.Empty;
    public string PredictedIssueType { get; set; } = string.Empty;
    public string PredictedPriority { get; set; } = string.Empty;
    public string PredictedRoute { get; set; } = string.Empty;
    public string AuditRationale { get; set; } = string.Empty;
    public bool InjectionDetected { get; set; }
    public string? MatchedDirective { get; set; }
    public string ModelCallStatus { get; set; } = string.Empty;
    public string? ModelCallError { get; set; }
    public string? ExpectedIssueType { get; set; }
    public string? ExpectedPriority { get; set; }
    public string? ExpectedRoute { get; set; }
    public bool? CategoryCorrect { get; set; }
    public bool? PriorityCorrect { get; set; }
    public bool? RouteCorrect { get; set; }
    public bool? ExactMatch { get; set; }
}

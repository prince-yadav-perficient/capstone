namespace OpsMind.Ai.Application.Models.OrderTriage;

public sealed class OrderTriageEvaluationResult
{
    public bool IsLabeled { get; set; }
    public int TotalRows { get; set; }
    public double? ExactAccuracyPercent { get; set; }
    public double? CategoryAccuracyPercent { get; set; }
    public double? PriorityAccuracyPercent { get; set; }
    public double? RouteAccuracyPercent { get; set; }
    public int FraudPaymentTicketCount { get; set; }
    public int FraudPaymentRoutedToPriyaCount { get; set; }
    public double? FraudPaymentEscalationCoveragePercent { get; set; }
    public IReadOnlyList<OrderTriageCategoryMetric> PerCategoryAccuracy { get; set; }
        = Array.Empty<OrderTriageCategoryMetric>();
    public IReadOnlyList<OrderTriageEvaluationRow> Rows { get; set; }
        = Array.Empty<OrderTriageEvaluationRow>();
}

public sealed class OrderTriageCategoryMetric
{
    public string Category { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int CorrectRows { get; set; }
    public double? AccuracyPercent { get; set; }
}

public sealed class OrderTriageEvaluationRow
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

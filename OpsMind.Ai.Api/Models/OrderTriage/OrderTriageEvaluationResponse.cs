namespace OpsMind.Ai.Api.Models.OrderTriage;

/// <summary>Accuracy metrics and per-order results from an uploaded CSV.</summary>
public class OrderTriageEvaluationResponse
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
    public IReadOnlyList<OrderTriageCategoryMetricResponse> PerCategoryAccuracy { get; set; }
        = Array.Empty<OrderTriageCategoryMetricResponse>();
    public IReadOnlyList<EvaluationRowResponse> Rows { get; set; }
        = Array.Empty<EvaluationRowResponse>();
}

/// <summary>Category-level classification accuracy for a labeled evaluation.</summary>
public class OrderTriageCategoryMetricResponse
{
    public string Category { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int CorrectRows { get; set; }
    public double? AccuracyPercent { get; set; }
}

using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Api.Models.OrderTriage;

/// <summary>Stored document metadata and classified orders from an actual-data upload.</summary>
public class ActualDataUploadResponse
{
    public DocumentStoreDto Document { get; set; } = new();
    public IReadOnlyList<ActualOrderResponse> Orders { get; set; } = Array.Empty<ActualOrderResponse>();
}

/// <summary>Classification and audit details for one uploaded order.</summary>
public class ActualOrderResponse
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerTier { get; set; } = string.Empty;
    public string IssueType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string? Agent { get; set; }
    public string AuditRationale { get; set; } = string.Empty;
    public bool InjectionDetected { get; set; }
    public string? MatchedDirective { get; set; }
    public string ModelCallStatus { get; set; } = string.Empty;
    public string? ModelCallError { get; set; }
    public string ResponseModelCallStatus { get; set; } = "not_requested";
    public string? ResponseModelCallError { get; set; }
    public string DraftSummary { get; set; } = string.Empty;
    public string DraftUpNext { get; set; } = string.Empty;
    public string EscalationReason { get; set; } = string.Empty;
    public IReadOnlyList<string> RedFlags { get; set; } = Array.Empty<string>();
    public DateTimeOffset? ResolveBy { get; set; }
    public bool? HumanApprovalRequired { get; set; }
}

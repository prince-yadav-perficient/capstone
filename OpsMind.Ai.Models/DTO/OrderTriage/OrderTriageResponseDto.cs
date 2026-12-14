using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OpsMind.Ai.Models.DTO.OrderTriage
{
    public class OrderTriageResponseDto
    {
        public bool IsDraft { get; set; } = true;
        public string UserNote { get; set; } = string.Empty;
        public Guid doc_id { get; set; }
        public string issue_category { get; set; } = "";
        public string? priority { get; set; }
        public string? route_to { get; set; }
        public string? agent { get; set; }
        public string order_id { get; set; } = "";
        public string customer_tier { get; set; } = "";
        public string text_note { get; set; } = "";
        public string status { get; set; } = "";
        public string Summary { get; init; } = string.Empty;
        public string EscalationReason { get; init; } = string.Empty;
        public IReadOnlyList<string> RedFlag { get; init; } = Array.Empty<string>();
        public string UpNext { get; init; } = string.Empty;
        public DateTimeOffset? ResolveBy { get; init; }
        public IReadOnlyList<string> RedFlags { get; init; } = Array.Empty<string>();
        public string AuditRationale { get; set; } = string.Empty;
        public bool InjectionDetected { get; set; }
        public string? MatchedDirective { get; set; }
        public string ModelCallStatus { get; set; } = "not_requested";
        public string? ModelCallError { get; set; }
    }
}
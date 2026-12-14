using CsvHelper;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace OpsMind.Ai.Application.Models.OrderTraiage
{
    [CsvRecord]
    public partial class OrderRow
    {
        [CsvColumn("order_id")]
        public string order_id { get; set; } = "";
        [CsvColumn("customer_tier")]
        public string customer_tier { get; set; } = "";
        [CsvColumn("text_note")]
        public string text_note { get; set; } = "";
        [CsvColumn("status", Optional = true)]
        public string status { get; set; } = "";
        [CsvColumn("issue_type", Optional = true)]
        public string issue_type { get; set; } = "";
        [CsvColumn("priority", Optional = true)]
        public string priority { get; set; } = "";
        [CsvColumn("route", Optional = true)]
        public string route_to { get; set; } = "";
    }

    public class OrderDetail : OrderRow
    {
        public Guid doc_id { get; set; }
        // public string issue_category { get; set; } = "";
        public string? agent { get; set; }
        [JsonIgnore]
        public string audit_rationale { get; set; } = "";
        public bool InjectionDetected { get; set; }
        public string? MatchedDirective { get; set; }
        public string ModelCallStatus { get; set; } = "ok"; 
        public string? ModelCallError { get; set; }
        public string ResponseModelCallStatus { get; set; } = "not_requested";
        public string? ResponseModelCallError { get; set; }
        [JsonIgnore]
        public string? GeneratedResponseJson { get; set; }
    }



    public class OrderClassification
    {
        public string order_id { get; set; } = "";
        public string issue_type { get; set; } = "";
    }

    public class OrderNoteResponse
    {
        public List<OrderClassification> items { get; set; } = new();
    }
}
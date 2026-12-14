using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpsMind.Ai.Application.Models.OrderTraiage;

namespace OpsMind.Ai.Application.Models.OrderTriage
{
    public class OrderTriageDto
    {
        public List<string> issue_category { get; set; } = new List<string>();
        public string? priority { get; set; }
        public string? route_to { get; set; }
    }
}
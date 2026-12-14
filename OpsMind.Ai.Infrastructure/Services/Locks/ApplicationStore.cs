using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpsMind.Ai.Application.Models.OrderTraiage;
using OpsMind.Ai.Models.DTO;
using OpsMind.Ai.Models.DTO.OrderTriage;

namespace OpsMind.Ai.Infrastructure.Services.Locks
{
    public static class ApplicationStore
    {
        public static Dictionary<Guid,DocumentStoreDto> DocumentStore = new ();
        public static List<OrderDetail> OrderStore = new();
    }
}
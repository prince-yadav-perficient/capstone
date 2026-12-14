using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpsMind.Ai.Application.Models.OrderTraiage;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IOrderTriageClassify
    {
        Task<List<OrderDetail>> updateOrderInfo(Guid fileId);
        Task GetOrderDetail(string filepath);
    }
}
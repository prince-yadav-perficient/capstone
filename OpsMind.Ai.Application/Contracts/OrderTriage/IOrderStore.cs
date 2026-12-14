using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpsMind.Ai.Application.Models.OrderTraiage;
using OpsMind.Ai.Models.DTO.OrderTriage;

namespace OpsMind.Ai.Application.Contracts.OrderTriage
{
    public interface IOrderStore
    {
        Task<OrderDetail?> getOrder(string orderId);
        Task<OrderDetail?> getOrder(Guid docId, string orderId);
        Task<List<OrderDetail>> getOrders(Guid docId, CancellationToken cancellationToken = default);
        Task saveOrder(OrderDetail orderDetail);
        Task saveOrder(List<OrderDetail> orderDetail);
    }
}
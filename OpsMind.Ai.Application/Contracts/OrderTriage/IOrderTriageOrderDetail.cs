using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpsMind.Ai.Models.DTO.OrderTriage;

namespace OpsMind.Ai.Application.Contracts.OrderTriage
{
    public interface IOrderTriageOrderDetail
    {
        Task<OrderTriageResponseDto> getOrderDetail(
            string order_id,
            CancellationToken cancellationToken = default);
        Task<OrderTriageResponseDto> getOrderDetail(
            Guid doc_id,
            string order_id,
            CancellationToken cancellationToken = default);
    }
}
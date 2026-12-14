using Microsoft.EntityFrameworkCore;
using OpsMind.Ai.Application.Contracts.OrderTriage;
using OpsMind.Ai.Application.Models.OrderTraiage;
using OpsMind.Ai.Infrastructure.Persistence.Contexts;
using OpsMind.Ai.Infrastructure.Persistence.Entities;

namespace OpsMind.Ai.Infrastructure.Services
{
    public class OrderStore : IOrderStore
    {
        private readonly MongoContext _context;

        public OrderStore(MongoContext context)
        {
            _context = context;
        }

        public async Task<OrderDetail?> getOrder(string orderId)
        {
            var order = await _context.orderTriageOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.OrderId == orderId);

            return order is null ? null : ToOrderDetail(order);
        }

        public async Task<OrderDetail?> getOrder(Guid docId, string orderId)
        {
            var order = await _context.orderTriageOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.DocumentId == docId && item.OrderId == orderId);

            return order is null ? null : ToOrderDetail(order);
        }

        public async Task<List<OrderDetail>> getOrders(
            Guid docId,
            CancellationToken cancellationToken = default)
        {
            var orders = await _context.orderTriageOrders
                .AsNoTracking()
                .Where(item => item.DocumentId == docId)
                .ToListAsync(cancellationToken);

            return orders.Select(ToOrderDetail).ToList();
        }

        public async Task saveOrder(OrderDetail orderDetail)
        {
            await saveOrder(new List<OrderDetail> { orderDetail });
        }

        public async Task saveOrder(List<OrderDetail> orderDetail)
        {
            if (orderDetail.Count == 0)
            {
                return;
            }

            var documentId = orderDetail[0].doc_id;
            var existingOrders = await _context.orderTriageOrders
                .Where(item => item.DocumentId == documentId)
                .ToListAsync();

            foreach (var order in orderDetail)
            {
                var existing = existingOrders.FirstOrDefault(item =>
                    string.Equals(item.OrderId, order.order_id, StringComparison.OrdinalIgnoreCase));

                if (existing is null)
                {
                    existing = new OrderTriageOrderDbo();
                    await _context.orderTriageOrders.AddAsync(existing);
                }

                CopyToDbo(order, existing);
            }

            await _context.SaveChangesAsync();
        }

        private static OrderDetail ToOrderDetail(OrderTriageOrderDbo order)
        {
            return new OrderDetail
            {
                doc_id = order.DocumentId,
                order_id = order.OrderId,
                customer_tier = order.CustomerTier,
                text_note = order.TextNote,
                status = order.Status,
                issue_type = order.IssueType,
                priority = order.Priority,
                route_to = order.RouteTo,
                agent = order.Agent,
                audit_rationale = order.AuditRationale,
                InjectionDetected = order.InjectionDetected,
                MatchedDirective = order.MatchedDirective,
                ModelCallStatus = order.ModelCallStatus,
                ModelCallError = order.ModelCallError,
                ResponseModelCallStatus = order.ResponseModelCallStatus ?? "not_requested",
                ResponseModelCallError = order.ResponseModelCallError,
                GeneratedResponseJson = order.GeneratedResponseJson
            };
        }

        private static void CopyToDbo(OrderDetail order, OrderTriageOrderDbo document)
        {
            document.DocumentId = order.doc_id;
            document.OrderId = order.order_id;
            document.CustomerTier = order.customer_tier;
            document.TextNote = order.text_note;
            document.Status = order.status;
            document.IssueType = order.issue_type;
            document.Priority = order.priority;
            document.RouteTo = order.route_to;
            document.Agent = order.agent;
            document.AuditRationale = order.audit_rationale;
            document.InjectionDetected = order.InjectionDetected;
            document.MatchedDirective = order.MatchedDirective;
            document.ModelCallStatus = order.ModelCallStatus;
            document.ModelCallError = order.ModelCallError;
            document.ResponseModelCallStatus = order.ResponseModelCallStatus;
            document.ResponseModelCallError = order.ResponseModelCallError;
            document.GeneratedResponseJson = order.GeneratedResponseJson;
        }
    }
}
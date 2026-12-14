using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Contracts.OrderTriage;
using OpsMind.Ai.Api.Models.OrderTriage;
using OpsMind.Ai.Models.DTO.OrderTriage;

namespace OpsMind.Ai.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class OrderTriageController : ControllerBase
    {
        private IOrderTriageClassify _orderTraiage;
        private IOrderTriageOrderDetail _orderTriageOrderDetail;
        private IDocumentStore _documentStore;
        private IOrderStore _orderStore;

        public OrderTriageController(
            IOrderTriageClassify orderTraiage,
            IOrderTriageOrderDetail orderTriageOrderDetail,
            IDocumentStore documentStore,
            IOrderStore orderStore
            )
        {
            _orderTraiage = orderTraiage; 
            _orderTriageOrderDetail = orderTriageOrderDetail;
            _documentStore = documentStore;
            _orderStore = orderStore;
        }

        [HttpGet("getAllFiles", Name = "GetOrderTriageDocuments")]
        public async Task<IActionResult> getAllFiles()
        {
            var ai_res = await _documentStore.GetAllDocuments("order_trigate");
            return Ok(ai_res);
        }

        [HttpGet("getOrderDetail", Name = "ClassifyOrderTriageDocument")]
        public async Task<IActionResult> getOrders(Guid fileId)
        {
            var ai_res = await _orderTraiage.updateOrderInfo(fileId);
            return Ok(ai_res);
        }

        [HttpGet("getOrderDetailById", Name = "GetOrderTriageResponseById")]
        [ProducesResponseType(typeof(OrderTriageResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> getOrdersById(
            string orderId,
            Guid? fileId,
            CancellationToken cancellationToken)
        {
            try
            {
                var ai_res = fileId.HasValue
                    ? await _orderTriageOrderDetail.getOrderDetail(fileId.Value, orderId, cancellationToken)
                    : await _orderTriageOrderDetail.getOrderDetail(orderId, cancellationToken);
                return Ok(ai_res);
            }
            catch (KeyNotFoundException)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "The order was not found.");
            }
            catch (HttpRequestException)
            {
                return Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "The order response could not be generated.",
                    detail: "The failed model-call status and reason are recorded with the order audit.");
            }
        }

        [HttpGet("audit/{fileId:guid}", Name = "DownloadOrderTriageAudit")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IReadOnlyList<ActualOrderResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadAudit(
            Guid fileId,
            CancellationToken cancellationToken)
        {
            var orders = await _orderStore.getOrders(fileId, cancellationToken);
            if (orders.Count == 0)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "No triage audit records were found for this document.");
            }

            var auditRows = orders.Select(ActualOrderResponseMapper.Map).ToArray();

            var content = JsonSerializer.SerializeToUtf8Bytes(auditRows);
            return File(
                content,
                "application/json",
                $"order-triage-audit-{fileId:N}.json");
        }

    }
}
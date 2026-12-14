using Microsoft.AspNetCore.Http;
using OpsMind.Ai.Application.Models.OrderTriage;

namespace OpsMind.Ai.Application.Contracts.OrderTriage
{
    public interface IOrderTriageEvaluate
    {
        Task<OrderTriageEvaluationResult> EvaluateLabeledAsync(
            IFormFile file,
            CancellationToken cancellationToken);

        Task<OrderTriageEvaluationResult> ProcessActualDataAsync(
            IFormFile file,
            CancellationToken cancellationToken);
    }
}
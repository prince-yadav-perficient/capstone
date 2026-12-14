using Microsoft.Extensions.DependencyInjection;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Contracts.OrderTriage;
using OpsMind.Ai.Application.Services;

namespace OpsMind.Ai.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAiApplication(this IServiceCollection services)
        {
            services.AddScoped<IOrderTriageOrderDetail,OrderTriageOrderDetail>();
            services.AddScoped<IOrderTriageClassify,OrderTriageClassify>();
            services.AddScoped<IOrderTriageEvaluate,OrderTriageClassify>();
            services.AddScoped<IAgentService, AgentService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IRagService, RagService>();
            return services;
        }
    }
}

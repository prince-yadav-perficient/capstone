using Microsoft.Extensions.DependencyInjection;
using OpsMind.Ai.Domain.Contracts;

namespace OpsMind.Ai.Domain.Tools
{
    public static class ToolRegistry
    {
        private static readonly Type[] _tools = new Type[]
        {
            typeof(WeatherTool),
            typeof(CalculatorTool),
            typeof(CurrencyTool),
            typeof(FileSystemTool)

        };

        public static IServiceCollection AddAgentTools(this IServiceCollection services)
        {
            foreach (var toolType in _tools)
            {
                services.AddScoped(toolType);

                services.AddScoped(typeof(IAgentTool), serviceProvider =>
                    (IAgentTool)serviceProvider.GetRequiredService(toolType)
                );
            }
            return services;
        }

        public static IEnumerable<IAgentTool> ResolveAll(IServiceProvider serviceProvider)
        {
            return _tools.Select(t => (IAgentTool)serviceProvider.GetRequiredService(t));
        }

        public static IReadOnlyList<Type> Types => _tools;


    }
}

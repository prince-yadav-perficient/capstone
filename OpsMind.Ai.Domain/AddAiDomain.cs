using Microsoft.Extensions.DependencyInjection;
using OpsMind.Ai.Domain.Tools;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpsMind.Ai.Domain
{
    public static class AddAiDomain
    {
        public static IServiceCollection AddAgentTool(this IServiceCollection service)
        {
            service.AddAgentTools();
            return service;
        }
    }
}

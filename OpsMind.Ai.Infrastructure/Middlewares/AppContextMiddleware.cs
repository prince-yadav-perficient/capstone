using Microsoft.AspNetCore.Http;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Models;

namespace OpsMind.Ai.Infrastructure.Middlewares
{
    public class AppContextMiddleware
    {
        private readonly RequestDelegate _next;

        public AppContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAppContext<AppUserDetail> ctx)
        {

            ctx.Set(new AppUserDetail());
            await _next(context);
        }
    }
}

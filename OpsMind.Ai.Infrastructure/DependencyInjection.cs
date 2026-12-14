
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Models;
using OpsMind.Ai.Domain.Contracts;
using OpsMind.Ai.Infrastructure.Options;
using OpsMind.Ai.Infrastructure.Persistence;
using OpsMind.Ai.Infrastructure.Persistence.Contexts;
using OpsMind.Ai.Infrastructure.Services;
using OpsMind.Ai.Infrastructure.Services.Llm.Portkey;
using OpsMind.Ai.Application.Contracts.OrderTriage;

namespace OpsMind.Ai.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddAiInfrastructure(this IServiceCollection service, IConfiguration config)
    {
        var pgConnectionstring = config.GetConnectionString("pgConnection");
        var mongoConnectionstring = config.GetConnectionString("mongoConnection");
        var cosmosDbName = config.GetSection("cosmosDb");

        service.AddDbContext<PgContext>(options =>
        {
            options.UseNpgsql(pgConnectionstring, o => o.UseVector());
        });
        service.AddDbContext<MongoContext>(options =>
        {
            options.UseMongoDB(mongoConnectionstring, "assistant");
        });

        service.Configure<PortKeyOptions>(config.GetSection(PortKeyOptions.SectionName));
        service.Configure<FileSystemOptions>(config.GetSection(FileSystemOptions.SectionName));

        service.AddScoped<IAppContext<AppUserDetail>, RequestContext<AppUserDetail>>();
        service.AddScoped<IDocumentStore,DocumentStore>();
        service.AddScoped<IOrderStore,OrderStore>();

        service.AddScoped<ILlmClient, PortkeyLlmClient>();
        service.AddScoped<IEmbeddingClient, PortkeyEmbeddingClient>();
        //service.AddScoped<ILlmClient, OllamaLlmClient>();
        service.AddScoped<IFileSystemService, FileSystemService>();
        service.AddScoped<IProductRepository, ProductRepository>();
        return service;
    }

    public static IServiceCollection AddSessionStore(this IServiceCollection service) =>
        service.AddScoped<IChatStore, ChatStore>();
}

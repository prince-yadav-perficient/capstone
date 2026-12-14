using OpsMind.Ai.Application;
using OpsMind.Ai.Domain;
using OpsMind.Ai.Infrastructure;
using OpsMind.Ai.Infrastructure.Middlewares;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 104_857_600; // 100 MB
});

//Add infrastructure
builder.Services.AddAiInfrastructure(builder.Configuration);
builder.Services.AddSessionStore();
builder.Services.AddAgentTool();
builder.Services.AddAiApplication();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddCors((cors) =>
{
    cors.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

var orderTriageActivityListener = new ActivityListener
{
    ShouldListenTo = source => source.Name == OpsMind.Ai.Application.Services.OrderTriageTelemetry.SourceName,
    Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
        ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = activity =>
    {
        var logger = app.Services
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("OrderTriageTrace");
        var tags = string.Join(
            ", ",
            activity.TagObjects.Select(tag => $"{tag.Key}={tag.Value}"));
        logger.LogInformation(
            "Triage trace {TraceId} span {SpanId} parent {ParentSpanId} {OperationName} completed in {DurationMilliseconds}ms. Tags: {Tags}",
            activity.TraceId,
            activity.SpanId,
            activity.ParentSpanId,
            activity.OperationName,
            activity.Duration.TotalMilliseconds,
            tags);
    }
};
ActivitySource.AddActivityListener(orderTriageActivityListener);
app.Lifetime.ApplicationStopped.Register(orderTriageActivityListener.Dispose);

app.UseCors();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<AppContextMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

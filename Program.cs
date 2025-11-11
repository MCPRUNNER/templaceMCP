using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using templateMCP.Configuration;
using templateMCP.Extensions;
using templateMCP.Interfaces;
using templateMCP.Tools;
using templateMCP.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Ensure Logs directory exists
var logsDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
if (!Directory.Exists(logsDirectory))
{
    Directory.CreateDirectory(logsDirectory);
}

// Get transport type from environment variable
var transportType = Environment.GetEnvironmentVariable("TEMPLATE_MCP_TRANSPORT") ?? "Http";

// Configure Serilog using the logging configuration service
var loggingConfigService = new LoggingConfigurationService();
Log.Logger = loggingConfigService.ConfigureLogger(builder.Configuration, transportType, logsDirectory);

builder.Host.UseSerilog();

// Add MCP services based on transport type
if (transportType.Equals("Http", StringComparison.OrdinalIgnoreCase))
{
    Log.Information("Using HTTP transport for MCP server.");
    builder.Services.AddMcpServer().WithHttpTransport()
        .WithTools<SampleTools>();
}
else if (transportType.Equals("Stdio", StringComparison.OrdinalIgnoreCase))
{
    Log.Information("Using Stdio transport for MCP server.");
    builder.Services.AddMcpServer().WithStdioServerTransport()
        .WithTools<SampleTools>();
}
else
{
    Log.Error($"Invalid TEMPLATE_MCP_TRANSPORT: {transportType}. Defaulting to HTTP transport.");
    builder.Services.AddMcpServer().WithHttpTransport()
        .WithTools<SampleTools>();
}

// Add application services
builder.Services.AddSingleton<IAppConfigurationProvider, AppConfigurationProvider>();
builder.Services.AddSingleton<ILoggingConfigurationService, LoggingConfigurationService>();
builder.Services.AddTransient<ISampleService, SampleService>();
builder.Services.AddTransient<ISampleTools, SampleTools>();
builder.Services.AddTransient<SampleTools>();

// Add logging
builder.Services.AddLogging();

// Add controllers for JSON-RPC endpoints
builder.Services.AddControllers();

// Add CORS support
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", corsBuilder =>
    {
        var corsConfig = builder.Configuration.GetSection("Cors");
        var origins = corsConfig.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        var methods = corsConfig.GetSection("AllowedMethods").Get<string[]>() ?? Array.Empty<string>();
        var headers = corsConfig.GetSection("AllowedHeaders").Get<string[]>() ?? Array.Empty<string>();
        var exposedHeaders = corsConfig.GetSection("ExposedHeaders").Get<string[]>() ?? Array.Empty<string>();
        var allowCredentials = corsConfig.GetValue<bool>("AllowCredentials");

        corsBuilder
            .WithOrigins(origins)
            .WithMethods(methods)
            .WithHeaders(headers)
            .WithExposedHeaders(exposedHeaders);

        if (allowCredentials)
        {
            corsBuilder.AllowCredentials();
        }
    });
});

var app = builder.Build();

// Global error handling - MUST be first to catch all exceptions
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (OperationCanceledException)
    {
        // Client disconnected or request was cancelled - this is normal, just log it
        Log.Debug("Request cancelled for path {Path}", context.Request.Path);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Unhandled exception occurred");

        // Only modify response if it hasn't started yet
        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"error\": \"An unexpected error occurred. Please try again later.\"}");
        }
    }
});

// Configure the HTTP request pipeline
app.UseCors("CorsPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();

// Add middleware to handle MCP content types
app.Use(async (context, next) =>
{
    // Accept both application/json and text/event-stream for MCP
    if (context.Request.Path.StartsWithSegments("/mcp"))
    {
        // Check if client accepts server-sent events
        var acceptHeader = context.Request.Headers["Accept"].ToString();
        if (acceptHeader.Contains("text/event-stream"))
        {
            context.Response.Headers["Content-Type"] = "text/event-stream";
        }
    }
    await next();
});

// Run the application
app.Lifetime.ApplicationStarted.Register(() => Log.Information("Template MCP Server started"));

if (transportType.Equals("Stdio", StringComparison.OrdinalIgnoreCase))
{
    // In stdio mode, we only want to use the MCP server transport
    var mcpServer = app.Services.GetRequiredService<ModelContextProtocol.Server.IMcpServer>();
    await mcpServer.RunAsync(CancellationToken.None);
}
else
{
    // For HTTP mode, start the web server
    app.MapMcp("/mcp");
    app.Run();
}

// Global logger factory for static classes
public static class LoggerFactory
{
    public static ILoggerFactory Create(Action<ILoggingBuilder> configure)
    {
        return Microsoft.Extensions.Logging.LoggerFactory.Create(configure);
    }
}

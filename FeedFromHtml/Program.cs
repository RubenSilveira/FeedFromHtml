using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using Serilog.Context;
using Serilog.Events;
using System.Reflection;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("FeedFromHtml")]
[assembly: AssemblyDescription("FeedFromHtml")]
[assembly: AssemblyCompany("FeedFromHtml")]
[assembly: AssemblyCopyright("Ruben Silveira")]
[assembly: AssemblyProduct("FeedFromHtml")]
[assembly: Guid("5B13DC7A-3BFD-419B-91A8-591D07E3C87A")]

[assembly: AssemblyVersion("5.26.12.8")]

namespace FeedFromHtml;

internal class Program
{
    private static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddSingleton<IFeedConfigProvider, InCodeFeedConfigProvider>();
        builder.Services.AddScoped<IFeedRetriever, DirectFeedRetriever>();

        builder.Services.AddSerilog((services, loggerConfiguration) =>
            loggerConfiguration
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext());
        
        builder.Services.AddRazorPages();

        builder.Services.Configure<RouteOptions>(options =>
        {
            options.LowercaseUrls = true;
            options.LowercaseQueryStrings = true;
        });

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor |
                ForwardedHeaders.XForwardedProto |
                ForwardedHeaders.XForwardedHost;

            // Trust forwarded headers from any source.
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        builder.WebHost.UseKestrel(option => option.AddServerHeader = false);

        WebApplication app = builder.Build();

        app.UseForwardedHeaders();

        app.Use(async (context, next) =>
        {
            context.Features.Set<HttpRequestExtensionFeature>(new HttpRequestExtensionFeature(context));
            using (LogContext.PushProperty("ClientIp", context.Connection.RemoteIpAddress?.ToString() ?? "unknown"))
            {
                await next(context);
            }
        });

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
        }

        app.UseSerilogRequestLogging(options =>
            options.GetLevel = (_, _, _) => LogEventLevel.Debug);
        app.UseStaticFiles();
        app.MapRazorPages();

        app.Run();
    }
}

using DigisureERP.ReportRenderer.Renderers;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.ReportRenderer;

public static class ReportRendererServiceExtensions
{
    public static IServiceCollection AddReportRenderer(this IServiceCollection services)
    {
        services.AddSingleton<IPdfReportRenderer,   SyncfusionPdfReportRenderer>();
        services.AddSingleton<IExcelReportRenderer, SyncfusionExcelReportRenderer>();
        services.AddSingleton<ITextReportRenderer,  TextReportRendererHelper>();
        services.AddSingleton<IHtmlReportRenderer,  HtmlReportRenderer>();
        services.AddSingleton<IReportRenderer,      ReportHelper>();
        services.AddHostedService<ReportProgressCleanupService>();

        return services;
    }
}

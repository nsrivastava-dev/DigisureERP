using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DigisureERP.UI.Filters;

public class SyncfusionLicenseFilter : IActionFilter
{
    private readonly IConfiguration _config;

    public SyncfusionLicenseFilter(IConfiguration config) => _config = config;

    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Controller is Controller controller)
            controller.ViewData["SyncfusionKey"] = _config["Syncfusion:LicenseKey"] ?? string.Empty;
    }
}

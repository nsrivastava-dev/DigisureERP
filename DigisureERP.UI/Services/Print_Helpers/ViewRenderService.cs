using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace DigisureERP.UI.Services.Print_Helpers
{
    public class ViewRenderService
    {
        private readonly IRazorViewEngine _engine;
        private readonly ITempDataProvider _tempData;
        private readonly IServiceProvider _sp;

        public ViewRenderService(IRazorViewEngine engine, ITempDataProvider tempData, IServiceProvider sp)
        {
            _engine = engine; _tempData = tempData; _sp = sp;
        }

        public async Task<string> RenderAsync<TModel>(string viewPath, TModel model)
        {
            var http = new DefaultHttpContext { RequestServices = _sp };
            var ctx = new ActionContext(http, new RouteData(), new ActionDescriptor());

            var result = _engine.GetView(null, viewPath, true);
            if (!result.Success)
                throw new InvalidOperationException("View not found: " + viewPath);

            using var sw = new StringWriter();
            var viewData = new ViewDataDictionary<TModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

            var viewCtx = new ViewContext(ctx, result.View, viewData,
                new TempDataDictionary(http, _tempData), sw, new HtmlHelperOptions());

            await result.View.RenderAsync(viewCtx);
            return sw.ToString();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

public class ViewRenderService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly ICompositeViewEngine _viewEngine;

    public ViewRenderService(
        IServiceProvider serviceProvider,
        ITempDataProvider tempDataProvider,
        ICompositeViewEngine viewEngine)
    {
        _serviceProvider = serviceProvider;
        _tempDataProvider = tempDataProvider;
        _viewEngine = viewEngine;
    }

    public async Task<string> RenderToStringAsync(Controller controller, string viewName, object model)
    {
        var actionContext = controller.ControllerContext;

        var viewResult = _viewEngine.GetView(null, viewName, false);

        if (!viewResult.Success)
        {
            viewResult = _viewEngine.FindView(actionContext, viewName, false);
        }

        if (!viewResult.Success || viewResult.View == null)
        {
            throw new InvalidOperationException($"Không tìm thấy view: {viewName}");
        }

        await using var sw = new StringWriter();

        var viewDictionary = new ViewDataDictionary(
            new EmptyModelMetadataProvider(),
            new ModelStateDictionary())
        {
            Model = model
        };

        var viewContext = new ViewContext(
            actionContext,
            viewResult.View,
            viewDictionary,
            new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
            sw,
            new HtmlHelperOptions()
        );

        await viewResult.View.RenderAsync(viewContext);

        return sw.ToString();
    }
}
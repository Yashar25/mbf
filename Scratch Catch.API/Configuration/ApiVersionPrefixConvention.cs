namespace Scratch_Catch.API.Configuration;
public class ApiVersionPrefixConvention : IApplicationModelConvention {
    public void Apply (ApplicationModel application) {
        foreach (var controller in application.Controllers) {
            foreach (var selector in controller.Selectors) {
                var routeModel = selector.AttributeRouteModel;
                if (routeModel != null) {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    if (routeModel.Template.Contains("welcome"))
                        routeModel.Template = "api/v{version:apiVersion}/welcome/[controller]";
                    else
                        routeModel.Template = "api/v{version:apiVersion}/[controller]";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                }
            }
        }
    }
}

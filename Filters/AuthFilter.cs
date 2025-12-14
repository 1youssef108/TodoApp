using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoWithSRPAndDIP.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Récupérer le nom du contrôleur et de l'action
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // Ne pas vérifier l'authentification pour la page Login
            if (controllerName == "Todos" && actionName == "Login")
            {
                base.OnActionExecuting(context);
                return;
            }

            // Vérifier si l'utilisateur est connecté
            var login = context.HttpContext.Session.GetString("Login");

            if (string.IsNullOrEmpty(login))
            {
                // Rediriger vers la page de login si pas authentifié
                context.Result = new RedirectToActionResult("Login", "Todos", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
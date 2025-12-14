using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoWithSRPAndDIP.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Récupérer le thème depuis le cookie
            var theme = context.HttpContext.Request.Cookies["UserTheme"];

            // Si pas de cookie, utiliser le thème par défaut "light"
            if (string.IsNullOrEmpty(theme))
            {
                theme = "light";
            }

            // Envoyer le thème au ViewBag pour l'utiliser dans les vues
            var controller = context.Controller as Microsoft.AspNetCore.Mvc.Controller;
            if (controller != null)
            {
                controller.ViewBag.Theme = theme;
            }

            base.OnActionExecuting(context);
        }
    }
}
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoWithSRPAndDIP.Filters
{
    public class LogFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Créer le dossier Logs s'il n'existe pas
            var logsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logsFolder))
            {
                Directory.CreateDirectory(logsFolder);
            }

            // Fichier de log avec la date du jour
            var logFilePath = Path.Combine(logsFolder, $"log_{DateTime.Now:yyyy-MM-dd}.txt");

            // Récupérer les informations
            var dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var login = context.HttpContext.Session.GetString("Login") ?? "Anonymous";
            var controllerName = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            var actionName = context.RouteData.Values["action"]?.ToString() ?? "Unknown";

            // Format du log : Date/Heure - Login User - Nom Contrôleur - Nom Action
            var logEntry = $"{dateTime} - {login} - {controllerName} - {actionName}";

            // Écrire dans le fichier (avec gestion thread-safe)
            try
            {
                File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // En cas d'erreur, on continue sans bloquer l'application
                Console.WriteLine($"Erreur lors de l'écriture du log : {ex.Message}");
            }

            base.OnActionExecuting(context);
        }
    }
}
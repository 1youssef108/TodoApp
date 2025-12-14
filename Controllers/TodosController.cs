using Microsoft.AspNetCore.Mvc;
using TodoWithSRPAndDIP.Filters;
using TodoWithSRPAndDIP.Mappers;
using TodoWithSRPAndDIP.Models;
using TodoWithSRPAndDIP.Services;
using TodoWithSRPAndDIP.ViewModels;

namespace TodoWithSRPAndDIP.Controllers
{
    // ⭐ Appliquer les 3 filtres au niveau du contrôleur
    [AuthFilter]
    [ThemeFilter]
    [LogFilter]
    public class TodosController : Controller
    {
        ISessionManagerService session;

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;

            // Récupérer le login de l'utilisateur pour l'afficher
            ViewBag.UserLogin = HttpContext.Session.GetString("Login");

            return View();
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                // J'ai déjà des todos en session
                list = session.Get<List<Todo>>("todos", HttpContext);
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);
            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

        // ⭐ NOUVELLES ACTIONS POUR LA GESTION DE L'AUTHENTIFICATION ET DU THÈME ⭐

        // GET: Todos/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Todos/Login
        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Validation simple (tu peux améliorer ça plus tard avec une vraie BD)
            if (vm.Username == "admin" && vm.Password == "admin")
            {
                // Enregistrer l'utilisateur en session
                HttpContext.Session.SetString("Login", vm.Username);
                HttpContext.Session.SetString("Role", "Admin");

                return RedirectToAction(nameof(Index));
            }
            else if (vm.Username == "user" && vm.Password == "user")
            {
                HttpContext.Session.SetString("Login", vm.Username);
                HttpContext.Session.SetString("Role", "User");

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Nom d'utilisateur ou mot de passe incorrect");
            return View(vm);
        }

        // GET: Todos/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        // GET: Todos/ChangeTheme?theme=dark
        public IActionResult ChangeTheme(string theme)
        {
            // Enregistrer le thème dans un cookie (valide 30 jours)
            Response.Cookies.Append("UserTheme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30)
            });

            // Rediriger vers la page précédente
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
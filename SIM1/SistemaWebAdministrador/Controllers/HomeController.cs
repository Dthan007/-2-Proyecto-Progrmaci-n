using Microsoft.AspNetCore.Mvc;
using SistemaWebAdministrador.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace SistemaWebAdministrador.Controllers
{
    public class HomeController : Controller
    {

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context) //Validacion de sesion - Si no hay sesion iniciada redirige al login
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IdUsuario")))
            {
                context.Result = RedirectToAction("Login", "Cuenta");
                return;
            }

            base.OnActionExecuting(context);
        }



        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

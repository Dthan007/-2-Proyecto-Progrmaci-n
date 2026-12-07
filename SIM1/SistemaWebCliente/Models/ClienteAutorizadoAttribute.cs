
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SistemaWebClientes.Models
{
    public class ClienteAutorizadoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var idUsuario = context.HttpContext.Session.GetString("IdUsuario");

            if (string.IsNullOrEmpty(idUsuario))
            {
                context.Result = new RedirectToActionResult(
                    "Login",
                    "Cuenta",
                    new { returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString }
                );
            }

            base.OnActionExecuting(context);
        }
    }
}

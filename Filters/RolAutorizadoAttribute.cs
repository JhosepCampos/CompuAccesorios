using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CompuAccesorios.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RolAutorizadoAttribute : ActionFilterAttribute
    {
        private readonly string[] _rolesPermitidos;

        public RolAutorizadoAttribute(params string[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos.Select(r => r.ToUpper()).ToArray();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var usuarioId = session.GetInt32("UsuarioId");
            var rolActual = session.GetString("UsuarioRol")?.ToUpper();
           
            var headers = context.HttpContext.Response.Headers;
            headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            headers["Pragma"] = "no-cache";
            headers["Expires"] = "0";

            if (usuarioId == null || string.IsNullOrEmpty(rolActual))
            {
                context.Result = new RedirectToActionResult("Login", "Usuario", null);
                return;
            }

            if (_rolesPermitidos.Length > 0 && !_rolesPermitidos.Contains(rolActual))
            {
                context.Result = new RedirectToActionResult("Index", "Producto", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}

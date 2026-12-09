using CompuAccesorios.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    [RolAutorizado]
    public class ChatController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.UsuarioActual = HttpContext.Session.GetString("UsuarioNombre");
            return View();
        }
    }
}

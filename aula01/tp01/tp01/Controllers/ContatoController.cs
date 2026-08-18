using Microsoft.AspNetCore.Mvc;
using tp01.Models;

namespace tp01.Controllers
{
    public class ContatoController : Controller
    {
        public IActionResult Index()
        {
            ListaContatosModel modelo = new ListaContatosModel();
            return View(modelo);
        }
    }
}

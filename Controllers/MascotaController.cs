using Microsoft.AspNetCore.Mvc;
using PROGRA_1.Models;

namespace PROGRA_1.Controllers
{
    public class MascotaController : Controller
    {
        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                // Aquí iría la lógica para guardar la mascota
                ViewBag.Mensaje = "Mascota registrada con éxito";
                return View();
            }
            return View(mascota);
        }
    }
}

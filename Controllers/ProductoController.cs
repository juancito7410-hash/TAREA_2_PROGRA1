using Microsoft.AspNetCore.Mvc;
using PROGRA_1.Models;

namespace PROGRA_1.Controllers
{
    public class ProductoController : Controller
    {
        public IActionResult Lista()
        {
            var productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Collar para perro", Precio = 25.5m },
                new Producto { Id = 2, Nombre = "Arena para gato", Precio = 15.0m },
                new Producto { Id = 3, Nombre = "Cama para mascota", Precio = 80.0m }
            };

            return View(productos);
        }
    }
}

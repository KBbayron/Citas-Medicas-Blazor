using Microsoft.AspNetCore.Mvc;
using citas_medicas.Models;

namespace citas_medicas.Controllers
{
    // Este controlador maneja las acciones relacionadas con las citas médicas
    public class CitaController : Controller
    {
        // Muestra la lista de citas en la vista Index
        public IActionResult Index()
        {
            return View(CitaMedica.GetCitas());
        }

        // Abre la vista para crear una nueva cita
        public IActionResult AbrirVistaCrear()
        {
            return View("Crear"); // Vista Crear.cshtml
        }

        // Recibe los datos del formulario y crea la cita
        [HttpPost]
        public IActionResult Crear(CitaMedica cita)
        {
            if (ModelState.IsValid)
            {
                CitaMedica.AddCita(cita); 
                return RedirectToAction("Index"); 
            }

            return View("Crear", cita);
        }

        // Abre la vista para editar una cita existente
        public IActionResult AbrirVistaEditar(int id)
        {
            var cita = CitaMedica.ObtenerCitaPorId(id);
            return View("Editar", cita);
        }

        // Recibe los datos editados y actualiza la cita
        [HttpPost]
        public IActionResult Editar(CitaMedica cita)
        {
            if (ModelState.IsValid)
            {
                CitaMedica.UpdateCita(cita);
                return RedirectToAction("Index");
            }

            return View("Editar", cita);
        }

        // Elimina una cita por su ID
        public IActionResult Eliminar(int id)
        {
            CitaMedica.DeleteCita(id);
            TempData["Mensaje"] = "✅ Cita eliminada correctamente.";
            return RedirectToAction("Index");
        }
    }
}


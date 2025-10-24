using Microsoft.AspNetCore.Mvc;
using SaludCitas.Models;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Controllers
{
    public class AfiliadosController(IAfiliadoService afiliadoService) : Controller
    {
        // GET: /Afiliados
        public async Task<IActionResult> Index()
        {
            var afiliados = await afiliadoService.ObtenerTodosAsync();
            return View(afiliados);
        }

        // GET: /Afiliados/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Afiliados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Afiliado afiliado)
        {
            if (!ModelState.IsValid)
                return View(afiliado);

            await afiliadoService.CrearAsync(afiliado);
            TempData["Mensaje"] = "Afiliado registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Controllers
{
    public class TurnosController(ITurnoService turnoService) : Controller
    {
        [HttpGet]
        public IActionResult Generar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generar(string servicio, int? afiliadoId)
        {
            if (string.IsNullOrEmpty(servicio))
            {
                ViewBag.Error = "Debe seleccionar un servicio.";
                return View();
            }

            var turno = await turnoService.GenerarTurnoAsync(servicio, afiliadoId);
            ViewBag.Mensaje = $"Turno generado exitosamente: #{turno.Numero}";
            return View();
        }

        public async Task<IActionResult> ListaEspera()
        {
            var turnos = await turnoService.ObtenerTurnosEnEsperaAsync();
            return View(turnos);
        }

        [HttpPost]
        public async Task<IActionResult> Siguiente(int funcionarioId)
        {
            var turno = await turnoService.SiguienteTurnoAsync(funcionarioId);

            TempData["Mensaje"] = turno == null
                ? "No hay más turnos en espera."
                : $"Turno #{turno.Numero} llamado.";

            return RedirectToAction("ListaEspera");
        }

        [HttpPost]
        public async Task<IActionResult> Reiniciar()
        {
            await turnoService.ReiniciarTurnosAsync();
            TempData["Mensaje"] = "Los turnos fueron reiniciados correctamente.";
            return RedirectToAction("ListaEspera");
        }

        // ✅ Pantalla Display (TV)
        public async Task<IActionResult> Display()
        {
            var turnoActual = await turnoService.ObtenerTurnoActualAsync();
            var listaEspera = await turnoService.ObtenerTurnosEnEsperaAsync();

            var modelo = new
            {
                TurnoActual = turnoActual,
                EnEspera = listaEspera.Take(5).ToList()
            };

            return View(modelo);
        }
    }
}

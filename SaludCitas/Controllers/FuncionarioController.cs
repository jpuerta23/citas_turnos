using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SaludCitas.Models;
using SaludCitas.Services.Interfaces;

namespace SaludCitas.Controllers
{
    public class FuncionariosController(IFuncionarioService funcionarioService) : Controller
    {
        // GET: /Funcionarios
        public async Task<IActionResult> Index()
        {
            var funcionarios = await funcionarioService.GetAllAsync();
            return View(funcionarios);
        }

        // GET: /Funcionarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Funcionarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Funcionario funcionario)
        {
            if (!ModelState.IsValid)
                return View(funcionario);

            await funcionarioService.CreateAsync(funcionario);
            return RedirectToAction(nameof(Index));
        }
    }
}
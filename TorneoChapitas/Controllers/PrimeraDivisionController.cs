using Microsoft.AspNetCore.Mvc;
using TorneoAmigos.Data;
using TorneoAmigos.Models;

namespace TorneoAmigos.Controllers
{
    public class PrimeraDivisionController : Controller
    {
        private readonly TorneoRepository _repo;
        private readonly TemporadaRepository _tempRepo;
        private const int DIV = 1;
        public PrimeraDivisionController(TorneoRepository repo, TemporadaRepository tempRepo)
        {
            _repo = repo;
            _tempRepo = tempRepo;
        }

        public IActionResult Index() => RedirectToAction("Posiciones");

        public IActionResult Posiciones()
        {
            ViewBag.HayAnual = _tempRepo.GetFormatoTemporadaActiva() == FormatoTemporada.AperturaClausura;
            ViewBag.NombreTorneo = _tempRepo.GetTorneoActivo()?.Nombre;
            return View(new DivisionViewModel
            {
                Division = _repo.GetDivisionById(DIV),
                TablaPosiciones = _repo.GetTablaPosiciones(DIV)
            });
        }

        // Tabla anual: solo existe en temporadas Apertura/Clausura
        public IActionResult Anual()
        {
            if (_tempRepo.GetFormatoTemporadaActiva() != FormatoTemporada.AperturaClausura)
                return RedirectToAction("Posiciones");
            return View(new DivisionViewModel
            {
                Division = _repo.GetDivisionById(DIV),
                TablaPosiciones = _repo.GetTablaAnual()
            });
        }

        public IActionResult Fixture() => View(new DivisionViewModel
        {
            Division = _repo.GetDivisionById(DIV),
            Fixture = _repo.GetFixture(DIV)
        });

        public IActionResult Equipos() => View(new DivisionViewModel
        {
            Division = _repo.GetDivisionById(DIV),
            Equipos = _repo.GetEquiposByDivision(DIV),
            TablaPosiciones = _repo.GetTablaPosiciones(DIV)
        });

        [HttpGet]
        public IActionResult CargarResultado(int id)
        {
            var p = _repo.GetPartidoById(id);
            if (p == null) return NotFound();
            return View(new CargarResultadoViewModel
            {
                PartidoId = p.Id,
                EquipoLocal = p.EquipoLocal?.Nombre ?? "",
                EquipoVisitante = p.EquipoVisitante?.Nombre ?? "",
                GolesLocal = p.GolesLocal ?? 0,
                GolesVisitante = p.GolesVisitante ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CargarResultado(CargarResultadoViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _repo.CargarResultado(vm.PartidoId, vm.GolesLocal, vm.GolesVisitante, vm.Observaciones);
            TempData["Mensaje"] = "¡Resultado cargado correctamente!";
            return RedirectToAction("Fixture");
        }
    }
}

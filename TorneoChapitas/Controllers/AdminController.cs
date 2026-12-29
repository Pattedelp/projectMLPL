using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TorneoAmigos.Data;
using TorneoAmigos.Models;

namespace TorneoAmigos.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly TorneoRepository    _repo;
        private readonly TemporadaRepository  _tempRepo;
        private readonly EncuestasRepository  _encuestas;

        public AdminController(TorneoRepository repo, TemporadaRepository tempRepo, EncuestasRepository encuestas)
        {
            _repo      = repo;
            _tempRepo  = tempRepo;
            _encuestas = encuestas;
        }

        public IActionResult Index()
        {
            ViewBag.ActivePage = "admin";
            var temporadaActiva = _tempRepo.GetTemporadaActiva();
            var vm = new HistorialViewModel
            {
                Temporadas      = _tempRepo.GetTodasLasTemporadas(),
                TemporadaActiva = temporadaActiva
            };
            if (temporadaActiva != null)
            {
                ViewBag.Cierre = _tempRepo.GetCierre(temporadaActiva.Id);
                var tablaB = _repo.GetTablaPosiciones(2);
                var equiposB = _repo.GetEquiposByDivision(2);
                ViewBag.TablaBReducido = tablaB.Count >= 6 ? tablaB : equiposB.Select((e, i) => new PosicionViewModel
                {
                    EquipoId = e.Id, NombreEquipo = e.Nombre, FlagCode = e.FlagCode, Posicion = i + 1
                }).ToList();
                ViewBag.TablaPrimeraReducido = _repo.GetTablaPosiciones(1);
                ViewBag.TodosJugadosB = tablaB.Count >= 6 && _tempRepo.TodosLosPartidosRegularesJugados(2);
                ViewBag.TorneoActivo = _tempRepo.GetTorneoActivo();
                ViewBag.FormatoTemporada = _tempRepo.GetFormatoTemporadaActiva();

                // Cierre final (Apertura/Clausura): solo cuando ya se jugo todo
                if ((ViewBag.FormatoTemporada as string) == FormatoTemporada.AperturaClausura
                    && ViewBag.TorneoActivo == null
                    && _tempRepo.AmbosTorneosFinalizados(temporadaActiva.Id)
                    && _tempRepo.ExisteCuadrangular(temporadaActiva.Id))
                {
                    var cierre = ArmarCierreAC(temporadaActiva.Id);
                    ViewBag.CierreAC = cierre;
                    ViewBag.CierreACNombres = _tempRepo.GetNombresEquipos(
                        new[] { cierre.CampeonAnual, cierre.CampeonCopa, cierre.CampeonCuadrangular });
                }
            }
            ViewBag.EquiposTodos = _repo.GetEquiposByDivision(1)
                .Concat(_repo.GetEquiposByDivision(2))
                .OrderBy(e => e.Nombre).ToList();
            ViewBag.EquiposB = _repo.GetEquiposByDivision(2).ToList();
            ViewBag.EquiposRetirados = _repo.GetEquiposRetirados();
            ViewBag.PrimeraCActiva = _tempRepo.PrimeraCActiva();
            ViewBag.PrimeraCIdaVuelta = _tempRepo.PrimeraCIdaVuelta();
            ViewBag.EquiposC = _repo.GetEquiposByDivision(3).ToList();
            ViewBag.TodasEncuestas = _encuestas.GetTodasLasEncuestas();
            return View(vm);
        }


        // ── PRIMERA C TOGGLE ────────────────────────────
        [HttpPost]
        public IActionResult TogglePrimeraC([FromBody] TogglePrimeraCDto dto)
        {
            _tempRepo.SetConfig("primera_c_activa", dto.Activa ? "true" : "false");
            return Json(new { ok = true, activa = dto.Activa });
        }

        [HttpPost]
        public IActionResult TogglePrimeraCIdaVuelta([FromBody] TogglePrimeraCDto dto)
        {
            _tempRepo.SetConfig("primera_c_ida_vuelta", dto.Activa ? "true" : "false");
            return Json(new { ok = true, activa = dto.Activa });
        }

        // ── RETIRAR / REACTIVAR JUGADOR ─────────────────
        [HttpPost]
        public IActionResult RetirarJugador(int id)
        {
            _repo.SetJugadorActivo(id, false);
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult ReactivarJugador(int id)
        {
            _repo.SetJugadorActivo(id, true);
            return Json(new { ok = true });
        }

        // ── REDUCIDO ─────────────────────────────────────
        [HttpPost]
        public IActionResult GenerarReducido()
        {
            var tablaB = _repo.GetTablaPosiciones(2);
            var (ok, msg) = _tempRepo.GenerarReducido(tablaB);
            return Json(new { ok, msg });
        }

        [HttpPost]
        public IActionResult GenerarFinalReducido([FromBody] FinalReducidoDto dto)
        {
            // Agrega la final del reducido entre los dos ganadores de semis
            var ok = _tempRepo.GenerarFinalOPromocion(dto.Local, dto.Visitante, "reducido_final");
            return Json(new { ok });
        }

        [HttpPost]
        public IActionResult GenerarPromocion([FromBody] FinalReducidoDto dto)
        {
            // Agrega el partido de promoción: ganador reducido vs 8° de Primera
            var ok = _tempRepo.GenerarFinalOPromocion(dto.Local, dto.Visitante, "promocion");
            return Json(new { ok });
        }

        // ── REGENERAR FIXTURE ───────────────────────────
        [HttpPost]
        public IActionResult RegenerarFixture()
        {
            var ok = _tempRepo.RegenerarFixture();
            return Json(new { ok, msg = ok ? "Fixture regenerado con los equipos actuales." : "No se puede regenerar: ya hay partidos jugados." });
        }

        // ── BORRAR FIXTURE ──────────────────────────────
        [HttpPost]
        public IActionResult BorrarFixture()
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });
            var ok = _tempRepo.BorrarFixtureSinResultados(temporada.Id);
            return Json(new { ok, msg = ok ? "Fixture borrado. Podés generar uno nuevo desde Nueva Temporada." : "No se puede borrar: ya hay partidos jugados." });
        }

        // ── CONFIGURACIÓN DE TEMPORADA ───────────────────
        [HttpPost]
        public IActionResult ActualizarConfigTemporada([FromBody] ConfigTemporadaDto dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false });
            var ok = _tempRepo.ActualizarConfigTemporada(temporada.Id,
                dto.CantDescensos, dto.CantAscensos, dto.TienePromocion,
                dto.TienePromocion ? dto.PosPromocionPrimera : null,
                dto.TienePromocion ? dto.PosPromocionB : null);
            return Json(new { ok });
        }

        // ── GUARDAR BORRADOR CIERRE ─────────────────────
        [HttpPost]
        public IActionResult GuardarCierre([FromBody] GuardarCierreDto dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });

            var cierre = new TemporadaCierre
            {
                TemporadaId        = temporada.Id,
                CampeonCopaId      = dto.CampeonCopaId      > 0 ? dto.CampeonCopaId      : null,
                CampeonSupercopaId = dto.CampeonSupercopaId > 0 ? dto.CampeonSupercopaId : null,
                CampeonPrimeraId   = dto.CampeonPrimeraId   > 0 ? dto.CampeonPrimeraId   : null,
                CampeonBId         = dto.CampeonBId         > 0 ? dto.CampeonBId         : null,
                Ascenso1Id         = dto.Ascenso1Id         > 0 ? dto.Ascenso1Id         : null,
                Ascenso2Id         = dto.Ascenso2Id         > 0 ? dto.Ascenso2Id         : null,
                Ascenso3Id         = dto.Ascenso3Id         > 0 ? dto.Ascenso3Id         : null,
                Descenso1Id        = dto.Descenso1Id        > 0 ? dto.Descenso1Id        : null,
                Descenso2Id        = dto.Descenso2Id        > 0 ? dto.Descenso2Id        : null,
                DescensoPromoId    = dto.DescensoPromoId    > 0 ? dto.DescensoPromoId    : null,
                CampeonCId         = dto.CampeonCId         > 0 ? dto.CampeonCId         : null,
                AscensoCId1        = dto.AscensoCId1        > 0 ? dto.AscensoCId1        : null,
                AscensoCId2        = dto.AscensoCId2        > 0 ? dto.AscensoCId2        : null,
                DescensoB1Id       = dto.DescensoB1Id       > 0 ? dto.DescensoB1Id       : null,
                DescensoB2Id       = dto.DescensoB2Id       > 0 ? dto.DescensoB2Id       : null,
                SinDescensos       = dto.SinDescensos
            };

            var ok = _tempRepo.GuardarCierre(cierre);

            // Registrar en palmarés — primero borra el anterior del mismo tipo/temporada, luego inserta
            if (ok)
            {
                var tempNom = temporada.Nombre;
                void ActualizarCampeon(int? nuevoId, string tipo, string nombre)
                {
                    if (!nuevoId.HasValue) return;
                    // Borrar campeón anterior del mismo tipo en esta temporada
                    _tempRepo.BorrarTitulo(tipo, temporada.Id);
                    // Insertar el nuevo
                    _tempRepo.AgregarTitulo(nuevoId.Value, tipo, nombre, temporada.Id, tempNom);
                }
                ActualizarCampeon(cierre.CampeonCopaId,      "campeon_copa",       "Campeón Copa Argentina");
                ActualizarCampeon(cierre.CampeonSupercopaId, "campeon_supercopa",  "Campeón Supercopa Argentina");
                ActualizarCampeon(cierre.CampeonPrimeraId,   "campeon_torneo",     "Campeón Primera División");
                ActualizarCampeon(cierre.CampeonBId,         "campeon_primera_b",  "Campeón Primera Nacional");
                ActualizarCampeon(cierre.CampeonCId, "campeon_primera_c", "Campeón Primera C Nacional");
            }

            return Json(new { ok });
        }

        // ── CERRAR TORNEO (Apertura / Clausura) ─────────
        [HttpPost]
        public IActionResult CerrarTorneo([FromBody] CerrarTorneoDto dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });
            if (_tempRepo.GetFormatoTemporadaActiva() != FormatoTemporada.AperturaClausura)
                return Json(new { ok = false, msg = "Esta temporada no tiene formato Apertura y Clausura." });

            var tablaPrimera = _repo.GetTablaPosiciones(1);
            var tablaB       = _repo.GetTablaPosiciones(2);
            if (tablaPrimera.Count < 3 || tablaB.Count < 2)
                return Json(new { ok = false, msg = "Las tablas todavia no tienen partidos suficientes." });

            // Lo que no viene en el pedido se toma de la tabla: campeon = 1.º, bajan los 2 ultimos, suben los 2 primeros de la B
            int campeon = dto.CampeonPrimeraId > 0 ? dto.CampeonPrimeraId : tablaPrimera[0].EquipoId;
            var descensos = new List<int>
            {
                dto.Descenso1Id > 0 ? dto.Descenso1Id : tablaPrimera[tablaPrimera.Count - 2].EquipoId,
                dto.Descenso2Id > 0 ? dto.Descenso2Id : tablaPrimera[tablaPrimera.Count - 1].EquipoId
            };
            var ascensos = new List<int>
            {
                dto.Ascenso1Id > 0 ? dto.Ascenso1Id : tablaB[0].EquipoId,
                dto.Ascenso2Id > 0 ? dto.Ascenso2Id : tablaB[1].EquipoId
            };
            if (descensos[0] == descensos[1] || ascensos[0] == ascensos[1])
                return Json(new { ok = false, msg = "Los descensos y los ascensos no pueden repetir equipo." });

            var (ok, msg) = _tempRepo.CerrarTorneo(temporada.Id, tablaPrimera, tablaB, campeon,
                descensos, ascensos, dto.DescensoPromoId, dto.AscensoPromoId);
            return Json(new { ok, msg });
        }

        // ── CIERRE FINAL (Apertura/Clausura) ────────────
        public class CierreAC
        {
            public List<PosicionViewModel> TablaPrimera { get; set; } = new();
            public int CampeonAnual { get; set; }
            public int CampeonCopa { get; set; }
            public int CampeonCuadrangular { get; set; }
        }

        private CierreAC ArmarCierreAC(int temporadaId)
        {
            var anualPrimera = _repo.GetTablaAnual();
            return new CierreAC
            {
                TablaPrimera        = anualPrimera,
                CampeonAnual        = anualPrimera.Count > 0 ? anualPrimera[0].EquipoId : 0,
                CampeonCopa         = _tempRepo.GetCampeonCopaArgentina(temporadaId),
                CampeonCuadrangular = _tempRepo.GetCampeonCuadrangular(temporadaId)
            };
        }

        [HttpPost]
        public IActionResult CerrarTemporadaAC()
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });
            if (_tempRepo.GetFormatoTemporadaActiva() != FormatoTemporada.AperturaClausura)
                return Json(new { ok = false, msg = "Esta temporada no tiene formato Apertura y Clausura." });
            if (!_tempRepo.AmbosTorneosFinalizados(temporada.Id))
                return Json(new { ok = false, msg = "Primero hay que cerrar el Apertura y el Clausura." });
            if (!_tempRepo.ExisteCuadrangular(temporada.Id))
                return Json(new { ok = false, msg = "Falta armar y jugar el cuadrangular." });
            if (_tempRepo.PrimeraCActiva())
                return Json(new { ok = false, msg = "La Primera C todavía no está soportada en el formato Apertura y Clausura." });

            var c = ArmarCierreAC(temporada.Id);
            if (c.CampeonCuadrangular <= 0)
                return Json(new { ok = false, msg = "Falta jugar la final del cuadrangular." });
            if (c.CampeonAnual <= 0)
                return Json(new { ok = false, msg = "La tabla anual está vacía." });

            int clausuraId = _tempRepo.GetTorneoId("clausura") ?? 0;
            if (clausuraId <= 0) return Json(new { ok = false, msg = "No se encontró el Clausura." });
            var (ok, msg) = _tempRepo.FinalizarTemporadaAC(temporada.Id, c.TablaPrimera, clausuraId,
                c.CampeonAnual, c.CampeonCopa, c.CampeonCuadrangular);
            return Json(new { ok, msg });
        }

        // ── FINALIZAR TEMPORADA ─────────────────────────
        [HttpPost]
        public IActionResult FinalizarTemporada([FromBody] FinalizarTemporadaDto? dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });
            if (_tempRepo.GetFormatoTemporadaActiva() != FormatoTemporada.Clasico)
                return Json(new { ok = false, msg = "Esta temporada es Apertura y Clausura: se cierra por torneo y despues con el boton de cierre final." });

            // Usar borrador guardado, con fallback al DTO por compatibilidad
            var cierre = _tempRepo.GetCierre(temporada.Id);

            var tablaPrimera  = _repo.GetTablaPosiciones(1);
            var tablaB        = _repo.GetTablaPosiciones(2);
            bool sinDescensos = cierre?.SinDescensos ?? dto?.SinDescensos ?? false;

            // Aplicar ascensos/descensos manuales si están en el borrador
            if (cierre != null)
            {
                // Reordenar tablas según borrador si hay movimientos manuales
                if (cierre.Ascenso1Id.HasValue || cierre.Descenso1Id.HasValue)
                {
                    // Los movimientos manuales se aplican directamente en FinalizarTemporada
                }
            }

            var ok = _tempRepo.FinalizarTemporada(temporada.Id, tablaPrimera, tablaB, sinDescensos, cierre);

            // Registrar títulos (usar borrador primero, fallback a DTO)
            var tempNom = temporada.Nombre;
            var copaId      = cierre?.CampeonCopaId      ?? (dto?.CampeonCopaId      > 0 ? dto.CampeonCopaId : 0);
            var primeraId   = cierre?.CampeonPrimeraId   ?? 0;
            var bId         = cierre?.CampeonBId         ?? 0;
            var supercopaId = cierre?.CampeonSupercopaId ?? (dto?.CampeonSupercopaId > 0 ? dto.CampeonSupercopaId : 0);

            if (ok && copaId > 0)
                _tempRepo.AgregarTitulo(copaId, "campeon_copa", "Campeón Copa Argentina", temporada.Id, tempNom);
            if (ok && supercopaId > 0)
                _tempRepo.AgregarTitulo(supercopaId, "campeon_supercopa", "Campeón Supercopa Argentina", temporada.Id, tempNom);

            return Json(new { ok, msg = ok ? "Temporada finalizada" : "Error al finalizar" });
        }

        // ── NUEVA TEMPORADA ─────────────────────────────
        [HttpGet]
        public IActionResult NuevaTemporada()
        {
            ViewBag.ActivePage = "admin";
            var equiposPrimera = _repo.GetEquiposByDivision(1);
            var equiposB       = _repo.GetEquiposByDivision(2);
            var temporadas     = _tempRepo.GetTodasLasTemporadas();

            // Calcular el siguiente número considerando el historial legacy
            // El historial tiene T4-T16 en enfrentamientos_historicos
            // Tomamos el máximo entre las temporadas del sistema y 16 (último número conocido del legacy)
            int maxSistema = temporadas.Any() ? temporadas.Max(t => t.Numero) : 0;
            int maxLegacy  = _tempRepo.GetMaxNumeroTemporadaLegacy();
            int siguienteNum = Math.Max(maxSistema, maxLegacy) + 1;

            var equiposC = _repo.GetEquiposByDivision(3);
            ViewBag.EquiposC = equiposC.Select(e => new EquipoCheckbox
            {
                Id = e.Id, Nombre = e.Nombre, FlagCode = e.FlagCode,
                DivisionId = e.DivisionId, Seleccionado = true
            }).ToList();

            var vm = new NuevaTemporadaViewModel
            {
                NumeroTemporada  = siguienteNum,
                EquiposPrimera   = equiposPrimera.Select(e => new EquipoCheckbox
                {
                    Id = e.Id, Nombre = e.Nombre, FlagCode = e.FlagCode,
                    DivisionId = e.DivisionId, Seleccionado = true
                }).ToList(),
                EquiposNacionalB = equiposB.Select(e => new EquipoCheckbox
                {
                    Id = e.Id, Nombre = e.Nombre, FlagCode = e.FlagCode,
                    DivisionId = e.DivisionId, Seleccionado = true
                }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult NuevaTemporada(
            string nombreTemporada,
            List<int>? equiposPrimera,
            List<int>? equiposB,
            List<int>? equiposC,
            List<string>? nuevosNombres,
            List<int>? nuevasDivisiones,
            int cantDescensos = 2,
            int cantAscensos = 2,
            bool tienePromocion = false,
            int posPromocionPrimera = 8,
            int posPromocionB = 3,
            string formato = FormatoTemporada.Clasico)
        {
            if (formato != FormatoTemporada.AperturaClausura) formato = FormatoTemporada.Clasico;
            equiposPrimera ??= new();
            equiposB       ??= new();
            equiposC       ??= new();

            var nuevos = new List<(string nombre, int divisionId)>();
            if (nuevosNombres != null && nuevasDivisiones != null)
                for (int i = 0; i < Math.Min(nuevosNombres.Count, nuevasDivisiones.Count); i++)
                    if (!string.IsNullOrWhiteSpace(nuevosNombres[i]))
                        nuevos.Add((nuevosNombres[i].Trim(), nuevasDivisiones[i]));

            try
            {
                _tempRepo.CrearNuevaTemporada(nombreTemporada, equiposPrimera, equiposB, nuevos,
                    cantDescensos, cantAscensos, tienePromocion,
                    tienePromocion ? posPromocionPrimera : null,
                    tienePromocion ? posPromocionB : null,
                    equiposC, formato);
                TempData["Mensaje"] = "¡Nueva temporada creada con fixture generado!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("NuevaTemporada");
            }
        }

        // ── COPA ARGENTINA ──────────────────────────────
        [HttpGet]
        public IActionResult SortearCopa()
        {
            ViewBag.ActivePage = "admin";
            var todos = _repo.GetEquiposByDivision(1)
                .Concat(_repo.GetEquiposByDivision(2))
                .Concat(_repo.GetEquiposByDivision(3))
                .Select(e => new EquipoCheckbox
                {
                    Id = e.Id, Nombre = e.Nombre, FlagCode = e.FlagCode,
                    DivisionId = e.DivisionId, Seleccionado = true
                }).ToList();
            return View(todos);
        }

        [HttpPost]
        public IActionResult SortearCopaArgentina([FromBody] SortearCopaDto? dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });

            List<int> equiposPrimera;
            List<int> equiposBOrdenados; // ordenados peor→mejor según tabla
            List<int> equiposNuevos;

            if (dto?.EquiposPrimera != null && dto.EquiposPrimera.Any())
            {
                // Ordenar Primera: mejor→peor según tabla
                var tablaPrimera = _repo.GetTablaPosiciones(1);
                equiposPrimera = tablaPrimera
                    .OrderByDescending(t => t.Puntos).ThenByDescending(t => t.DiferenciaGoles)
                    .Select(t => t.EquipoId)
                    .Where(id => dto.EquiposPrimera.Contains(id))
                    .ToList();
                // Agregar los de Primera sin partidos al final
                var sinPartidosPrimera = dto.EquiposPrimera.Except(equiposPrimera).ToList();
                equiposPrimera.AddRange(sinPartidosPrimera);

                var seleccionadosB = dto.EquiposB ?? new List<int>();
                // Ordenar B: mejor→peor según tabla
                var tablaB = _repo.GetTablaPosiciones(2);
                var conPartidos = tablaB
                    .OrderByDescending(t => t.Puntos).ThenByDescending(t => t.DiferenciaGoles)
                    .Select(t => t.EquipoId)
                    .Where(id => seleccionadosB.Contains(id))
                    .ToList();
                equiposNuevos = seleccionadosB.Except(conPartidos).ToList();
                equiposBOrdenados = conPartidos.Concat(equiposNuevos).ToList();
            }
            else
            {
                // Sin dto: usar tabla actual mejor→peor
                var tablaPrimera  = _repo.GetTablaPosiciones(1);
                var conPartidosP  = tablaPrimera.OrderByDescending(t => t.Puntos).ThenByDescending(t => t.DiferenciaGoles)
                                               .Select(t => t.EquipoId).ToList();
                var todosP        = _repo.GetEquiposByDivision(1).Select(e => e.Id).ToList();
                equiposPrimera    = conPartidosP.Concat(todosP.Except(conPartidosP)).ToList();

                var tablaB        = _repo.GetTablaPosiciones(2);
                var conPartidos   = tablaB.OrderByDescending(t => t.Puntos).ThenByDescending(t => t.DiferenciaGoles)
                                         .Select(t => t.EquipoId).ToList();
                var todosB        = _repo.GetEquiposByDivision(2).Select(e => e.Id).ToList();
                equiposNuevos     = todosB.Except(conPartidos).ToList();
                equiposBOrdenados = conPartidos.Concat(equiposNuevos).ToList();
            }

            try
            {
                var equiposC = dto?.EquiposC ?? _repo.GetEquiposByDivision(3).Select(e => e.Id).ToList();
                _tempRepo.SortearCopaArgentina(temporada.Id, equiposPrimera, equiposBOrdenados, equiposNuevos, equiposC);
                return Json(new { ok = true });
            }
            catch (Exception ex) { return Json(new { ok = false, msg = ex.Message }); }
        }

        // ── CUADRANGULAR ────────────────────────────────
        private (CuadrangularPlan? plan, string? error) ArmarPlanCuadrangular(int temporadaId)
        {
            var (ap, cl) = _tempRepo.GetCampeonesTorneos(temporadaId);
            int copa = _tempRepo.GetCampeonCopaArgentina(temporadaId);
            var anualIds = _repo.GetTablaAnual().Select(t => t.EquipoId).ToList();
            return CuadrangularPlanner.Armar(ap, copa, cl, anualIds);
        }

        [HttpGet]
        public IActionResult ConfigurarCuadrangular()
        {
            ViewBag.ActivePage = "admin";
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return RedirectToAction("Index");

            ViewBag.Formato = _tempRepo.GetFormatoTemporadaActiva();
            ViewBag.TorneosListos = _tempRepo.AmbosTorneosFinalizados(temporada.Id);
            ViewBag.YaSorteado = _tempRepo.ExisteCuadrangular(temporada.Id);

            var (plan, error) = ArmarPlanCuadrangular(temporada.Id);
            ViewBag.Error = error;
            ViewBag.Plan = plan;
            ViewBag.Nombres = plan == null
                ? new Dictionary<int, string>()
                : _tempRepo.GetNombresEquipos(new[] { plan.Apertura, plan.Copa, plan.Clausura, plan.Anual, plan.FinalLocal, plan.FinalVisitante }
                    .Concat(plan.Semis.SelectMany(s => new[] { s.Local, s.Visitante })));
            return View();
        }

        [HttpPost]
        public IActionResult SortearCuadrangular()
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });
            if (_tempRepo.GetFormatoTemporadaActiva() != FormatoTemporada.AperturaClausura)
                return Json(new { ok = false, msg = "Esta temporada no tiene formato Apertura y Clausura." });
            if (!_tempRepo.AmbosTorneosFinalizados(temporada.Id))
                return Json(new { ok = false, msg = "Primero hay que cerrar el Apertura y el Clausura." });

            var (plan, error) = ArmarPlanCuadrangular(temporada.Id);
            if (plan == null) return Json(new { ok = false, msg = error });
            try
            {
                _tempRepo.SortearCuadrangular(temporada.Id, plan);
                return Json(new { ok = true });
            }
            catch (Exception ex) { return Json(new { ok = false, msg = ex.Message }); }
        }

        // ── SUPERCOPA ───────────────────────────────────
        [HttpGet]
        public IActionResult ConfigurarSupercopa()
        {
            ViewBag.ActivePage = "admin";
            return View();
        }

        [HttpPost]
        public IActionResult SortearSupercopa([FromBody] SortearSupercopaDto dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });

            try
            {
                // Lógica: si campeón == campeón copa, agregar semifinal
                bool mismoChampion = dto.CampeonId == dto.CampeonCopaId;
                _tempRepo.SortearSupercopa(temporada.Id, dto.CampeonId, dto.SubcampeonId, dto.CampeonCopaId, mismoChampion);
                return Json(new { ok = true });
            }
            catch (Exception ex) { return Json(new { ok = false, msg = ex.Message }); }
        }

        // ── API helpers para ConfigurarSupercopa ────────
        // ── REGISTRAR TÍTULO COPA ───────────────────────
        [HttpPost]
        public IActionResult RegistrarTituloCopa([FromBody] RegistrarTituloDto dto)
        {
            var temporada = _tempRepo.GetTemporadaActiva()
                ?? _tempRepo.GetTodasLasTemporadas().FirstOrDefault();
            if (temporada == null) return Json(new { ok = false });

            _tempRepo.AgregarTitulo(
                dto.EquipoId,
                dto.TipoTitulo,
                dto.NombreTitulo,
                temporada.Id,
                temporada.Nombre);
            return Json(new { ok = true });
        }


        // ── PARTIDOS PENDIENTES (COPIAR AL PORTAPAPELES) ────
        [HttpGet]
        public IActionResult GetPartidosPendientes()
        {
            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { texto = "No hay temporada activa." });

            var pendientes = _repo.GetPartidosPendientesParaCopiar();
            if (!pendientes.Any()) return Json(new { texto = "✅ Todos los partidos están jugados." });

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"⚽ *Partidos pendientes - {temporada.Nombre}*");
            sb.AppendLine();
            foreach (var (division, lista) in pendientes)
            {
                sb.AppendLine($"*{division}*");
                foreach (var p in lista)
                    sb.AppendLine($"{p.FlagLocal} {p.NombreLocal} vs {p.FlagVisitante} {p.NombreVisitante}");
                sb.AppendLine();
            }
            return Json(new { texto = sb.ToString().Trim() });
        }


        [HttpPost]
        public IActionResult CargarPartidoEspecial([FromBody] PartidoEspecialDto dto)
        {
            if (dto.LocalId <= 0 || dto.VisitanteId <= 0 || string.IsNullOrWhiteSpace(dto.Torneo))
                return Json(new { ok = false, msg = "Datos incompletos" });

            var temporada = _tempRepo.GetTemporadaActiva();
            if (temporada == null) return Json(new { ok = false, msg = "No hay temporada activa" });

            try
            {
                _tempRepo.CargarPartidoEspecial(dto.LocalId, dto.VisitanteId, dto.GolesLocal, dto.GolesVisitante, dto.Torneo, temporada.Nombre);
                return Json(new { ok = true });
            }
            catch (Exception ex) { return Json(new { ok = false, msg = ex.Message }); }
        }

        [HttpGet]
        public IActionResult AgregarJugador()
        {
            ViewBag.ActivePage = "admin";
            return View();
        }

        [HttpGet]
        public IActionResult GetPaisesTomados()
        {
            var todos = _repo.GetEquiposByDivision(1)
                .Concat(_repo.GetEquiposByDivision(2))
                .Where(e => !string.IsNullOrEmpty(e.FlagCode))
                .Select(e => new { equipo = e.Nombre, flagCode = e.FlagCode })
                .ToList();
            return Json(todos);
        }

        [HttpPost]
        public IActionResult AgregarJugador([FromBody] NuevoJugadorDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre)) return Json(new { ok = false, msg = "Nombre requerido" });
            try
            {
                var connStr = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetConnectionString("TorneoAmigosDB");
                using var conn = new Npgsql.NpgsqlConnection(connStr);
                conn.Open();

                // Verificar si ya existe con ese nombre exacto (jugador retirado que vuelve)
                using var check = new Npgsql.NpgsqlCommand(
                    "SELECT id FROM equipos WHERE LOWER(nombre) = LOWER(@N) LIMIT 1", conn);
                check.Parameters.AddWithValue("@N", dto.Nombre.Trim());
                var existeId = check.ExecuteScalar();

                if (existeId != null && existeId != DBNull.Value)
                {
                    // Jugador ya existe — reactivar y actualizar país y división
                    using var upd = new Npgsql.NpgsqlCommand(
                        "UPDATE equipos SET activo = true, divisionid = @D, pais_code = @P WHERE id = @Id", conn);
                    upd.Parameters.AddWithValue("@D",  dto.DivisionId);
                    upd.Parameters.AddWithValue("@P",  string.IsNullOrEmpty(dto.PaisCode) ? (object)DBNull.Value : dto.PaisCode);
                    upd.Parameters.AddWithValue("@Id", Convert.ToInt32(existeId));
                    upd.ExecuteNonQuery();
                    return Json(new { ok = true, id = Convert.ToInt32(existeId), reactivado = true });
                }
                else
                {
                    // Jugador nuevo — insertar
                    using var cmd = new Npgsql.NpgsqlCommand(
                        "INSERT INTO equipos (divisionid, nombre, colorprincipal, colorsecundario, activo, pais_code) VALUES (@D, @N, '#003366', '#FFD700', true, @P) RETURNING id", conn);
                    cmd.Parameters.AddWithValue("@D", dto.DivisionId);
                    cmd.Parameters.AddWithValue("@N", dto.Nombre.Trim());
                    cmd.Parameters.AddWithValue("@P", string.IsNullOrEmpty(dto.PaisCode) ? (object)DBNull.Value : dto.PaisCode);
                    var id = Convert.ToInt32(cmd.ExecuteScalar());
                    return Json(new { ok = true, id, reactivado = false });
                }
            }
            catch (Exception ex) { return Json(new { ok = false, msg = ex.Message }); }
        }

        [HttpGet]
        public IActionResult GetEquiposPrimera()
        {
            var equipos = _repo.GetEquiposByDivision(1)
                .Select(e => new { id = e.Id, nombre = e.Nombre, flagCode = e.FlagCode });
            return Json(equipos);
        }

     [HttpGet]
public IActionResult GetEquiposTodos()
{
    var todos = _repo.GetEquiposByDivision(1)
        .Concat(_repo.GetEquiposByDivision(2))
        .Concat(_repo.GetEquiposByDivision(3))
        .OrderBy(e => e.Nombre)
        .Select(e => new { id = e.Id, nombre = e.Nombre, flagCode = e.FlagCode });
    return Json(todos);
}
    }

    public class NuevoJugadorDto
    {
        public string Nombre { get; set; } = "";
        public string? PaisCode { get; set; }
        public int DivisionId { get; set; } = 2;
    }

    public class RegistrarTituloDto
    {
        public int EquipoId { get; set; }
        public string TipoTitulo { get; set; } = "";
        public string NombreTitulo { get; set; } = "";
    }

    public class FinalReducidoDto
    {
        public int Local { get; set; }
        public int Visitante { get; set; }
    }

    public class ConfigTemporadaDto
    {
        public int CantDescensos { get; set; } = 2;
        public int CantAscensos { get; set; } = 2;
        public bool TienePromocion { get; set; } = false;
        public int PosPromocionPrimera { get; set; } = 8;
        public int PosPromocionB { get; set; } = 3;
    }

    public class GuardarCierreDto
    {
        public int CampeonCopaId { get; set; }
        public int CampeonSupercopaId { get; set; }
        public int Ascenso1Id { get; set; }
        public int Ascenso2Id { get; set; }
        public int Ascenso3Id { get; set; }
        public int Descenso1Id { get; set; }
        public int Descenso2Id { get; set; }
        public int DescensoPromoId { get; set; }
        public int CampeonPrimeraId { get; set; }
        public int CampeonBId { get; set; }
        public int CampeonCId { get; set; }
        public int AscensoCId1 { get; set; }
        public int AscensoCId2 { get; set; }
        public int DescensoB1Id { get; set; }
        public int DescensoB2Id { get; set; }
        public bool SinDescensos { get; set; }
    }

    public class TogglePrimeraCDto { public bool Activa { get; set; } }

    public class FinalizarTemporadaDto
    {
        public bool SinDescensos { get; set; } = false;
        public int CampeonCopaId { get; set; }
        public int CampeonSupercopaId { get; set; }
    }

    public class SortearCopaDto
    {
        public List<int>? EquiposPrimera { get; set; }
        public List<int>? EquiposB { get; set; }
        public List<int>? EquiposC { get; set; }
    }

    public class CerrarTorneoDto
    {
        public int CampeonPrimeraId { get; set; }
        public int Descenso1Id { get; set; }
        public int Descenso2Id { get; set; }
        public int Ascenso1Id { get; set; }
        public int Ascenso2Id { get; set; }
        public int DescensoPromoId { get; set; }   // 0 = sin promocion
        public int AscensoPromoId { get; set; }    // 0 = sin promocion
    }

    public class SortearSupercopaDto
    {
        public int CampeonId { get; set; }
        public int SubcampeonId { get; set; }
        public int CampeonCopaId { get; set; }
    }

    public class PartidoEspecialDto
    {
        public int LocalId { get; set; }
        public int VisitanteId { get; set; }
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
        public string Torneo { get; set; } = "";
    }
}

namespace TorneoAmigos.Models
{
    public class Temporada
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Nombre { get; set; } = "";
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool Activa { get; set; }
        public bool Finalizada { get; set; }
        // Configuración de movimientos
        public int CantDescensos { get; set; } = 2;
        public int CantAscensos { get; set; } = 2;
        public bool TienePromocion { get; set; } = false;
        public int? PosPromocionPrimera { get; set; }  // ej: 8 (8vo de Primera va a promoción)
        public int? PosPromocionB { get; set; }         // ej: 3 (3ro de B va a promoción)
    }

    /// <summary>Valores posibles de temporadas.formato.</summary>
    public static class FormatoTemporada
    {
        public const string Clasico = "clasico";                    // T1 a T22
        public const string AperturaClausura = "apertura_clausura"; // T23 en adelante
    }

    public class Torneo
    {
        public int Id { get; set; }
        public int TemporadaId { get; set; }
        public string Tipo { get; set; } = "";      // apertura | clausura
        public string Nombre { get; set; } = "";
        public int Orden { get; set; }
        public bool Activo { get; set; }
        public bool Finalizado { get; set; }
    }

    public class TemporadaResultado
    {
        public int Id { get; set; }
        public int TemporadaId { get; set; }
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int DivisionId { get; set; }
        public string NombreDivision { get; set; } = "";
        public int Posicion { get; set; }
        public int Puntos { get; set; }
        public int PartidosJugados { get; set; }
        public int Ganados { get; set; }
        public int Perdidos { get; set; }
        public int GolesFavor { get; set; }
        public int GolesContra { get; set; }
        public bool Campeon { get; set; }
        public bool Ascendio { get; set; }
        public bool Descendio { get; set; }
    }

    public class HistorialViewModel
    {
        public List<Temporada> Temporadas { get; set; } = new();
        public Temporada? TemporadaActiva { get; set; }
    }

    public class TemporadaDetalleViewModel
    {
        public Temporada Temporada { get; set; } = new();
        public List<TemporadaResultado> ResultadosPrimera { get; set; } = new();
        public List<TemporadaResultado> ResultadosNacionalB { get; set; } = new();
        public List<TemporadaResultado> ResultadosPrimeraC { get; set; } = new();
    }

    public class NuevaTemporadaViewModel
    {
        public int NumeroTemporada { get; set; }
        public List<EquipoCheckbox> EquiposPrimera { get; set; } = new();
        public List<EquipoCheckbox> EquiposNacionalB { get; set; } = new();
        // Configuración de movimientos
        public int CantDescensos { get; set; } = 2;
        public int CantAscensos { get; set; } = 2;
        public bool TienePromocion { get; set; } = false;
        public int PosPromocionPrimera { get; set; } = 8;
        public int PosPromocionB { get; set; } = 3;
    }

    public class EquipoCheckbox
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int DivisionId { get; set; }
        public bool Seleccionado { get; set; } = true;
        public bool EsNuevo { get; set; } = false;
    }

    public class Copa
    {
        public int Id { get; set; }
        public int? TemporadaId { get; set; }
        public string Tipo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public bool Finalizada { get; set; }
    }

    public class CopaRonda
    {
        public int Id { get; set; }
        public int CopaId { get; set; }
        public string Nombre { get; set; } = "";
        public int Orden { get; set; }
        public bool Habilitada { get; set; }
        public List<CopaPartido> Partidos { get; set; } = new();
    }

    public class CopaPartido
    {
        public int Id { get; set; }
        public int RondaId { get; set; }
        public int CopaId { get; set; }
        public int? EquipoLocalId { get; set; }
        public int? EquipoVisitanteId { get; set; }
        public string NombreLocal { get; set; } = "Por definir";
        public string FlagLocal { get; set; } = "";
        public string NombreVisitante { get; set; } = "Por definir";
        public string FlagVisitante { get; set; } = "";
        public int? GolesLocal { get; set; }
        public int? GolesVisitante { get; set; }
        public bool Jugado { get; set; }
        public int PosicionBracket { get; set; }
    }

    public class CopaFullViewModel
    {
        public Copa Copa { get; set; } = new();
        public List<CopaRonda> Rondas { get; set; } = new();
        public bool EsAdmin { get; set; }
    }

    // ── PALMARÉS ────────────────────────────────────

    public class Titulo
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public string TipoTitulo { get; set; } = "";
        public string NombreTitulo { get; set; } = "";
        public int? TemporadaId { get; set; }
        public string TemporadaNombre { get; set; } = "";
    }

    public class PalmaresEquipo
    {
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int TotalTitulos { get; set; }
        public int CampeonatosLiga { get; set; }
        public int CopaArgentina { get; set; }
        public int Supercopa { get; set; }
        public List<Titulo> Titulos { get; set; } = new();
    }

    public class PalmaresViewModel
    {
        public List<PalmaresEquipo> Equipos { get; set; } = new();
        public List<Titulo> UltimosTitulos { get; set; } = new();
    }

    public class EstadisticasViewModel
    {
        public PalmaresViewModel Palmares { get; set; } = new();
        public List<RankingAllTimeEntry> RankingAllTime { get; set; } = new();
        public List<HistorialEquipo> Historiales { get; set; } = new();
    }

    public class RankingAllTimeEntry
    {
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int TemporadasJugadas { get; set; }
        public int PartidosJugados { get; set; }
        public int Victorias { get; set; }
        public int Derrotas { get; set; }
        public int PuntosTotal { get; set; }
        public int GolesAFavor { get; set; }
        public int GolesEnContra { get; set; }
    }

    // ── NOTICIAS ─────────────────────────────────────

    public class Noticia
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Contenido { get; set; } = "";
        public string? ImagenUrl { get; set; }
        public string Tipo { get; set; } = "manual";
        public string Autor { get; set; } = "Admin";
        public bool Publicada { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class NoticiasViewModel
    {
        public List<Noticia> Noticias { get; set; } = new();
        public bool EsRedactor { get; set; }
    }

    public class NuevaNoticiaViewModel
    {
        public string Titulo { get; set; } = "";
        public string Contenido { get; set; } = "";
        public string? ImagenPrompt { get; set; }
        public bool GenerarImagen { get; set; } = true;
    }

    public class UsuarioRedactor
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Rol { get; set; } = "redactor";
        public bool Activo { get; set; } = true;
    }

    // ── COMENTARIOS ──────────────────────────────────

    public class Comentario
    {
        public int Id { get; set; }
        public int NoticiaId { get; set; }
        public string Autor { get; set; } = "";
        public string? PaisFlag { get; set; }
        public string Contenido { get; set; } = "";
        public bool Aprobado { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class ComentarioViewModel
    {
        public string Autor { get; set; } = "";
        public string? PaisFlag { get; set; }
        public string Contenido { get; set; } = "";
    }

    // ── DETALLE DE EQUIPO ────────────────────────────
    public class EquipoDetalleViewModel
    {
        public Equipo Equipo { get; set; } = new();
        public PosicionViewModel? Posicion { get; set; }
        public List<Titulo> Titulos { get; set; } = new();
    }

    // ── TROFEOS (VIDRIERA) ───────────────────────────
    public class Trofeo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string? ImagenUrl { get; set; }
        public string TipoTitulo { get; set; } = "";
        public int Orden { get; set; }
        public List<Titulo> Campeones { get; set; } = new();
    }

    // ── PREDICCIONES ─────────────────────────────────
    public class Prediccion
    {
        public int Id { get; set; }
        public int PartidoId { get; set; }
        public int DivisionId { get; set; }
        public string Autor { get; set; } = "";
        public string? PaisFlag { get; set; }
        public string Prediccion1X2 { get; set; } = ""; // L, E, V
        public int? GolesLocal { get; set; }
        public int? GolesVisitante { get; set; }
        public int? Puntos { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PartidoConPrediccionesViewModel
    {
        public Partido Partido { get; set; } = new();
        public List<Prediccion> Predicciones { get; set; } = new();
        public Prediccion? MiPrediccion { get; set; }
    }

    public class PrediccionesViewModel
    {
        public int DivisionId { get; set; }
        public List<PartidoConPrediccionesViewModel> ProximosPartidos { get; set; } = new();
        public List<RankingPronosticador> Ranking { get; set; } = new();
    }

    public class RankingPronosticador
    {
        public string Autor { get; set; } = "";
        public string? PaisFlag { get; set; }
        public int TotalPuntos { get; set; }
        public int Predicciones { get; set; }
        public int Aciertos1X2 { get; set; }
        public int AciertosExactos { get; set; }
    }

    // ── HEAD TO HEAD ─────────────────────────────────
    public class HeadToHeadViewModel
    {
        public Equipo EquipoA { get; set; } = new();
        public Equipo EquipoB { get; set; } = new();
        public List<EnfrentamientoDirecto> Enfrentamientos { get; set; } = new();
        public int VictoriasA { get; set; }
        public int VictoriasB { get; set; }
        public int Empates { get; set; }
        // Stats generales para comparar
        public PosicionViewModel? StatsA { get; set; }
        public PosicionViewModel? StatsB { get; set; }
        public List<Titulo> TitulosA { get; set; } = new();
        public List<Titulo> TitulosB { get; set; } = new();
    }

    public class EnfrentamientoDirecto
    {
        public DateTime? Fecha { get; set; }
        public int GolesA { get; set; }
        public int GolesB { get; set; }
        public string TemporadaNombre { get; set; } = "";
        public bool ALocal { get; set; } // true si EquipoA jugó de local
    }

    // ── HISTORIAL LEGACY ─────────────────────────────
    public class LegacyTemporada
    {
        public int Numero { get; set; }
        public string NombreTorneo { get; set; } = "Primera División";
        public List<LegacyPosicion> Tabla { get; set; } = new();
        public List<LegacyFecha> Fechas { get; set; } = new();
        public int TotalPartidos { get; set; }
    }

    public class LegacyPosicion
    {
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int EquipoId { get; set; }
        public int PJ { get; set; }
        public int V { get; set; }
        public int D { get; set; }
        public int GF { get; set; }
        public int GC { get; set; }
        public int Pts { get; set; }
    }

    public class LegacyFecha
    {
        public int Numero { get; set; }
        public List<LegacyPartido> Partidos { get; set; } = new();
    }

    public class LegacyPartido
    {
        public string NombreLocal { get; set; } = "";
        public string NombreVisitante { get; set; } = "";
        public string FlagLocal { get; set; } = "";
        public string FlagVisitante { get; set; } = "";
        public int EquipoLocalId { get; set; }
        public int EquipoVisitanteId { get; set; }
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
    }

    // ── BORRADOR DE CIERRE DE TEMPORADA ──────────────
    public class TemporadaCierre
    {
        public int Id { get; set; }
        public int TemporadaId { get; set; }
        public int? CampeonCopaId { get; set; }
        public string? CampeonCopaNombre { get; set; }
        public int? CampeonSupercopaId { get; set; }
        public string? CampeonSupercoPaNombre { get; set; }
        public int? Ascenso1Id { get; set; }
        public string? Ascenso1Nombre { get; set; }
        public int? Ascenso2Id { get; set; }
        public string? Ascenso2Nombre { get; set; }
        public int? Ascenso3Id { get; set; }        // ganador promoción (si gana el de la B)
        public string? Ascenso3Nombre { get; set; }
        public int? Descenso1Id { get; set; }
        public string? Descenso1Nombre { get; set; }
        public int? Descenso2Id { get; set; }
        public string? Descenso2Nombre { get; set; }
        public int? DescensoPromoId { get; set; }   // pierde promoción (baja de Primera)
        public string? DescensoPromoNombre { get; set; }
        // Descensos B → C
        public int? DescensoB1Id { get; set; }
        public string? DescensoB1Nombre { get; set; }
        public int? DescensoB2Id { get; set; }
        public string? DescensoB2Nombre { get; set; }
        // Primera C
        public int? CampeonCId { get; set; }
        public string? CampeonCNombre { get; set; }
        public int? AscensoCId1 { get; set; }
        public string? AscensoCNombre1 { get; set; }
        public int? AscensoCId2 { get; set; }
        public string? AscensoCNombre2 { get; set; }
        public int? CampeonPrimeraId { get; set; }
        public int? CampeonBId { get; set; }
        public bool SinDescensos { get; set; }
    }

    // ── RANKING FIFA ─────────────────────────────────
    public class RankingFifaEntry
    {
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int PuntosTotal { get; set; }
        public int TitulosLiga { get; set; }
        public int TitulosCopa { get; set; }
        public int TitulosSupercopa { get; set; }
        public int TemporadasConsideradas { get; set; }
    }

    // ── ENCUESTAS ─────────────────────────────────────
    public class Encuesta
    {
        public int Id { get; set; }
        public string Pregunta { get; set; } = "";
        public string Tipo { get; set; } = "opciones";
        public bool Activa { get; set; } = true;
        public int MaxVotos { get; set; } = 1;
        public int? TemporadaId { get; set; }
        public List<EncuestaOpcion> Opciones { get; set; } = new();
        public int TotalVotos { get; set; }
    }

    public class EncuestaOpcion
    {
        public int Id { get; set; }
        public int EncuestaId { get; set; }
        public string Texto { get; set; } = "";
        public int? EquipoId { get; set; }
        public string? FlagCode { get; set; }
        public int Votos { get; set; }
        public int Orden { get; set; }
    }

    // ── MIS PREDICCIONES ─────────────────────────────
    public class MiPrediccionViewModel
    {
        public int PartidoId { get; set; }
        public int DivisionId { get; set; }
        public string Prediccion1x2 { get; set; } = "";
        public int? GolesLocalPred { get; set; }
        public int? GolesVisitantePred { get; set; }
        public int Puntos { get; set; }
        public int? GolesLocalReal { get; set; }
        public int? GolesVisitanteReal { get; set; }
        public bool Jugado { get; set; }
        public string NombreLocal { get; set; } = "";
        public string FlagLocal { get; set; } = "";
        public string NombreVisitante { get; set; } = "";
        public string FlagVisitante { get; set; } = "";
        public int FechaNumero { get; set; }
        public string TemporadaNombre { get; set; } = "";
        public bool? Acerto1x2 { get; set; }
        public bool? AcertoExacto { get; set; }
    }

    // ── HISTORIAL PARTIDOS ────────────────────────────
    public class HistoricoPartido
    {
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
        public string Torneo { get; set; } = "";
        public string NombreLocal { get; set; } = "";
        public string FlagLocal { get; set; } = "";
        public int EquipoLocalId { get; set; }
        public string NombreVisitante { get; set; } = "";
        public string FlagVisitante { get; set; } = "";
        public int EquipoVisitanteId { get; set; }
        public int FechaNumero { get; set; } = 0; // 0 = sin fecha asignada
    }
}

// ── RÉCORDS HISTÓRICOS + EVOLUCIÓN ───────────────────────────
namespace TorneoAmigos.Models
{
    public class RecordInvicto
    {
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int Racha { get; set; }
    }

    public class RecordPaternidad
    {
        public int DominadorId { get; set; }
        public string DominadorNombre { get; set; } = "";
        public string DominadorFlag { get; set; } = "";
        public int VictimaId { get; set; }
        public string VictimaNombre { get; set; } = "";
        public string VictimaFlag { get; set; } = "";
        public int VictoriasDominador { get; set; }
        public int VictoriasVictima { get; set; }
        public int TotalPartidos { get; set; }
        public int Diferencia => VictoriasDominador - VictoriasVictima;
    }

    public class EvolucionPosicion
    {
        public int Fecha { get; set; }
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public int Posicion { get; set; }
        public int Puntos { get; set; }
    }

    public class HomeExtrasViewModel
{
    public RecordInvicto? Invicto { get; set; }
    public RecordPaternidad? Paternidad { get; set; }
    public List<EvolucionPosicion> Evolucion { get; set; } = new();
    public string NombreDivision { get; set; } = "Primera División";
    // Récords nuevos
    public RecordRachaInvicta?   RachaInvictaActual { get; set; }
    public RecordCampeonInvicto? CampeonInvicto     { get; set; }
    public RecordGoleador?       MayorGoleador      { get; set; }
}

public class RecordRachaInvicta
{
    public int    EquipoId     { get; set; }
    public string NombreEquipo { get; set; } = "";
    public string FlagCode     { get; set; } = "";
    public int    Racha        { get; set; }
}

public class RecordCampeonInvicto
{
    public int    EquipoId        { get; set; }
    public string NombreEquipo    { get; set; } = "";
    public string FlagCode        { get; set; } = "";
    public string TemporadaNombre { get; set; } = "";
    public int    Partidos        { get; set; }
    public int    Victorias       { get; set; }
}

public class RecordGoleador
{
    public int    EquipoId         { get; set; }
    public string NombreEquipo     { get; set; } = "";
    public string FlagCode         { get; set; } = "";
    public string TemporadaNombre  { get; set; } = "";
    public int    Goles            { get; set; }
    public int    GolesMaxPosibles { get; set; }
}

}

// ── HISTORIALES COMPLETOS ─────────────────────────────────────
namespace TorneoAmigos.Models
{
    public class HistorialRival
    {
        public int RivalId { get; set; }
        public string NombreRival { get; set; } = "";
        public string FlagRival { get; set; } = "";
        public int PJ { get; set; }
        public int PG { get; set; }
        public int PP { get; set; }
        public int PE { get; set; }
        public int Dif => PG - PP;
    }

    public class HistorialEquipo
    {
        public int EquipoId { get; set; }
        public string NombreEquipo { get; set; } = "";
        public string FlagCode { get; set; } = "";
        public List<HistorialRival> Rivales { get; set; } = new();
    }
}

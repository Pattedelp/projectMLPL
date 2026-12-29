namespace TorneoAmigos.Data
{
    /// <summary>Resultado de armar el cuadrangular a partir de los cuatro campeones.</summary>
    public class CuadrangularPlan
    {
        public int Apertura { get; set; }
        public int Copa { get; set; }
        public int Clausura { get; set; }
        public int Anual { get; set; }                 // ya con el reemplazo aplicado
        public bool AnualReemplazado { get; set; }     // true si entro el siguiente de la tabla anual

        /// <summary>Semifinales a jugar, cada una con su posicion en el cuadro (0 o 1).</summary>
        public List<(int Local, int Visitante, int Pos)> Semis { get; set; } = new();

        /// <summary>Clasificados que ya esperan en la final (0 si no hay).</summary>
        public int FinalLocal { get; set; }
        public int FinalVisitante { get; set; }
    }

    public static class CuadrangularPlanner
    {
        /// <summary>
        /// Reglas:
        ///  - 4 campeones distintos: Apertura vs Copa y Clausura vs Anual.
        ///  - Si un mismo jugador ocupa dos o mas lugares, espera en la final. Los demas juegan entre si.
        ///  - Si Apertura, Clausura y Anual son el mismo jugador, el lugar de la tabla anual lo toma
        ///    el siguiente de esa tabla (el segundo).
        /// </summary>
        public static (CuadrangularPlan? plan, string? error) Armar(
            int apertura, int copa, int clausura, List<int> tablaAnualIds)
        {
            if (apertura <= 0) return (null, "Falta el campeón del Apertura.");
            if (clausura <= 0) return (null, "Falta el campeón del Clausura.");
            if (copa <= 0)     return (null, "Falta el campeón de la Copa Argentina.");
            if (tablaAnualIds.Count == 0) return (null, "La tabla anual está vacía.");

            int anual = tablaAnualIds[0];
            bool reemplazado = false;
            if (apertura == clausura && clausura == anual)
            {
                anual = tablaAnualIds.FirstOrDefault(id => id != apertura);
                if (anual == 0) return (null, "No hay un segundo en la tabla anual para ocupar el lugar.");
                reemplazado = true;
            }

            var plan = new CuadrangularPlan
            {
                Apertura = apertura, Copa = copa, Clausura = clausura,
                Anual = anual, AnualReemplazado = reemplazado
            };
            var slots = new[] { apertura, copa, clausura, anual };

            if (slots.Distinct().Count() == 4)
            {
                plan.Semis.Add((apertura, copa, 0));
                plan.Semis.Add((clausura, anual, 1));
                return (plan, null);
            }

            var cuenta = slots.GroupBy(s => s).ToDictionary(g => g.Key, g => g.Count());
            var esperan = cuenta.Where(kv => kv.Value >= 2).Select(kv => kv.Key).ToList();
            var solos   = slots.Where(s => cuenta[s] == 1).ToList();

            if (esperan.Count == 2)
            {
                plan.FinalLocal = esperan[0];
                plan.FinalVisitante = esperan[1];
            }
            else if (esperan.Count == 1 && solos.Count == 1)
            {
                plan.FinalLocal = esperan[0];
                plan.FinalVisitante = solos[0];
            }
            else if (esperan.Count == 1 && solos.Count == 2)
            {
                plan.FinalLocal = esperan[0];
                plan.Semis.Add((solos[0], solos[1], 0));
            }
            else
            {
                return (null, "No hay suficientes jugadores distintos para armar el cuadrangular.");
            }
            return (plan, null);
        }
    }
}

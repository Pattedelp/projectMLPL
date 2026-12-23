-- ============================================================
-- Fase 0: Apertura / Clausura (cambios 100% aditivos)
-- Ejecutar en el editor SQL de Railway, UNA SENTENCIA POR VEZ,
-- ANTES de desplegar el código de la fase 1.
-- No modifica ni borra datos existentes.
-- ============================================================

-- 1) Torneos de una temporada (Apertura y Clausura)
CREATE TABLE IF NOT EXISTS torneos (
    id            SERIAL PRIMARY KEY,
    temporada_id  INT         NOT NULL REFERENCES temporadas(id),
    tipo          VARCHAR(20) NOT NULL,
    nombre        VARCHAR(60) NOT NULL,
    orden         INT         NOT NULL,
    activo        BOOLEAN     NOT NULL DEFAULT false,
    finalizado    BOOLEAN     NOT NULL DEFAULT false,
    UNIQUE (temporada_id, tipo)
);

-- 2) Formato de la temporada: 'clasico' (T1 a T22) o 'apertura_clausura' (T23 en adelante)
ALTER TABLE temporadas ADD COLUMN IF NOT EXISTS formato VARCHAR(30) NOT NULL DEFAULT 'clasico';

-- 3) Cada fecha puede pertenecer a un torneo (NULL = temporadas viejas, la B y la C)
ALTER TABLE fechas ADD COLUMN IF NOT EXISTS torneo_id INT REFERENCES torneos(id);

-- 4) Resultados por torneo (NULL = resultado anual/clásico de siempre)
ALTER TABLE temporada_resultados ADD COLUMN IF NOT EXISTS torneo_id INT REFERENCES torneos(id);

-- Verificación (solo lectura): tienen que aparecer las 3 columnas y la tabla vacía
-- SELECT column_name, table_name FROM information_schema.columns
--   WHERE (table_name = 'temporadas' AND column_name = 'formato')
--      OR (table_name IN ('fechas','temporada_resultados') AND column_name = 'torneo_id');
-- SELECT COUNT(*) FROM torneos;

USE Mundial2026;
GO

IF OBJECT_ID('sp_jugador_mas_costoso_por_confederacion','P') IS NOT NULL
    DROP PROCEDURE sp_jugador_mas_costoso_por_confederacion;
GO
CREATE PROCEDURE sp_jugador_mas_costoso_por_confederacion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.nombre AS confederacion,
        j.nombre AS jugador,
        e.nombre AS equipo,
        j.valor_mercado,
        j.posicion,
        dbo.fn_calcular_edad(j.fecha_nacimiento) AS edad
    FROM Jugador j
    INNER JOIN Equipo        e ON j.id_equipo        = e.id_equipo
    INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
    WHERE j.valor_mercado = (
        SELECT MAX(j2.valor_mercado)
        FROM Jugador j2
        INNER JOIN Equipo e2 ON j2.id_equipo = e2.id_equipo
        WHERE e2.id_confederacion = c.id_confederacion
    )
    ORDER BY j.valor_mercado DESC;
END;
GO

IF OBJECT_ID('sp_partidos_por_estadio','P') IS NOT NULL
    DROP PROCEDURE sp_partidos_por_estadio;
GO
CREATE PROCEDURE sp_partidos_por_estadio
    @estadio_nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.fecha_hora,
        el.nombre AS equipo_local,
        ev.nombre AS equipo_visitante,
        g.nombre_grupo AS grupo,
        est.nombre AS estadio,
        ci.nombre AS ciudad,
        pa.nombre AS pais_anfitrion
    FROM Partido p
    INNER JOIN Equipo el ON p.id_equipo_local = el.id_equipo
    INNER JOIN Equipo ev ON p.id_equipo_visitante = ev.id_equipo
    INNER JOIN Estadio est ON p.id_estadio = est.id_estadio
    INNER JOIN Ciudad ci ON est.id_ciudad = ci.id_ciudad
    INNER JOIN PaisAnfitrion pa ON ci.id_pais_anfitrion = pa.id_pais_anfitrion
    INNER JOIN Grupo g ON p.id_grupo = g.id_grupo
    WHERE est.nombre = @estadio_nombre
    ORDER BY p.fecha_hora;
END;
GO

IF OBJECT_ID('sp_equipo_mas_costoso_por_pais','P') IS NOT NULL
    DROP PROCEDURE sp_equipo_mas_costoso_por_pais;
GO
CREATE PROCEDURE sp_equipo_mas_costoso_por_pais
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        pa.nombre AS pais_anfitrion,
        e.nombre AS equipo,
        SUM(j.valor_mercado) AS valor_total
    FROM Equipo e
    INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
    INNER JOIN Jugador j ON e.id_equipo = j.id_equipo
    INNER JOIN Partido p ON e.id_equipo IN (p.id_equipo_local, p.id_equipo_visitante)
    INNER JOIN Estadio est ON p.id_estadio = est.id_estadio
    INNER JOIN Ciudad ci ON est.id_ciudad = ci.id_ciudad
    INNER JOIN PaisAnfitrion pa ON ci.id_pais_anfitrion = pa.id_pais_anfitrion
    GROUP BY pa.nombre, e.nombre
    ORDER BY valor_total DESC;
END;
GO

IF OBJECT_ID('sp_jugadores_menores_21','P') IS NOT NULL
    DROP PROCEDURE sp_jugadores_menores_21;
GO
CREATE PROCEDURE sp_jugadores_menores_21
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.nombre AS equipo,
        COUNT(j.id_jugador) AS jugadores_menores_21
    FROM Jugador j
    INNER JOIN Equipo e ON j.id_equipo = e.id_equipo
    WHERE dbo.fn_calcular_edad(j.fecha_nacimiento) < 21
    GROUP BY e.nombre
    ORDER BY jugadores_menores_21 DESC;
END;
GO

IF OBJECT_ID('sp_reporte_bitacora','P') IS NOT NULL
    DROP PROCEDURE sp_reporte_bitacora;
GO
CREATE PROCEDURE sp_reporte_bitacora
    @fecha_inicio DATETIME,
    @fecha_fin DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        b.id_registro,
        u.nombre_usuario,
        u.tipo_usuario,
        b.fecha_hora_ingreso,
        b.fecha_hora_salida,
        CASE
            WHEN b.fecha_hora_salida IS NOT NULL
            THEN DATEDIFF(MINUTE, b.fecha_hora_ingreso, b.fecha_hora_salida)
            ELSE NULL
        END AS duracion_minutos
    FROM Bitacora b
    INNER JOIN Usuario u ON b.id_usuario = u.id_usuario
    WHERE b.fecha_hora_ingreso BETWEEN @fecha_inicio AND @fecha_fin
    ORDER BY b.fecha_hora_ingreso;
END;
GO

IF OBJECT_ID('sp_reporte_jugadores_filtro','P') IS NOT NULL
    DROP PROCEDURE sp_reporte_jugadores_filtro;
GO
CREATE PROCEDURE sp_reporte_jugadores_filtro
    @peso_min     DECIMAL(5,2) = NULL,
    @peso_max     DECIMAL(5,2) = NULL,
    @estatura_min DECIMAL(3,2) = NULL,
    @estatura_max DECIMAL(3,2) = NULL,
    @id_equipo    INT          = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        j.nombre,
        e.nombre  AS equipo,
        j.posicion,
        j.peso,
        j.estatura,
        j.valor_mercado,
        dbo.fn_calcular_edad(j.fecha_nacimiento) AS edad
    FROM Jugador j
    INNER JOIN Equipo e ON j.id_equipo = e.id_equipo
    WHERE
        (@peso_min     IS NULL OR j.peso      >= @peso_min)
        AND (@peso_max     IS NULL OR j.peso      <= @peso_max)
        AND (@estatura_min IS NULL OR j.estatura  >= @estatura_min)
        AND (@estatura_max IS NULL OR j.estatura  <= @estatura_max)
        AND (@id_equipo    IS NULL OR j.id_equipo  = @id_equipo)
    ORDER BY j.valor_mercado DESC;
END;
GO

IF OBJECT_ID('sp_reporte_valor_por_confederacion','P') IS NOT NULL
    DROP PROCEDURE sp_reporte_valor_por_confederacion;
GO
CREATE PROCEDURE sp_reporte_valor_por_confederacion
    @id_confederacion INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.nombre AS equipo,
        COUNT(j.id_jugador) AS num_jugadores,
        SUM(j.valor_mercado) AS valor_total_plantilla,
        AVG(j.valor_mercado) AS valor_promedio_jugador
    FROM Equipo e
    INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
    LEFT JOIN Jugador j ON e.id_equipo = j.id_equipo
    WHERE e.id_confederacion = @id_confederacion
    GROUP BY e.id_equipo, e.nombre
    ORDER BY valor_total_plantilla DESC;
END;
GO

IF OBJECT_ID('sp_reporte_equipos_por_pais_anfitrion','P') IS NOT NULL
    DROP PROCEDURE sp_reporte_equipos_por_pais_anfitrion;
GO
CREATE PROCEDURE sp_reporte_equipos_por_pais_anfitrion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT
        pa.nombre AS pais_anfitrion,
        e.nombre AS equipo,
        e.pais AS pais_equipo
    FROM PaisAnfitrion pa
    INNER JOIN Ciudad ci ON pa.id_pais_anfitrion = ci.id_pais_anfitrion
    INNER JOIN Estadio est ON ci.id_ciudad = est.id_ciudad
    INNER JOIN Partido p ON est.id_estadio = p.id_estadio
    INNER JOIN Equipo e ON e.id_equipo IN (p.id_equipo_local, p.id_equipo_visitante)
    ORDER BY pa.nombre, e.nombre;
END;
GO

USE Mundial2026;
GO

SELECT
    'sp_jugador_mas_costoso_por_confederacion' AS Procedimiento,
    OBJECT_ID('dbo.sp_jugador_mas_costoso_por_confederacion','P') AS ObjectId;

SELECT
    'sp_partidos_por_estadio' AS Procedimiento,
    OBJECT_ID('dbo.sp_partidos_por_estadio','P') AS ObjectId;

SELECT
    'sp_equipo_mas_costoso_por_pais' AS Procedimiento,
    OBJECT_ID('dbo.sp_equipo_mas_costoso_por_pais','P') AS ObjectId;

SELECT
    'sp_jugadores_menores_21' AS Procedimiento,
    OBJECT_ID('dbo.sp_jugadores_menores_21','P') AS ObjectId;

SELECT
    'sp_reporte_bitacora' AS Procedimiento,
    OBJECT_ID('dbo.sp_reporte_bitacora','P') AS ObjectId;

SELECT
    'sp_reporte_jugadores_filtro' AS Procedimiento,
    OBJECT_ID('dbo.sp_reporte_jugadores_filtro','P') AS ObjectId;

SELECT
    'sp_reporte_valor_por_confederacion' AS Procedimiento,
    OBJECT_ID('dbo.sp_reporte_valor_por_confederacion','P') AS ObjectId;

SELECT
    'sp_reporte_equipos_por_pais_anfitrion' AS Procedimiento,
    OBJECT_ID('dbo.sp_reporte_equipos_por_pais_anfitrion','P') AS ObjectId;

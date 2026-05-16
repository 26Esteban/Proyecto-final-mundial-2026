-- =====================================================
-- MUNDIAL 2026 - SCRIPT SQL SERVER (T-SQL)
-- Universidad del Quindío - Bases de Datos I
-- =====================================================

-- Crear la base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'Mundial2026')
BEGIN
    CREATE DATABASE Mundial2026;
END
GO

USE Mundial2026;
GO

-- =====================================================
-- ELIMINAR TABLAS SI EXISTEN (orden inverso por FK)
-- =====================================================
IF OBJECT_ID('Bitacora',       'U') IS NOT NULL DROP TABLE Bitacora;
IF OBJECT_ID('Partido',        'U') IS NOT NULL DROP TABLE Partido;
IF OBJECT_ID('Equipo_Grupo',   'U') IS NOT NULL DROP TABLE Equipo_Grupo;
IF OBJECT_ID('Jugador',        'U') IS NOT NULL DROP TABLE Jugador;
IF OBJECT_ID('DirectorTecnico','U') IS NOT NULL DROP TABLE DirectorTecnico;
IF OBJECT_ID('Estadio',        'U') IS NOT NULL DROP TABLE Estadio;
IF OBJECT_ID('Ciudad',         'U') IS NOT NULL DROP TABLE Ciudad;
IF OBJECT_ID('PaisAnfitrion',  'U') IS NOT NULL DROP TABLE PaisAnfitrion;
IF OBJECT_ID('Grupo',          'U') IS NOT NULL DROP TABLE Grupo;
IF OBJECT_ID('Equipo',         'U') IS NOT NULL DROP TABLE Equipo;
IF OBJECT_ID('Confederacion',  'U') IS NOT NULL DROP TABLE Confederacion;
IF OBJECT_ID('Usuario',        'U') IS NOT NULL DROP TABLE Usuario;
GO

-- =====================================================
-- TABLAS PRINCIPALES (SIN DEPENDENCIAS)
-- =====================================================

-- Tabla de Usuarios
CREATE TABLE Usuario (
    id_usuario      INT          IDENTITY(1,1) PRIMARY KEY,
    nombre_usuario  VARCHAR(50)  NOT NULL UNIQUE,
    contrasena_hash VARCHAR(255) NOT NULL,
    tipo_usuario    VARCHAR(20)  NOT NULL
        CONSTRAINT chk_tipo_usuario CHECK (tipo_usuario IN ('Administrador','Tradicional','Esporadico')),
    fecha_creacion  DATETIME     NOT NULL DEFAULT GETDATE()
);
GO

-- Tabla de Confederaciones
CREATE TABLE Confederacion (
    id_confederacion INT          IDENTITY(1,1) PRIMARY KEY,
    nombre           VARCHAR(100) NOT NULL UNIQUE,
    siglas           VARCHAR(10)  NOT NULL
);
GO

-- Tabla de Países Anfitriones
CREATE TABLE PaisAnfitrion (
    id_pais_anfitrion INT          IDENTITY(1,1) PRIMARY KEY,
    nombre            VARCHAR(100) NOT NULL UNIQUE
);
GO

-- Tabla de Grupos (A-L, exactamente 12)
CREATE TABLE Grupo (
    id_grupo     INT    IDENTITY(1,1) PRIMARY KEY,
    nombre_grupo CHAR(1) NOT NULL
        CONSTRAINT chk_nombre_grupo CHECK (nombre_grupo IN ('A','B','C','D','E','F','G','H','I','J','K','L')),
    CONSTRAINT uq_nombre_grupo UNIQUE (nombre_grupo)
);
GO

-- =====================================================
-- TABLAS CON DEPENDENCIAS
-- =====================================================

-- Tabla de Equipos
CREATE TABLE Equipo (
    id_equipo          INT           IDENTITY(1,1) PRIMARY KEY,
    nombre             VARCHAR(100)  NOT NULL UNIQUE,
    pais               VARCHAR(100)  NOT NULL,
    valor_total_equipo DECIMAL(15,2) NOT NULL DEFAULT 0,
    id_confederacion   INT           NOT NULL,
    CONSTRAINT fk_equipo_confederacion FOREIGN KEY (id_confederacion)
        REFERENCES Confederacion(id_confederacion)
);
GO

-- Tabla de Directores Técnicos (1:1 con Equipo)
CREATE TABLE DirectorTecnico (
    id_dt            INT          IDENTITY(1,1) PRIMARY KEY,
    nombre           VARCHAR(200) NOT NULL,
    nacionalidad     VARCHAR(100) NOT NULL,
    fecha_nacimiento DATE         NOT NULL,
    id_equipo        INT          NOT NULL UNIQUE,
    CONSTRAINT fk_dt_equipo FOREIGN KEY (id_equipo)
        REFERENCES Equipo(id_equipo)
);
GO

-- Tabla de Jugadores
CREATE TABLE Jugador (
    id_jugador       INT           IDENTITY(1,1) PRIMARY KEY,
    nombre           VARCHAR(200)  NOT NULL,
    fecha_nacimiento DATE          NOT NULL,
    posicion         VARCHAR(50)   NOT NULL,
    peso             DECIMAL(5,2)  NOT NULL
        CONSTRAINT chk_peso CHECK (peso > 0 AND peso < 200),
    estatura         DECIMAL(3,2)  NOT NULL
        CONSTRAINT chk_estatura CHECK (estatura > 0 AND estatura < 2.50),
    valor_mercado    DECIMAL(15,2) NOT NULL DEFAULT 0
        CONSTRAINT chk_valor CHECK (valor_mercado >= 0),
    id_equipo        INT           NOT NULL,
    CONSTRAINT fk_jugador_equipo FOREIGN KEY (id_equipo)
        REFERENCES Equipo(id_equipo)
);
GO

-- Tabla de Ciudades
CREATE TABLE Ciudad (
    id_ciudad         INT          IDENTITY(1,1) PRIMARY KEY,
    nombre            VARCHAR(100) NOT NULL,
    id_pais_anfitrion INT          NOT NULL,
    CONSTRAINT fk_ciudad_pais FOREIGN KEY (id_pais_anfitrion)
        REFERENCES PaisAnfitrion(id_pais_anfitrion),
    CONSTRAINT uq_ciudad_pais UNIQUE (nombre, id_pais_anfitrion)
);
GO

-- Tabla de Estadios
CREATE TABLE Estadio (
    id_estadio INT          IDENTITY(1,1) PRIMARY KEY,
    nombre     VARCHAR(100) NOT NULL UNIQUE,
    capacidad  INT          NOT NULL
        CONSTRAINT chk_capacidad CHECK (capacidad > 0),
    id_ciudad  INT          NOT NULL,
    CONSTRAINT fk_estadio_ciudad FOREIGN KEY (id_ciudad)
        REFERENCES Ciudad(id_ciudad)
);
GO

-- =====================================================
-- TABLAS INTERMEDIAS Y DEPENDENCIAS CRUZADAS
-- =====================================================

-- Tabla intermedia Equipo-Grupo (N:M)
CREATE TABLE Equipo_Grupo (
    id_equipo_grupo INT IDENTITY(1,1) PRIMARY KEY,
    id_equipo       INT NOT NULL,
    id_grupo        INT NOT NULL,
    CONSTRAINT fk_eg_equipo FOREIGN KEY (id_equipo) REFERENCES Equipo(id_equipo),
    CONSTRAINT fk_eg_grupo  FOREIGN KEY (id_grupo)  REFERENCES Grupo(id_grupo),
    CONSTRAINT uq_equipo_grupo UNIQUE (id_equipo, id_grupo)
);
GO

-- Tabla de Partidos
CREATE TABLE Partido (
    id_partido          INT      IDENTITY(1,1) PRIMARY KEY,
    fecha_hora          DATETIME NOT NULL,
    id_estadio          INT      NOT NULL,
    id_grupo            INT      NOT NULL,
    id_equipo_local     INT      NOT NULL,
    id_equipo_visitante INT      NOT NULL,
    goles_local         INT      NOT NULL DEFAULT 0
        CONSTRAINT chk_goles_local CHECK (goles_local >= 0),
    goles_visitante     INT      NOT NULL DEFAULT 0
        CONSTRAINT chk_goles_visitante CHECK (goles_visitante >= 0),
    CONSTRAINT fk_partido_estadio   FOREIGN KEY (id_estadio)          REFERENCES Estadio(id_estadio),
    CONSTRAINT fk_partido_grupo     FOREIGN KEY (id_grupo)            REFERENCES Grupo(id_grupo),
    CONSTRAINT fk_partido_local     FOREIGN KEY (id_equipo_local)     REFERENCES Equipo(id_equipo),
    CONSTRAINT fk_partido_visitante FOREIGN KEY (id_equipo_visitante) REFERENCES Equipo(id_equipo),
    CONSTRAINT chk_equipos_distintos CHECK (id_equipo_local <> id_equipo_visitante)
);
GO

-- Tabla de Bitácora
CREATE TABLE Bitacora (
    id_registro        INT      IDENTITY(1,1) PRIMARY KEY,
    id_usuario         INT      NOT NULL,
    fecha_hora_ingreso DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_hora_salida  DATETIME NULL,
    CONSTRAINT fk_bitacora_usuario FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
);
GO

-- =====================================================
-- ÍNDICES PARA OPTIMIZAR CONSULTAS
-- =====================================================
CREATE INDEX idx_jugador_equipo   ON Jugador(id_equipo);
CREATE INDEX idx_jugador_valor    ON Jugador(valor_mercado);
CREATE INDEX idx_jugador_fnac     ON Jugador(fecha_nacimiento);
CREATE INDEX idx_partido_estadio  ON Partido(id_estadio);
CREATE INDEX idx_partido_fecha    ON Partido(fecha_hora);
CREATE INDEX idx_bitacora_usuario ON Bitacora(id_usuario);
CREATE INDEX idx_bitacora_fechas  ON Bitacora(fecha_hora_ingreso, fecha_hora_salida);
GO

-- =====================================================
-- TRIGGERS: mantener valor_total_equipo automáticamente
-- =====================================================

CREATE TRIGGER trg_jugador_insert
ON Jugador AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Equipo
    SET valor_total_equipo = (
        SELECT ISNULL(SUM(valor_mercado), 0)
        FROM Jugador WHERE id_equipo = Equipo.id_equipo
    )
    WHERE id_equipo IN (SELECT DISTINCT id_equipo FROM inserted);
END;
GO

CREATE TRIGGER trg_jugador_update
ON Jugador AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Equipo
    SET valor_total_equipo = (
        SELECT ISNULL(SUM(valor_mercado), 0)
        FROM Jugador WHERE id_equipo = Equipo.id_equipo
    )
    WHERE id_equipo IN (
        SELECT DISTINCT id_equipo FROM inserted
        UNION
        SELECT DISTINCT id_equipo FROM deleted
    );
END;
GO

CREATE TRIGGER trg_jugador_delete
ON Jugador AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Equipo
    SET valor_total_equipo = (
        SELECT ISNULL(SUM(valor_mercado), 0)
        FROM Jugador WHERE id_equipo = Equipo.id_equipo
    )
    WHERE id_equipo IN (SELECT DISTINCT id_equipo FROM deleted);
END;
GO

-- =====================================================
-- VISTAS ÚTILES
-- =====================================================

-- Función auxiliar para calcular edad exacta en SQL Server
CREATE FUNCTION dbo.fn_calcular_edad(@fecha_nac DATE)
RETURNS INT
AS
BEGIN
    RETURN (
        DATEDIFF(YEAR, @fecha_nac, GETDATE())
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, @fecha_nac, GETDATE()), @fecha_nac) > GETDATE()
            THEN 1 ELSE 0
          END
    );
END;
GO

-- Vista completa de jugadores
CREATE VIEW vw_jugadores_completo AS
SELECT
    j.id_jugador,
    j.nombre,
    j.fecha_nacimiento,
    dbo.fn_calcular_edad(j.fecha_nacimiento) AS edad,
    j.posicion,
    j.peso,
    j.estatura,
    j.valor_mercado,
    j.id_equipo,
    e.nombre  AS equipo_nombre,
    e.pais    AS equipo_pais,
    c.nombre  AS confederacion,
    c.siglas  AS confederacion_siglas
FROM Jugador j
INNER JOIN Equipo        e ON j.id_equipo        = e.id_equipo
INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion;
GO

-- Vista completa de partidos
CREATE VIEW vw_partidos_completo AS
SELECT
    p.id_partido,
    p.fecha_hora,
    el.nombre  AS equipo_local,
    ev.nombre  AS equipo_visitante,
    p.goles_local,
    p.goles_visitante,
    est.nombre AS estadio,
    ci.nombre  AS ciudad,
    pa.nombre  AS pais_anfitrion,
    g.nombre_grupo AS grupo
FROM Partido p
INNER JOIN Equipo        el  ON p.id_equipo_local     = el.id_equipo
INNER JOIN Equipo        ev  ON p.id_equipo_visitante = ev.id_equipo
INNER JOIN Estadio       est ON p.id_estadio          = est.id_estadio
INNER JOIN Ciudad        ci  ON est.id_ciudad         = ci.id_ciudad
INNER JOIN PaisAnfitrion pa  ON ci.id_pais_anfitrion  = pa.id_pais_anfitrion
INNER JOIN Grupo         g   ON p.id_grupo            = g.id_grupo;
GO

-- =====================================================
-- STORED PROCEDURES - CONSULTAS REQUERIDAS
-- =====================================================

-- C1. Jugador más costoso por confederación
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

-- C2. Partidos en un estadio elegido por el usuario
CREATE PROCEDURE sp_partidos_por_estadio
    @estadio_nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.fecha_hora,
        el.nombre  AS equipo_local,
        ev.nombre  AS equipo_visitante,
        g.nombre_grupo AS grupo,
        est.nombre AS estadio,
        ci.nombre  AS ciudad,
        pa.nombre  AS pais_anfitrion
    FROM Partido p
    INNER JOIN Equipo        el  ON p.id_equipo_local     = el.id_equipo
    INNER JOIN Equipo        ev  ON p.id_equipo_visitante = ev.id_equipo
    INNER JOIN Estadio       est ON p.id_estadio          = est.id_estadio
    INNER JOIN Ciudad        ci  ON est.id_ciudad         = ci.id_ciudad
    INNER JOIN PaisAnfitrion pa  ON ci.id_pais_anfitrion  = pa.id_pais_anfitrion
    INNER JOIN Grupo         g   ON p.id_grupo            = g.id_grupo
    WHERE est.nombre = @estadio_nombre
    ORDER BY p.fecha_hora;
END;
GO

-- C3. Equipo más costoso por país anfitrión (fase de grupos)
CREATE PROCEDURE sp_equipo_mas_costoso_por_pais
AS
BEGIN
    SET NOCOUNT ON;
    WITH ValoresPorPaisEquipo AS (
        SELECT
            pa.id_pais_anfitrion,
            pa.nombre AS pais_anfitrion,
            e.id_equipo,
            e.nombre  AS equipo,
            SUM(j.valor_mercado) AS valor_total
        FROM PaisAnfitrion pa
        INNER JOIN Ciudad   ci  ON pa.id_pais_anfitrion = ci.id_pais_anfitrion
        INNER JOIN Estadio  est ON ci.id_ciudad         = est.id_ciudad
        INNER JOIN Partido  p   ON est.id_estadio       = p.id_estadio
        INNER JOIN Equipo   e   ON e.id_equipo IN (p.id_equipo_local, p.id_equipo_visitante)
        INNER JOIN Jugador  j   ON e.id_equipo          = j.id_equipo
        GROUP BY pa.id_pais_anfitrion, pa.nombre, e.id_equipo, e.nombre
    ),
    MaxPorPais AS (
        SELECT id_pais_anfitrion, MAX(valor_total) AS max_valor
        FROM ValoresPorPaisEquipo
        GROUP BY id_pais_anfitrion
    )
    SELECT v.pais_anfitrion, v.equipo, v.valor_total
    FROM ValoresPorPaisEquipo v
    INNER JOIN MaxPorPais m
        ON v.id_pais_anfitrion = m.id_pais_anfitrion
       AND v.valor_total       = m.max_valor
    ORDER BY v.pais_anfitrion;
END;
GO

-- C4. Cantidad de jugadores menores de 21 años por equipo
CREATE PROCEDURE sp_jugadores_menores_21
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.nombre AS equipo,
        COUNT(j.id_jugador) AS jugadores_menores_21
    FROM Equipo e
    LEFT JOIN Jugador j
        ON e.id_equipo = j.id_equipo
       AND dbo.fn_calcular_edad(j.fecha_nacimiento) < 21
    GROUP BY e.id_equipo, e.nombre
    ORDER BY jugadores_menores_21 DESC;
END;
GO

-- =====================================================
-- STORED PROCEDURES - REPORTES
-- =====================================================

-- R1. Bitácora: usuarios que ingresaron/salieron en rango de fecha-hora
CREATE PROCEDURE sp_reporte_bitacora
    @fecha_inicio DATETIME,
    @fecha_fin    DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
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

-- R2. Jugadores filtrados por peso, estatura y equipo (todos opcionales)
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

-- R3. Valor total de jugadores por equipo de una confederación específica
CREATE PROCEDURE sp_reporte_valor_por_confederacion
    @id_confederacion INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.nombre AS equipo,
        COUNT(j.id_jugador)  AS num_jugadores,
        SUM(j.valor_mercado) AS valor_total_plantilla,
        AVG(j.valor_mercado) AS valor_promedio_jugador
    FROM Equipo e
    INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
    LEFT  JOIN Jugador j       ON e.id_equipo        = j.id_equipo
    WHERE e.id_confederacion = @id_confederacion
    GROUP BY e.id_equipo, e.nombre
    ORDER BY valor_total_plantilla DESC;
END;
GO

-- R4. Equipos que jugarán en cada país anfitrión
CREATE PROCEDURE sp_reporte_equipos_por_pais_anfitrion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT
        pa.nombre AS pais_anfitrion,
        e.nombre  AS equipo,
        e.pais    AS pais_equipo
    FROM PaisAnfitrion pa
    INNER JOIN Ciudad   ci  ON pa.id_pais_anfitrion = ci.id_pais_anfitrion
    INNER JOIN Estadio  est ON ci.id_ciudad         = est.id_ciudad
    INNER JOIN Partido  p   ON est.id_estadio       = p.id_estadio
    INNER JOIN Equipo   e   ON e.id_equipo IN (p.id_equipo_local, p.id_equipo_visitante)
    ORDER BY pa.nombre, e.nombre;
END;
GO

-- =====================================================
-- STORED PROCEDURES - SEGURIDAD Y SESIÓN
-- =====================================================

-- Eliminar SPs si ya existen (para poder re-ejecutar el script)
IF OBJECT_ID('sp_login',                              'P') IS NOT NULL DROP PROCEDURE sp_login;
IF OBJECT_ID('sp_crear_usuario',                      'P') IS NOT NULL DROP PROCEDURE sp_crear_usuario;
IF OBJECT_ID('sp_registrar_ingreso',                  'P') IS NOT NULL DROP PROCEDURE sp_registrar_ingreso;
IF OBJECT_ID('sp_registrar_salida',                   'P') IS NOT NULL DROP PROCEDURE sp_registrar_salida;
IF OBJECT_ID('sp_listar_usuarios',                    'P') IS NOT NULL DROP PROCEDURE sp_listar_usuarios;
IF OBJECT_ID('sp_eliminar_usuario',                   'P') IS NOT NULL DROP PROCEDURE sp_eliminar_usuario;
IF OBJECT_ID('sp_jugador_mas_costoso_por_confederacion','P') IS NOT NULL DROP PROCEDURE sp_jugador_mas_costoso_por_confederacion;
IF OBJECT_ID('sp_partidos_por_estadio',               'P') IS NOT NULL DROP PROCEDURE sp_partidos_por_estadio;
IF OBJECT_ID('sp_equipo_mas_costoso_por_pais',        'P') IS NOT NULL DROP PROCEDURE sp_equipo_mas_costoso_por_pais;
IF OBJECT_ID('sp_jugadores_menores_21',               'P') IS NOT NULL DROP PROCEDURE sp_jugadores_menores_21;
IF OBJECT_ID('sp_reporte_bitacora',                   'P') IS NOT NULL DROP PROCEDURE sp_reporte_bitacora;
IF OBJECT_ID('sp_reporte_jugadores_filtro',           'P') IS NOT NULL DROP PROCEDURE sp_reporte_jugadores_filtro;
IF OBJECT_ID('sp_reporte_valor_por_confederacion',    'P') IS NOT NULL DROP PROCEDURE sp_reporte_valor_por_confederacion;
IF OBJECT_ID('sp_reporte_equipos_por_pais_anfitrion', 'P') IS NOT NULL DROP PROCEDURE sp_reporte_equipos_por_pais_anfitrion;
GO

CREATE PROCEDURE sp_login
    @nombre_usuario VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_usuario, nombre_usuario, contrasena_hash, tipo_usuario
    FROM Usuario
    WHERE nombre_usuario = @nombre_usuario;
END;
GO

CREATE PROCEDURE sp_crear_usuario
    @nombre_usuario  VARCHAR(50),
    @contrasena_hash VARCHAR(255),
    @tipo_usuario    VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario)
    VALUES (@nombre_usuario, @contrasena_hash, @tipo_usuario);
    SELECT SCOPE_IDENTITY() AS id_nuevo;
END;
GO

CREATE PROCEDURE sp_registrar_ingreso
    @id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Bitacora (id_usuario, fecha_hora_ingreso)
    VALUES (@id_usuario, GETDATE());
    SELECT SCOPE_IDENTITY() AS id_registro;
END;
GO

CREATE PROCEDURE sp_registrar_salida
    @id_registro INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Bitacora
    SET fecha_hora_salida = GETDATE()
    WHERE id_registro = @id_registro;
END;
GO

CREATE PROCEDURE sp_listar_usuarios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_usuario, nombre_usuario, tipo_usuario, fecha_creacion
    FROM Usuario
    ORDER BY tipo_usuario, nombre_usuario;
END;
GO

CREATE PROCEDURE sp_eliminar_usuario
    @id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Usuario WHERE id_usuario = @id_usuario;
END;
GO

-- =====================================================
-- CORRECCIONES DE PLANTILLA DE JUGADORES
-- =====================================================
-- Eliminar duplicados de jugadores por nombre dentro de un mismo equipo.
WITH JugadoresDuplicados AS (
    SELECT id_jugador,
           ROW_NUMBER() OVER (PARTITION BY id_equipo, nombre ORDER BY id_jugador) AS fila
    FROM Jugador
)
DELETE j
FROM Jugador j
JOIN JugadoresDuplicados d ON j.id_jugador = d.id_jugador
WHERE d.fila > 1;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Jugador_Nombre_Equipo'
      AND object_id = OBJECT_ID('Jugador')
)
BEGIN
    CREATE UNIQUE INDEX IX_Jugador_Nombre_Equipo
        ON Jugador(nombre, id_equipo);
END;
GO


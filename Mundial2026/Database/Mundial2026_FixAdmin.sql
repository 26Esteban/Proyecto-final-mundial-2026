-- =====================================================
-- ACTUALIZAR HASH DEL ADMINISTRADOR
-- Contraseña: Admin123!
-- Hash SHA-256 generado con C# Encoding.UTF8 + SHA256
-- =====================================================
USE Mundial2026;
GO

-- Eliminar usuario admin anterior (si existe con hash incorrecto)
DELETE FROM Bitacora WHERE id_usuario IN (SELECT id_usuario FROM Usuario WHERE nombre_usuario = 'admin');
DELETE FROM Usuario  WHERE nombre_usuario = 'admin';

-- Insertar admin con hash SHA-256 correcto de "Admin123!"
-- Hash: 3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121
INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario)
VALUES ('admin', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Administrador');

-- Usuario tradicional de prueba (contraseña: 0000)
-- Hash SHA-256 de "0000": 9af15b336e6a9619928537df30b2e6a2376569fcf9d7e773eccede65606529a0
DELETE FROM Bitacora WHERE id_usuario IN (SELECT id_usuario FROM Usuario WHERE nombre_usuario = 'usuario1');
DELETE FROM Usuario  WHERE nombre_usuario = 'usuario1';

INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario)
VALUES ('usuario1', '9af15b336e6a9619928537df30b2e6a2376569fcf9d7e773eccede65606529a0', 'Tradicional');

-- Usuario esporádico de prueba (contraseña: Visit123!)
-- Hash SHA-256 de "Visit123!": c78541c4f64e74af38c15b83bb1b8671970285bf8e3f37fbae8ca50aa7d0bdb6
DELETE FROM Bitacora WHERE id_usuario IN (SELECT id_usuario FROM Usuario WHERE nombre_usuario = 'visitante1');
DELETE FROM Usuario  WHERE nombre_usuario = 'visitante1';

INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario)
VALUES ('visitante1', 'c78541c4f64e74af38c15b83bb1b8671970285bf8e3f37fbae8ca50aa7d0bdb6', 'Esporadico');

PRINT 'Usuarios actualizados. Usa la app para crear usuarios con el hash correcto.';
PRINT 'O ejecuta el método Seguridad.HashearContrasena("Admin123!") desde C# para obtener el hash real.';
GO

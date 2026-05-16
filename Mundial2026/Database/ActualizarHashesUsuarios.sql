USE Mundial2026;
GO

-- Actualiza los hashes de los usuarios de prueba para que coincidan con las contraseñas usadas por la app.
-- Usuario: admin     | Contraseña: Admin123!
-- Usuario: usuario1  | Contraseña: 0000
-- Usuario: visitante1 | Contraseña: Visit123!

UPDATE Usuario
SET contrasena_hash = '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121'
WHERE nombre_usuario = 'admin';

UPDATE Usuario
SET contrasena_hash = '9af15b336e6a9619928537df30b2e6a2376569fcf9d7e773eccede65606529a0'
WHERE nombre_usuario = 'usuario1';

UPDATE Usuario
SET contrasena_hash = 'c78541c4f64e74af38c15b83bb1b8671970285bf8e3f37fbae8ca50aa7d0bdb6'
WHERE nombre_usuario = 'visitante1';

PRINT 'Hashes de usuarios actualizados.';
GO

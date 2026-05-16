-- =====================================================
-- MUNDIAL 2026 - DATOS DE PRUEBA
-- Ejecutar DESPUÉS de Mundial2026_Create.sql
-- =====================================================
USE Mundial2026;
GO

-- =====================================================
-- USUARIO ADMINISTRADOR
-- Contraseña: Admin123! (hash SHA-256)
-- En la app C# se generará el hash real con SHA256
-- Este hash es solo de ejemplo para pruebas directas
-- =====================================================
INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario) VALUES
('admin', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Administrador');

-- Usuario de prueba Tradicional (contraseña: 0000)
INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario) VALUES
('usuario1', '9af15b336e6a9619928537df30b2e6a2376569fcf9d7e773eccede65606529a0', 'Tradicional');

-- Usuario de prueba Esporádico (contraseña: Visit123!)
INSERT INTO Usuario (nombre_usuario, contrasena_hash, tipo_usuario) VALUES
('visitante1', 'c78541c4f64e74af38c15b83bb1b8671970285bf8e3f37fbae8ca50aa7d0bdb6', 'Esporadico');
GO

-- =====================================================
-- CONFEDERACIONES
-- =====================================================
INSERT INTO Confederacion (nombre, siglas) VALUES
('Unión de Federaciones Europeas de Fútbol',                    'UEFA'),
('Confederación Sudamericana de Fútbol',                        'CONMEBOL'),
('Confederación de Fútbol de Norte, Centroamérica y el Caribe', 'CONCACAF'),
('Confederación Africana de Fútbol',                            'CAF'),
('Confederación Asiática de Fútbol',                            'AFC'),
('Confederación de Fútbol de Oceanía',                          'OFC');
GO

-- =====================================================
-- PAÍSES ANFITRIONES
-- =====================================================
INSERT INTO PaisAnfitrion (nombre) VALUES
('México'),
('Estados Unidos'),
('Canadá');
GO

-- =====================================================
-- GRUPOS (A - L)
-- =====================================================
INSERT INTO Grupo (nombre_grupo) VALUES
('A'),('B'),('C'),('D'),('E'),('F'),
('G'),('H'),('I'),('J'),('K'),('L');
GO

-- =====================================================
-- CIUDADES
-- =====================================================
INSERT INTO Ciudad (nombre, id_pais_anfitrion) VALUES
-- México (id=1)
('Ciudad de México', 1),
('Guadalajara',      1),
('Monterrey',        1),
-- Estados Unidos (id=2)
('Los Ángeles',      2),
('Nueva York',       2),
('Miami',            2),
('Dallas',           2),
('San Francisco',    2),
-- Canadá (id=3)
('Toronto',          3),
('Vancouver',        3),
('Montreal',         3);
GO

-- =====================================================
-- ESTADIOS
-- =====================================================
INSERT INTO Estadio (nombre, capacidad, id_ciudad) VALUES
-- México
('Estadio Azteca',          87523, 1),
('Estadio Akron',           49850, 2),
('Estadio BBVA',            53500, 3),
-- Estados Unidos
('Rose Bowl',               92542, 4),
('MetLife Stadium',         82500, 5),
('Hard Rock Stadium',       65326, 6),
('AT&T Stadium',            80000, 7),
('Levi''s Stadium',         68500, 8),
-- Canadá
('BMO Field',               30991, 9),
('BC Place',                54500, 10),
('Stade Olympique',         56040, 11);
GO

-- =====================================================
-- EQUIPOS (muestra representativa de 48)
-- =====================================================
INSERT INTO Equipo (nombre, pais, id_confederacion) VALUES
-- UEFA (id=1)
('Francia',          'Francia',          1),
('España',           'España',           1),
('Alemania',         'Alemania',         1),
('Inglaterra',       'Inglaterra',       1),
('Portugal',         'Portugal',         1),
('Italia',           'Italia',           1),
('Países Bajos',     'Países Bajos',     1),
('Bélgica',          'Bélgica',          1),
-- CONMEBOL (id=2)
('Brasil',           'Brasil',           2),
('Argentina',        'Argentina',        2),
('Uruguay',          'Uruguay',          2),
('Colombia',         'Colombia',         2),
-- CONCACAF (id=3)
('México',           'México',           3),
('Estados Unidos',   'Estados Unidos',   3),
('Canadá',           'Canadá',           3),
('Costa Rica',       'Costa Rica',       3),
-- CAF (id=4)
('Marruecos',        'Marruecos',        4),
('Senegal',          'Senegal',          4),
('Nigeria',          'Nigeria',          4),
('Egipto',           'Egipto',           4),
-- AFC (id=5)
('Japón',            'Japón',            5),
('Corea del Sur',    'Corea del Sur',    5),
('Arabia Saudita',   'Arabia Saudita',   5),
('Australia',        'Australia',        5);
GO

-- =====================================================
-- DIRECTORES TÉCNICOS
-- =====================================================
INSERT INTO DirectorTecnico (nombre, nacionalidad, fecha_nacimiento, id_equipo) VALUES
('Didier Deschamps',    'Francesa',         '1968-10-15',  1),
('Luis de la Fuente',   'Española',         '1961-06-21',  2),
('Julian Nagelsmann',   'Alemana',          '1987-07-23',  3),
('Gareth Southgate',    'Inglesa',          '1970-09-03',  4),
('Roberto Martínez',    'Española',         '1973-07-13',  5),
('Luciano Spalletti',   'Italiana',         '1959-03-07',  6),
('Ronald Koeman',       'Neerlandesa',      '1963-03-31',  7),
('Domenico Tedesco',    'Italiana',         '1985-09-12',  8),
('Dorival Júnior',      'Brasileña',        '1961-06-03',  9),
('Lionel Scaloni',      'Argentina',        '1978-05-16', 10),
('Marcelo Bielsa',      'Argentina',        '1955-07-21', 11),
('Néstor Lorenzo',      'Argentina',        '1966-02-28', 12),
('Jaime Lozano',        'Mexicana',         '1978-09-29', 13),
('Gregg Berhalter',     'Estadounidense',   '1973-08-01', 14),
('Jesse Marsch',        'Estadounidense',   '1974-11-03', 15),
('Gustavo Alfaro',      'Argentina',        '1962-08-05', 16),
('Walid Regragui',      'Marroquí',         '1975-07-02', 17),
('Aliou Cissé',         'Senegalesa',       '1975-03-24', 18),
('José Peseiro',        'Portuguesa',       '1960-05-20', 19),
('Rui Faria',           'Portuguesa',       '1975-10-22', 20),
('Hajime Moriyasu',     'Japonesa',         '1968-08-23', 21),
('Jürgen Klinsmann',    'Alemana',          '1964-07-30', 22),
('Roberto Mancini',     'Italiana',         '1964-11-27', 23),
('Tony Popovic',        'Australiana',      '1973-07-04', 24);
GO

-- =====================================================
-- JUGADORES (plantilla real de selecciones)
-- =====================================================
INSERT INTO Jugador (nombre, fecha_nacimiento, posicion, peso, estatura, valor_mercado, id_equipo) VALUES
-- Francia (id=1)
('Kylian Mbappé',       '1998-12-20', 'Delantero',      73.0, 1.78, 180000000, 1),
('Antoine Griezmann',   '1991-03-21', 'Delantero',      73.0, 1.76,  35000000, 1),
('Eduardo Camavinga',   '2002-11-10', 'Centrocampista', 68.0, 1.82,  85000000, 1),
('Aurélien Tchouaméni', '2000-01-27', 'Centrocampista', 75.0, 1.87,  80000000, 1),
('Hugo Lloris',         '1986-12-26', 'Portero',        80.0, 1.88,   4000000, 1),
('Raphaël Varane',      '1993-04-25', 'Defensa',        79.0, 1.91,  35000000, 1),
('Dayot Upamecano',     '1998-10-27', 'Defensa',        82.0, 1.86,  45000000, 1),
('Ousmane Dembélé',     '1997-05-15', 'Delantero',      67.0, 1.78,  70000000, 1),
('N''Golo Kanté',        '1991-03-29', 'Centrocampista', 68.0, 1.68,  40000000, 1),
('Kingsley Coman',      '1996-06-13', 'Delantero',      73.0, 1.78,  60000000, 1),
('Jules Koundé',        '1998-11-12', 'Defensa',        76.0, 1.78,  50000000, 1),
('Christopher Nkunku',   '1997-11-14', 'Delantero',      76.0, 1.80,  55000000, 1),
-- España (id=2)
('Pedri',               '2002-11-25', 'Centrocampista', 60.0, 1.74,  90000000, 2),
('Gavi',                '2004-08-05', 'Centrocampista', 70.0, 1.73,  80000000, 2),
('Lamine Yamal',        '2007-07-13', 'Delantero',      65.0, 1.76, 120000000, 2),
('Nico Williams',       '2002-07-12', 'Delantero',      67.0, 1.76,  70000000, 2),
('Rodri',               '1996-06-22', 'Centrocampista', 76.0, 1.90,  80000000, 2),
('Ferran Torres',       '2000-02-29', 'Delantero',      74.0, 1.84,  45000000, 2),
('Pau Torres',          '1997-01-16', 'Defensa',        83.0, 1.92,  35000000, 2),
('Álvaro Morata',       '1992-10-23', 'Delantero',      83.0, 1.85,  25000000, 2),
('Sergio Busquets',     '1988-07-16', 'Centrocampista', 76.0, 1.89,   4000000, 2),
('Dani Carvajal',       '1992-01-11', 'Defensa',        73.0, 1.73,  20000000, 2),
('Marcos Llorente',     '1995-01-30', 'Centrocampista', 78.0, 1.86,  40000000, 2),
('Jordi Alba',          '1989-03-21', 'Defensa',        68.0, 1.70,  12000000, 2),
-- Alemania (id=3)
('Manuel Neuer',        '1986-03-27', 'Portero',        92.0, 1.93,  10000000, 3),
('Toni Kroos',          '1990-01-04', 'Centrocampista', 78.0, 1.83,  15000000, 3),
('Joshua Kimmich',      '1995-02-08', 'Centrocampista', 75.0, 1.76,  85000000, 3),
('Serge Gnabry',        '1995-07-14', 'Delantero',      78.0, 1.76,  50000000, 3),
('Kai Havertz',         '1999-06-11', 'Centrocampista', 84.0, 1.89,  65000000, 3),
('Ilkay Gündoğan',      '1990-10-24', 'Centrocampista', 74.0, 1.80,  25000000, 3),
('Niklas Süle',         '1995-09-03', 'Defensa',        98.0, 1.95,  18000000, 3),
('Thomas Müller',       '1989-09-13', 'Delantero',      75.0, 1.86,  10000000, 3),
('Jamal Musiala',       '2003-02-26', 'Centrocampista', 70.0, 1.80, 120000000, 3),
('Florian Wirtz',       '2003-05-03', 'Centrocampista', 70.0, 1.76, 130000000, 3),
('Leroy Sané',          '1996-01-11', 'Delantero',      75.0, 1.83,  45000000, 3),
('Matthias Ginter',     '1994-01-19', 'Defensa',        85.0, 1.92,  12000000, 3),
-- Inglaterra (id=4)
('Harry Kane',          '1993-07-28', 'Delantero',      86.0, 1.88,  90000000, 4),
('Jude Bellingham',     '2003-06-29', 'Centrocampista', 75.0, 1.86, 180000000, 4),
('Bukayo Saka',         '2001-09-05', 'Delantero',      64.0, 1.78, 100000000, 4),
('Phil Foden',          '2000-05-28', 'Centrocampista', 70.0, 1.71, 150000000, 4),
('Declan Rice',         '1999-01-14', 'Centrocampista', 75.0, 1.85,  90000000, 4),
('Marcus Rashford',     '1997-10-31', 'Delantero',      70.0, 1.80,  65000000, 4),
('Raheem Sterling',     '1994-12-08', 'Delantero',      69.0, 1.70,  45000000, 4),
('Jack Grealish',       '1995-09-10', 'Centrocampista', 76.0, 1.80,  40000000, 4),
('Jordan Henderson',    '1990-06-17', 'Centrocampista', 82.0, 1.82,  15000000, 4),
('Trent Alexander-Arnold','1998-10-07','Defensa',      71.0, 1.75,  75000000, 4),
('Harry Maguire',       '1993-03-05', 'Defensa',       100.0, 1.94,  25000000, 4),
('Jordan Pickford',     '1994-03-07', 'Portero',        86.0, 1.85,  15000000, 4),
-- Portugal (id=5)
('Cristiano Ronaldo',   '1985-02-05', 'Delantero',      83.0, 1.87,  15000000, 5),
('Bruno Fernandes',     '1994-09-08', 'Centrocampista', 69.0, 1.79,  80000000, 5),
('Bernardo Silva',      '1994-08-10', 'Centrocampista', 64.0, 1.73,  70000000, 5),
('João Félix',          '1999-11-10', 'Delantero',      75.0, 1.81,  60000000, 5),
('João Cancelo',        '1994-05-27', 'Defensa',        73.0, 1.82,  55000000, 5),
('Rúben Dias',          '1997-05-14', 'Defensa',        82.0, 1.87,  70000000, 5),
('Diogo Jota',          '1996-12-04', 'Delantero',      75.0, 1.78,  60000000, 5),
('Pepe',                '1983-02-26', 'Defensa',        80.0, 1.88,  12000000, 5),
('Rui Patrício',        '1988-02-15', 'Portero',        87.0, 1.89,  10000000, 5),
('Rafa Silva',          '1993-02-17', 'Delantero',      68.0, 1.72,  20000000, 5),
('André Silva',         '1995-11-06', 'Delantero',      75.0, 1.84,  25000000, 5),
('Otávio',              '1995-02-02', 'Centrocampista', 72.0, 1.76,  18000000, 5),
-- Italia (id=6)
('Gianluigi Donnarumma','1999-02-25', 'Portero',        90.0, 1.96,  65000000, 6),
('Leonardo Bonucci',    '1987-05-01', 'Defensa',        88.0, 1.90,  10000000, 6),
('Giorgio Chiellini',   '1984-08-14', 'Defensa',        86.0, 1.87,   5000000, 6),
('Marco Verratti',      '1992-11-05', 'Centrocampista', 60.0, 1.65,  30000000, 6),
('Federico Chiesa',     '1997-10-25', 'Delantero',      72.0, 1.75,  50000000, 6),
('Nicolò Barella',      '1997-02-07', 'Centrocampista', 75.0, 1.72,  60000000, 6),
('Alessandro Bastoni',  '1999-04-13', 'Defensa',        88.0, 1.90,  55000000, 6),
('Lorenzo Insigne',     '1991-06-04', 'Delantero',      70.0, 1.63,  25000000, 6),
('Jorginho',            '1991-12-20', 'Centrocampista', 76.0, 1.78,  11000000, 6),
('Ciro Immobile',       '1990-02-20', 'Delantero',      78.0, 1.81,  25000000, 6),
('Nicolò Zaniolo',      '1999-07-02', 'Delantero',      79.0, 1.90,  35000000, 6),
('Gianluca Scamacca',   '1999-01-01', 'Delantero',      86.0, 1.93,  30000000, 6),
-- Países Bajos (id=7)
('Virgil van Dijk',     '1991-07-08', 'Defensa',        92.0, 1.93,  80000000, 7),
('Frenkie de Jong',     '1997-05-12', 'Centrocampista', 70.0, 1.80,  90000000, 7),
('Memphis Depay',       '1994-02-13', 'Delantero',      72.0, 1.76,  50000000, 7),
('Matthijs de Ligt',    '1999-08-12', 'Defensa',        89.0, 1.89,  65000000, 7),
('Cody Gakpo',          '1999-05-07', 'Delantero',      83.0, 1.88,  70000000, 7),
('Denzel Dumfries',     '1996-04-18', 'Defensa',        80.0, 1.87,  40000000, 7),
('Steven Bergwijn',     '1997-10-08', 'Delantero',      71.0, 1.78,  30000000, 7),
('Nathan Aké',          '1995-02-18', 'Defensa',        76.0, 1.80,  30000000, 7),
('Teun Koopmeiners',    '1998-02-28', 'Centrocampista', 81.0, 1.88,  40000000, 7),
('Donyell Malen',       '1999-01-19', 'Delantero',      71.0, 1.76,  30000000, 7),
('Ryan Gravenberch',    '2002-05-16', 'Centrocampista', 78.0, 1.89,  20000000, 7),
('Xavi Simons',         '2003-04-21', 'Centrocampista', 72.0, 1.79,  30000000, 7),
-- Bélgica (id=8)
('Thibaut Courtois',    '1992-05-11', 'Portero',        96.0, 1.99,  20000000, 8),
('Kevin De Bruyne',     '1991-06-28', 'Centrocampista', 68.0, 1.81, 130000000, 8),
('Romelu Lukaku',       '1993-05-13', 'Delantero',      94.0, 1.91,  45000000, 8),
('Eden Hazard',         '1991-01-07', 'Delantero',      74.0, 1.75,  15000000, 8),
('Youri Tielemans',     '1997-05-07', 'Centrocampista', 74.0, 1.81,  35000000, 8),
('Yannick Carrasco',    '1993-09-04', 'Delantero',      70.0, 1.80,  25000000, 8),
('Axel Witsel',         '1989-01-12', 'Centrocampista', 80.0, 1.83,  10000000, 8),
('Jan Vertonghen',      '1987-04-24', 'Defensa',        89.0, 1.89,   8000000, 8),
('Jeremy Doku',         '2002-12-27', 'Delantero',      67.0, 1.73,  50000000, 8),
('Leandro Trossard',    '1994-12-04', 'Delantero',      68.0, 1.74,  25000000, 8),
('Dries Mertens',       '1987-05-06', 'Delantero',      65.0, 1.69,   8000000, 8),
('Jeremy Frimpong',     '2000-12-02', 'Defensa',        70.0, 1.75,  15000000, 8),
-- Brasil (id=9)
('Neymar',              '1992-02-05', 'Delantero',      68.0, 1.75, 110000000, 9),
('Vinicius Jr',         '2000-07-12', 'Delantero',      73.0, 1.76, 200000000, 9),
('Rodrygo',             '2001-01-09', 'Delantero',      64.0, 1.74,  90000000, 9),
('Casemiro',            '1992-02-23', 'Centrocampista', 85.0, 1.85,  50000000, 9),
('Alisson',             '1992-10-02', 'Portero',        91.0, 1.91,  60000000, 9),
('Thiago Silva',        '1984-09-22', 'Defensa',        83.0, 1.83,  25000000, 9),
('Marquinhos',          '1994-05-14', 'Defensa',        75.0, 1.83,  70000000, 9),
('Gabriel Jesus',       '1997-04-03', 'Delantero',      72.0, 1.75,  70000000, 9),
('Philippe Coutinho',   '1992-06-12', 'Centrocampista', 68.0, 1.72,  25000000, 9),
('Fabinho',             '1993-10-23', 'Centrocampista', 88.0, 1.88,  35000000, 9),
('Bruno Guimarães',     '1997-11-16', 'Centrocampista', 74.0, 1.78,  80000000, 9),
('Richarlison',         '1997-05-10', 'Delantero',      77.0, 1.84,  50000000, 9),
-- Argentina (id=10)
('Lionel Messi',        '1987-06-24', 'Delantero',      72.0, 1.70,  35000000, 10),
('Ángel Di María',      '1988-02-14', 'Delantero',      75.0, 1.80,  12000000, 10),
('Paulo Dybala',        '1993-11-15', 'Delantero',      74.0, 1.77,  15000000, 10),
('Lautaro Martínez',    '1997-08-22', 'Delantero',      76.0, 1.74,  80000000, 10),
('Emiliano Martínez',   '1992-09-02', 'Portero',        86.0, 1.95,  15000000, 10),
('Nicolás Otamendi',    '1988-02-12', 'Defensa',        82.0, 1.83,   5000000, 10),
('Rodrigo De Paul',     '1994-05-24', 'Centrocampista', 72.0, 1.75,  35000000, 10),
('Julián Álvarez',      '2000-01-31', 'Delantero',      70.0, 1.70,  90000000, 10),
('Enzo Fernández',      '2001-01-17', 'Centrocampista', 78.0, 1.78,  75000000, 10),
('Leandro Paredes',     '1994-06-29', 'Centrocampista', 82.0, 1.82,  15000000, 10),
('Nicolás González',    '1998-04-06', 'Delantero',      75.0, 1.75,  25000000, 10),
('Cristian Romero',     '1998-04-27', 'Defensa',        80.0, 1.85,  38000000, 10),
-- Uruguay (id=11)
('Luis Suárez',         '1987-01-24', 'Delantero',      86.0, 1.82,  15000000, 11),
('Edinson Cavani',      '1987-02-14', 'Delantero',      79.0, 1.84,  12000000, 11),
('Federico Valverde',   '1998-07-22', 'Centrocampista', 78.0, 1.82,  90000000, 11),
('Ronald Araújo',       '1999-03-07', 'Defensa',        81.0, 1.88,  50000000, 11),
('Darwin Núñez',        '1999-06-24', 'Delantero',      74.0, 1.85,  85000000, 11),
('Rodrigo Bentancur',   '1997-06-25', 'Centrocampista', 76.0, 1.82,  30000000, 11),
('Matías Vecino',       '1991-08-24', 'Centrocampista', 76.0, 1.78,  10000000, 11),
('Nahitan Nández',      '1995-12-28', 'Centrocampista', 74.0, 1.73,  25000000, 11),
('José María Giménez',  '1995-01-20', 'Defensa',        80.0, 1.85,  35000000, 11),
('Sebastián Coates',    '1988-10-07', 'Defensa',        83.0, 1.92,  11000000, 11),
('Facundo Pellistri',   '2001-12-20', 'Delantero',      68.0, 1.73,  20000000, 11),
('Gaston Pereiro',      '1995-06-11', 'Centrocampista', 73.0, 1.76,   8000000, 11),
-- Colombia (id=12)
('James Rodríguez',     '1991-07-12', 'Centrocampista', 78.0, 1.80,  22000000, 12),
('Radamel Falcao',      '1986-02-10', 'Delantero',      75.0, 1.77,   6000000, 12),
('Juan Cuadrado',       '1988-05-26', 'Defensa',        74.0, 1.78,   5000000, 12),
('David Ospina',        '1988-08-31', 'Portero',        78.0, 1.83,   4500000, 12),
('Yerry Mina',          '1994-09-23', 'Defensa',        95.0, 1.95,  12000000, 12),
('Duván Zapata',        '1991-04-01', 'Delantero',      93.0, 1.84,  18000000, 12),
('Luis Díaz',           '1997-01-13', 'Delantero',      72.0, 1.78,  70000000, 12),
('Santiago Arias',      '1992-01-13', 'Defensa',        78.0, 1.79,   3000000, 12),
('Jefferson Lerma',     '1994-10-25', 'Centrocampista', 80.0, 1.84,  12000000, 12),
('Mateus Uribe',        '1991-11-21', 'Centrocampista', 81.0, 1.80,  15000000, 12),
('Jhon Córdoba',        '1993-05-11', 'Delantero',      91.0, 1.91,  12000000, 12),
('Wilmar Barrios',      '1993-09-16', 'Centrocampista', 77.0, 1.75,  18000000, 12),
-- México (id=13)
('Guillermo Ochoa',     '1985-07-13', 'Portero',        88.0, 1.84,   2000000, 13),
('Santiago Giménez',    '2001-04-18', 'Delantero',      76.0, 1.82,  40000000, 13),
('Edson Álvarez',       '1997-10-24', 'Defensa',        75.0, 1.87,  35000000, 13),
('Hirving Lozano',      '1995-07-30', 'Delantero',      70.0, 1.73,  20000000, 13),
('Jesús Corona',        '1993-01-26', 'Delantero',      65.0, 1.75,  10000000, 13),
('Raúl Jiménez',        '1991-05-05', 'Delantero',      76.0, 1.86,  15000000, 13),
('Diego Lainez',        '2000-06-09', 'Delantero',      67.0, 1.70,  12000000, 13),
('Carlos Vela',         '1989-03-01', 'Delantero',      79.0, 1.77,  14000000, 13),
('Andrés Guardado',     '1986-09-28', 'Centrocampista', 72.0, 1.72,   5000000, 13),
('Luis Chávez',         '1996-06-29', 'Centrocampista', 72.0, 1.76,   9000000, 13),
('Héctor Herrera',      '1990-04-19', 'Centrocampista', 73.0, 1.82,  10000000, 13),
('Johan Vásquez',       '1998-10-30', 'Defensa',        78.0, 1.84,  25000000, 13),
-- Estados Unidos (id=14)
('Christian Pulisic',   '1998-09-18', 'Delantero',      69.0, 1.78,  45000000, 14),
('Weston McKennie',     '1998-08-28', 'Centrocampista', 81.0, 1.85,  25000000, 14),
('Giovanni Reyna',      '2002-11-13', 'Centrocampista', 72.0, 1.82,  45000000, 14),
('Tyler Adams',         '1999-02-14', 'Centrocampista', 70.0, 1.78,  25000000, 14),
('Matt Turner',         '1994-01-24', 'Portero',        85.0, 1.91,  10000000, 14),
('Zack Steffen',        '1995-04-02', 'Portero',        78.0, 1.83,   8000000, 14),
('Brenden Aaronson',    '2000-10-22', 'Centrocampista', 68.0, 1.75,  25000000, 14),
('Sergino Dest',        '2000-11-03', 'Defensa',        70.0, 1.78,  25000000, 14),
('Yunus Musah',         '2002-11-29', 'Centrocampista', 70.0, 1.75,  25000000, 14),
('Tim Ream',            '1987-10-05', 'Defensa',        85.0, 1.80,   5000000, 14),
('Josh Sargent',        '2000-02-20', 'Delantero',      79.0, 1.82,  18000000, 14),
('Antonee Robinson',    '1997-08-08', 'Defensa',        77.0, 1.85,  12000000, 14),
-- Canadá (id=15)
('Alphonso Davies',     '2000-11-02', 'Defensa',        75.0, 1.83,  70000000, 15),
('Jonathan David',      '2000-01-14', 'Delantero',      70.0, 1.75,  45000000, 15),
('Tajon Buchanan',      '1999-08-12', 'Delantero',      72.0, 1.77,  25000000, 15),
('Cyle Larin',          '1995-04-17', 'Delantero',      82.0, 1.88,  15000000, 15),
('Scott Kennedy',       '1997-11-07', 'Defensa',        76.0, 1.86,   7000000, 15),
('Richie Laryea',       '1995-04-06', 'Centrocampista', 73.0, 1.80,  10000000, 15),
('Milan Borjan',        '1987-10-25', 'Portero',        89.0, 1.95,   5000000, 15),
('Stephen Eustaquio',   '1996-05-21', 'Centrocampista', 74.0, 1.78,   9000000, 15),
('Steven Vitória',      '1990-03-11', 'Defensa',        81.0, 1.85,   4000000, 15),
('Jonathan Osorio',     '1998-07-14', 'Centrocampista', 76.0, 1.75,   6000000, 15),
('Mark-Anthony Kaye',   '1994-06-16', 'Centrocampista', 77.0, 1.78,   8000000, 15),
('Liam Millar',         '1999-11-29', 'Delantero',      70.0, 1.73,   5000000, 15),
-- Costa Rica (id=16)
('Keylor Navas',        '1986-12-15', 'Portero',        78.0, 1.85,   9000000, 16),
('Bryan Ruiz',          '1985-08-18', 'Centrocampista', 74.0, 1.78,   1000000, 16),
('Joel Campbell',       '1992-06-26', 'Delantero',      73.0, 1.75,   3500000, 16),
('Kendall Waston',      '1988-05-01', 'Defensa',        94.0, 1.98,    900000, 16),
('Celso Borges',        '1988-05-27', 'Centrocampista', 78.0, 1.75,   1200000, 16),
('Francisco Calvo',     '1992-09-09', 'Defensa',        79.0, 1.88,   1200000, 16),
('Óscar Duarte',        '1989-05-03', 'Defensa',        84.0, 1.90,   1000000, 16),
('Cristian Gamboa',     '1989-12-24', 'Defensa',        72.0, 1.73,    900000, 16),
('Ronald Matarrita',    '1994-05-05', 'Defensa',        74.0, 1.75,   1200000, 16),
('Yeltsin Tejeda',      '1992-03-17', 'Centrocampista', 74.0, 1.77,   1100000, 16),
('Kenny Cunningham',    '1990-02-15', 'Centrocampista', 72.0, 1.76,    900000, 16),
('Johan Venegas',       '1988-12-12', 'Delantero',      76.0, 1.74,    700000, 16),
-- Marruecos (id=17)
('Achraf Hakimi',       '1998-11-04', 'Defensa',        73.0, 1.81,  80000000, 17),
('Hakim Ziyech',        '1993-03-19', 'Delantero',      75.0, 1.81,  30000000, 17),
('Youssef En-Nesyri',   '1997-11-01', 'Delantero',      78.0, 1.82,  25000000, 17),
('Noussair Mazraoui',   '1997-11-14', 'Defensa',        66.0, 1.78,  25000000, 17),
('Sofyan Amrabat',      '1996-08-21', 'Centrocampista', 82.0, 1.85,  25000000, 17),
('Yassine Bounou',      '1991-04-05', 'Portero',        90.0, 1.88,   8000000, 17),
('Nayef Aguerd',        '1992-04-30', 'Defensa',        86.0, 1.92,  17000000, 17),
('Sofiane Boufal',      '1993-09-17', 'Delantero',      68.0, 1.70,  14000000, 17),
('Azzedine Ounahi',     '2000-03-19', 'Centrocampista', 76.0, 1.77,  12000000, 17),
('Romain Saïss',        '1990-03-26', 'Defensa',        85.0, 1.89,  10000000, 17),
('Youssef Sabaly',      '1993-01-17', 'Defensa',        73.0, 1.80,   5000000, 17),
('Yahya Jabrane',       '1991-01-17', 'Centrocampista', 80.0, 1.85,   4000000, 17),
-- Senegal (id=18)
('Sadio Mané',          '1992-04-10', 'Delantero',      69.0, 1.75,  40000000, 18),
('Édouard Mendy',       '1992-03-01', 'Portero',        92.0, 1.97,  30000000, 18),
('Kalidou Koulibaly',   '1991-06-20', 'Defensa',        89.0, 1.86,  17000000, 18),
('Ismaïla Sarr',        '1998-02-25', 'Delantero',      72.0, 1.82,  25000000, 18),
('Idrissa Gueye',       '1989-09-26', 'Centrocampista', 69.0, 1.68,  12000000, 18),
('Pape Matar Sarr',     '2002-01-09', 'Centrocampista', 70.0, 1.84,  20000000, 18),
('Abdou Diallo',        '1996-05-04', 'Defensa',        84.0, 1.86,  12000000, 18),
('Keita Baldé',         '1995-03-31', 'Delantero',      73.0, 1.80,  10000000, 18),
('Habib Diallo',        '1995-06-06', 'Delantero',      79.0, 1.80,  25000000, 18),
('Nampalys Mendy',      '1992-03-23', 'Centrocampista', 70.0, 1.72,  15000000, 18),
('Famara Diedhiou',     '1991-10-15', 'Delantero',      84.0, 1.86,   9000000, 18),
('Moussa Niakhate',     '1996-03-06', 'Defensa',        88.0, 1.94,   7000000, 18),
-- Nigeria (id=19)
('Victor Osimhen',      '1998-12-29', 'Delantero',      85.0, 1.85,  90000000, 19),
('Wilfred Ndidi',       '1996-12-16', 'Centrocampista', 75.0, 1.78,  25000000, 19),
('Alex Iwobi',          '1996-05-03', 'Centrocampista', 72.0, 1.80,  20000000, 19),
('Kelechi Iheanacho',   '1996-10-03', 'Delantero',      76.0, 1.79,  22000000, 19),
('William Troost-Ekong','1993-12-01', 'Defensa',        88.0, 1.91,  15000000, 19),
('Joe Aribo',           '1996-07-21', 'Centrocampista', 75.0, 1.82,  18000000, 19),
('Ademola Lookman',     '1997-10-20', 'Delantero',      72.0, 1.74,  28000000, 19),
('Calvin Bassey',       '1999-12-31', 'Defensa',        84.0, 1.90,  12000000, 19),
('Samuel Chukwueze',    '1999-05-22', 'Delantero',      67.0, 1.75,  25000000, 19),
('Henry Onyekuru',      '1997-06-05', 'Delantero',      72.0, 1.76,  17000000, 19),
('Joel Obi',            '1991-01-22', 'Centrocampista', 80.0, 1.86,   5000000, 19),
('Chidera Ejuke',       '1998-09-01', 'Delantero',      72.0, 1.75,  11000000, 19),
-- Egipto (id=20)
('Mohamed Salah',       '1992-06-15', 'Delantero',      71.0, 1.75,  90000000, 20),
('Mohamed Elneny',      '1992-07-11', 'Centrocampista', 70.0, 1.78,  12000000, 20),
('Trezeguet',           '1994-10-01', 'Delantero',      71.0, 1.78,  12000000, 20),
('Ahmed Hegazi',        '1989-01-25', 'Defensa',        87.0, 1.92,   6000000, 20),
('Omar Marmoush',       '1999-03-07', 'Delantero',      79.0, 1.86,   9000000, 20),
('Ramadan Sobhi',       '1997-05-23', 'Delantero',      65.0, 1.72,   8000000, 20),
('Ahmed Elmohamady',    '1987-09-09', 'Defensa',        75.0, 1.82,   3000000, 20),
('Ali Gabr',            '1989-12-30', 'Defensa',        88.0, 1.95,   4000000, 20),
('Amr Warda',           '1993-09-17', 'Delantero',      75.0, 1.83,   3000000, 20),
('Karim Hafez',         '1994-05-15', 'Defensa',        74.0, 1.80,   2000000, 20),
('Ahmed Fathi',         '1984-11-10', 'Defensa',        74.0, 1.74,   1500000, 20),
('Mostafa Mohamed',     '1997-11-28', 'Delantero',      83.0, 1.90,  10000000, 20),
-- Japón (id=21)
('Takefusa Kubo',       '2001-06-04', 'Centrocampista', 67.0, 1.73,  30000000, 21),
('Ritsu Doan',          '1998-06-16', 'Centrocampista', 70.0, 1.72,  20000000, 21),
('Maya Yoshida',        '1988-08-24', 'Defensa',        90.0, 1.87,   2000000, 21),
('Takumi Minamino',     '1995-01-16', 'Delantero',      70.0, 1.74,  15000000, 21),
('Takehiro Tomiyasu',   '1998-11-05', 'Defensa',        83.0, 1.88,  16000000, 21),
('Wataru Endo',         '1993-02-09', 'Centrocampista', 78.0, 1.80,  12000000, 21),
('Daizen Maeda',        '1997-08-20', 'Delantero',      71.0, 1.71,  10000000, 21),
('Junya Itō',           '1993-07-09', 'Delantero',      74.0, 1.70,  12000000, 21),
('Hiroki Sakai',        '1990-04-12', 'Defensa',        82.0, 1.83,   6000000, 21),
('Kaoru Mitoma',        '1997-05-20', 'Delantero',      69.0, 1.73,  15000000, 21),
('Yuya Osako',          '1989-05-18', 'Delantero',      74.0, 1.75,   5000000, 21),
('Ao Tanaka',           '1998-02-10', 'Centrocampista', 73.0, 1.82,   7000000, 21),
-- Corea del Sur (id=22)
('Son Heung-min',       '1992-07-08', 'Delantero',      76.0, 1.83, 100000000, 22),
('Hwang Hee-chan',      '1996-01-26', 'Delantero',      71.0, 1.78,  35000000, 22),
('Kim Min-jae',         '1996-11-15', 'Defensa',        85.0, 1.90,  60000000, 22),
('Lee Kang-in',         '2001-02-19', 'Centrocampista', 66.0, 1.70,  35000000, 22),
('Cho Gue-sung',        '1998-01-25', 'Delantero',      86.0, 1.91,  18000000, 22),
('Paik Seung-ho',       '1997-02-14', 'Centrocampista', 72.0, 1.72,  12000000, 22),
('Hwang In-beom',       '1996-01-20', 'Centrocampista', 73.0, 1.78,  15000000, 22),
('Kwon Chang-hoon',     '1994-10-30', 'Centrocampista', 69.0, 1.74,   8000000, 22),
('Kim Young-gwon',      '1990-02-12', 'Defensa',        85.0, 1.84,   6000000, 22),
('Lee Jae-sung',        '1992-12-10', 'Centrocampista', 68.0, 1.74,  12000000, 22),
('Hong Jeong-ho',       '1989-10-07', 'Defensa',        79.0, 1.84,   3000000, 22),
('Jung Woo-young',      '1991-02-14', 'Centrocampista', 75.0, 1.85,   9000000, 22),
-- Arabia Saudita (id=23)
('Salem Al-Dawsari',    '1991-09-19', 'Delantero',      70.0, 1.75,  12000000, 23),
('Salman Al-Faraj',     '1991-08-01', 'Centrocampista', 76.0, 1.75,   9000000, 23),
('Mohammad Al-Sahlawi', '1987-06-17', 'Delantero',      76.0, 1.86,   5000000, 23),
('Abdullah Otayf',      '1992-06-18', 'Centrocampista', 72.0, 1.78,   4000000, 23),
('Yasser Al-Shahrani',  '1990-05-25', 'Defensa',        68.0, 1.74,   8000000, 23),
('Sami Al-Najei',       '1996-04-21', 'Centrocampista', 69.0, 1.75,   7000000, 23),
('Nawaf Al-Abed',       '1990-01-17', 'Centrocampista', 69.0, 1.70,   5000000, 23),
('Hassan Al-Tambakti',  '1998-10-05', 'Defensa',        82.0, 1.86,  14000000, 23),
('Mohammed Al-Breik',   '1992-01-15', 'Defensa',        76.0, 1.75,  10000000, 23),
('Firas Al-Buraikan',   '1999-05-31', 'Delantero',      76.0, 1.82,  12000000, 23),
('Sultan Al-Ghannam',   '1992-02-15', 'Defensa',        74.0, 1.78,   9000000, 23),
('Abdullah Al-Mayouf',  '1987-06-10', 'Portero',        88.0, 1.87,   3000000, 23),
-- Australia (id=24)
('Mathew Leckie',       '1991-02-04', 'Delantero',      73.0, 1.76,  10000000, 24),
('Aaron Mooy',          '1990-09-15', 'Centrocampista', 74.0, 1.75,   8000000, 24),
('Tom Rogic',           '1992-12-16', 'Centrocampista', 75.0, 1.78,   7500000, 24),
('Mitch Duke',          '1991-02-18', 'Delantero',      78.0, 1.83,   5000000, 24),
('Andrew Redmayne',      '1989-01-13', 'Portero',        84.0, 1.86,   2000000, 24),
('Harry Souttar',       '1998-10-22', 'Defensa',        94.0, 1.98,  14000000, 24),
('Craig Goodwin',       '1991-06-16', 'Delantero',      70.0, 1.72,   4000000, 24),
('Trent Sainsbury',     '1992-02-05', 'Defensa',        82.0, 1.86,   5000000, 24),
('Jackson Irvine',      '1993-03-07', 'Centrocampista', 82.0, 1.82,   6000000, 24),
('Jamie Maclaren',      '1993-07-22', 'Delantero',      76.0, 1.79,  12000000, 24),
('Aziz Behich',         '1990-12-16', 'Defensa',        74.0, 1.75,   3000000, 24),
('Garang Kuol',         '2004-09-15', 'Delantero',      72.0, 1.81,   5000000, 24);
GO

-- =====================================================
-- ASIGNACIÓN DE EQUIPOS A GRUPOS
-- =====================================================
INSERT INTO Equipo_Grupo (id_equipo, id_grupo) VALUES
-- Grupo A
(1,  1), (9,  1), (13, 1), (17, 1),
-- Grupo B
(2,  2), (10, 2), (14, 2), (18, 2),
-- Grupo C
(3,  3), (11, 3), (15, 3), (19, 3),
-- Grupo D
(4,  4), (12, 4), (16, 4), (20, 4),
-- Grupo E
(5,  5), (21, 5), (6,  5), (22, 5),
-- Grupo F
(7,  6), (23, 6), (8,  6), (24, 6);
GO

-- =====================================================
-- PARTIDOS DE EJEMPLO (fase de grupos)
-- =====================================================
INSERT INTO Partido (fecha_hora, id_estadio, id_grupo, id_equipo_local, id_equipo_visitante) VALUES
-- Grupo A
('2026-06-11 18:00:00', 1,  1,  1,  9),   -- Francia vs Brasil (Azteca)
('2026-06-11 21:00:00', 2,  1, 13, 17),   -- México vs Marruecos (Akron)
('2026-06-15 18:00:00', 1,  1,  9, 13),   -- Brasil vs México (Azteca)
('2026-06-15 21:00:00', 3,  1, 17,  1),   -- Marruecos vs Francia (BBVA)
-- Grupo B
('2026-06-12 15:00:00', 4,  2,  2, 10),   -- España vs Argentina (Rose Bowl)
('2026-06-12 18:00:00', 5,  2, 14, 18),   -- USA vs Senegal (MetLife)
('2026-06-16 15:00:00', 4,  2, 10, 14),   -- Argentina vs USA (Rose Bowl)
('2026-06-16 18:00:00', 6,  2, 18,  2),   -- Senegal vs España (Hard Rock)
-- Grupo C
('2026-06-13 15:00:00', 7,  3,  3, 11),   -- Alemania vs Uruguay (AT&T)
('2026-06-13 18:00:00', 9,  3, 15, 19),   -- Canadá vs Nigeria (BMO)
('2026-06-17 15:00:00', 7,  3, 11, 15),   -- Uruguay vs Canadá (AT&T)
('2026-06-17 18:00:00', 10, 3, 19,  3),   -- Nigeria vs Alemania (BC Place)
-- Grupo D
('2026-06-14 15:00:00', 5,  4,  4, 12),   -- Inglaterra vs Colombia (MetLife)
('2026-06-14 18:00:00', 6,  4, 16, 20),   -- Costa Rica vs Egipto (Hard Rock)
('2026-06-18 15:00:00', 5,  4, 12, 16),   -- Colombia vs Costa Rica (MetLife)
('2026-06-18 18:00:00', 11, 4, 20,  4);   -- Egipto vs Inglaterra (Stade Olympique)
GO

PRINT 'Datos de prueba insertados correctamente.';
GO

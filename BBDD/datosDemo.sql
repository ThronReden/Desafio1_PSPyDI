-- datosDemo.sql: datos de ejemplo para bibliotecaDesafioPSPyDI (MySQL / MariaDB)
-- Ejecutar DESPUÉS de createDB.sql. Pensado para una BBDD vacía.
-- Los ISBN son ficticios (válidos en formato y dígito de control, pero no reales).
-- Las fechas de préstamo están pensadas para el 2026-12-04: hay devueltos,
-- activos en plazo y retrasados.

USE bibliotecaDesafioPSPyDI;

-- (Opcional) Para repetir la carga desde cero, descomenta este bloque:
-- SET FOREIGN_KEY_CHECKS = 0;
-- TRUNCATE TABLE Prestamo;
-- TRUNCATE TABLE Ejemplar;
-- TRUNCATE TABLE Libro;
-- TRUNCATE TABLE Socio;
-- TRUNCATE TABLE Autor;
-- SET FOREIGN_KEY_CHECKS = 1;

-- ---------------------------------------------------------------- AUTORES
INSERT INTO Autor (id, nombre, apellidos, nacionalidad) VALUES
(1,  'Gabriel',  'García Márquez',      'Colombiana'),
(2,  'Miguel',   'de Cervantes Saavedra','Española'),
(3,  'Isabel',   'Allende',             'Chilena'),
(4,  'Julio',    'Cortázar',            'Argentina'),
(5,  'Carlos',   'Ruiz Zafón',          'Española'),
(6,  'Federico', 'García Lorca',        'Española'),
(7,  'Rosalía',  'de Castro',           'Española'),
(8,  'Carl',     'Sagan',               'Estadounidense'),
(9,  'Yuval Noah','Harari',             'Israelí'),
(10, 'Michael',  'Ende',                'Alemana');

-- ----------------------------------------------------------------- LIBROS
-- El libro 14 no tiene ISBN, ni edición, y su género es OTRO (casos opcionales).
INSERT INTO Libro (id, titulo, autor_id, isbn, genero, fecha_publicacion, edicion, editorial) VALUES
(1,  'Cien años de soledad',               1,  '978-84-0001-001-0', 'NOVELA',   '1967-05-30', '1ª edición',            'Sudamericana'),
(2,  'El amor en los tiempos del cólera',  1,  '978-84-0002-002-6', 'NOVELA',   '1985-12-05', '2ª edición',            'Oveja Negra'),
(3,  'Don Quijote de la Mancha',           2,  '978-84-0003-003-2', 'NOVELA',   '1605-01-16', 'Edición conmemorativa', 'Alfaguara'),
(4,  'La casa de los espíritus',           3,  '978-84-0004-004-8', 'NOVELA',   '1982-01-01', '3ª edición',            'Plaza & Janés'),
(5,  'Rayuela',                            4,  '978-84-0005-005-4', 'NOVELA',   '1963-06-28', '1ª edición',            'Sudamericana'),
(6,  'La sombra del viento',               5,  '978-84-0006-006-0', 'NOVELA',   '2001-04-17', '5ª edición',            'Planeta'),
(7,  'Bodas de sangre',                    6,  '978-84-0007-007-6', 'TEATRO',   '1933-03-08', '2ª edición',            'Cátedra'),
(8,  'Follas novas',                       7,  '978-84-0008-008-2', 'POESIA',   '1880-01-01', 'Edición bilingüe',      'Galaxia'),
(9,  'Cosmos',                             8,  '978-84-0009-009-8', 'CIENCIA',  '1980-10-01', '4ª edición',            'Planeta'),
(10, 'Sapiens: de animales a dioses',      9,  '978-84-0010-010-0', 'HISTORIA', '2011-01-01', '1ª edición',            'Debate'),
(11, 'La historia interminable',           10, '978-84-0011-011-6', 'INFANTIL', '1979-09-01', '6ª edición',            'Alfaguara'),
(12, 'Momo',                               10, '978-84-0012-012-2', 'INFANTIL', '1973-01-01', '2ª edición',            'Alfaguara'),
(13, 'Crónica de una muerte anunciada',    1,  '978-84-0013-013-8', 'NOVELA',   '1981-04-01', '1ª edición',            'Oveja Negra'),
(14, 'Diccionario de uso del español',     2,  NULL,                'OTRO',     '1998-01-01', NULL,                    'Gredos');

-- -------------------------------------------------------------- EJEMPLARES
-- 24 ejemplares. Libros con varios: 1 (x3), 6 (x3), y 2, 3, 4, 9, 10, 11 (x2).
INSERT INTO Ejemplar (id, libro_id, fecha_incorporacion) VALUES
(1,  1,  '2023-01-15'),
(2,  1,  '2023-01-15'),
(3,  1,  '2024-03-10'),
(4,  2,  '2023-02-20'),
(5,  2,  '2023-02-20'),
(6,  3,  '2023-05-08'),
(7,  3,  '2024-06-01'),
(8,  4,  '2023-09-12'),
(9,  4,  '2023-09-12'),
(10, 5,  '2024-01-22'),
(11, 6,  '2023-03-03'),
(12, 6,  '2023-03-03'),
(13, 6,  '2025-02-14'),
(14, 7,  '2024-04-18'),
(15, 8,  '2024-04-18'),
(16, 9,  '2023-11-05'),
(17, 9,  '2025-05-30'),
(18, 10, '2024-02-02'),
(19, 10, '2024-02-02'),
(20, 11, '2023-06-19'),
(21, 11, '2025-01-09'),
(22, 12, '2023-06-19'),
(23, 13, '2024-10-07'),
(24, 14, '2022-09-01');

-- ------------------------------------------------------------------ SOCIOS
-- El socio 6 es menor de edad (lector de libros infantiles).
INSERT INTO Socio (id, nombre, apellidos, fecha_nacimiento) VALUES
(1, 'Lucía',   'Fernández Gómez', '1990-03-14'),
(2, 'Pablo',   'Martínez Ruiz',   '1985-11-02'),
(3, 'Carmen',  'Sánchez López',   '2001-07-21'),
(4, 'Javier',  'Gil Navarro',     '1978-01-30'),
(5, 'Marta',   'Ortiz Blasco',    '1995-09-09'),
(6, 'Hugo',    'Pérez Lasheras',  '2012-05-18'),
(7, 'Elena',   'Cabrero Sanz',    '1969-12-25'),
(8, 'Sergio',  'Lacasa Mur',      '2003-04-03');

-- --------------------------------------------------------------- PRÉSTAMOS
-- No se inserta ejemplar_activo: es una columna generada.
-- Cada ejemplar tiene como máximo un préstamo sin fecha_entrega (restricción UNIQUE).
INSERT INTO Prestamo (id, ejemplar_id, socio_id, fecha_prestamo, fecha_esperada, fecha_entrega) VALUES
-- Devueltos (el 3 se devolvió con retraso)
(1,  1,  1, '2026-09-01', '2026-09-16', '2026-09-14'),
(2,  4,  2, '2026-09-10', '2026-09-25', '2026-09-24'),
(3,  11, 3, '2026-10-01', '2026-10-16', '2026-10-20'),
(4,  20, 6, '2026-10-05', '2026-10-20', '2026-10-18'),
(5,  16, 5, '2026-10-12', '2026-10-27', '2026-10-26'),
(6,  1,  4, '2026-10-20', '2026-11-04', '2026-11-03'),
(7,  6,  7, '2026-11-02', '2026-11-17', '2026-11-15'),
-- Activos y en plazo (a fecha 2026-12-04)
(8,  2,  1, '2026-11-20', '2026-12-05', NULL),
(9,  12, 8, '2026-11-25', '2026-12-10', NULL),
(10, 18, 2, '2026-11-30', '2026-12-15', NULL),
(11, 21, 6, '2026-12-01', '2026-12-16', NULL),
-- Activos y retrasados (fecha esperada ya pasada)
(12, 8,  4, '2026-10-28', '2026-11-12', NULL),
(13, 14, 5, '2026-11-05', '2026-11-20', NULL),
(14, 23, 3, '2026-11-10', '2026-11-25', NULL);

-- Comprobación rápida (opcional):
-- SELECT * FROM ejemplardisponible;   -- deben salir 17 de los 24 ejemplares

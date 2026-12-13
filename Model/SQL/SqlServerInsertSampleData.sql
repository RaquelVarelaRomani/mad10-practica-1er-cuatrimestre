/*
 * SQL Server Script - PracticaMAD
 * Datos adicionales de demostracion para la segunda iteracion.
 * Ejecutar despues de SqlServerCreateTables.sql, solo en desarrollo.
 * No elimina los datos existentes. Actualiza las fechas de alta de los
 * 35 productos de ejemplo para mezclar el catalogo. Los datos se identifican por nombre
 * o por sus claves naturales y no por identificadores numericos fijos.
 */
USE [PracticaMAD];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Now datetime = GETDATE();

    /* 1. Usuarios de ejemplo (password, igual que el script inicial) */
    INSERT INTO UserProfile (loginName, enPassword, firstName, lastName, email, language, country)
    SELECT u.loginName, 'XohImNooBHFR0OVvjcYpJ3NgPQ1qq73WKhHvch0VQtg=',
           u.firstName, u.lastName, u.loginName + '@example.com', 'es', 'ES'
    FROM (VALUES
    ('comprador3', 'Laura', 'Martin'),
    ('comprador4', 'Pablo', 'Santos'),
    ('comprador5', 'Lucia', 'Ruiz'),
    ('comprador6', 'Diego', 'Alonso'),
    ('comprador7', 'Sara', 'Mendez'),
    ('comprador8', 'Hugo', 'Castro')
    ) AS u(loginName, firstName, lastName)
    WHERE NOT EXISTS (SELECT 1 FROM UserProfile p WHERE p.loginName = u.loginName);

    /* 2. Productos: 11 portatiles adicionales para probar la busqueda paginada */
    DECLARE @Products TABLE (productName varchar(150) PRIMARY KEY, categoryName varchar(50), description varchar(1000), sellerName varchar(30));
    INSERT INTO @Products VALUES
    ('Portatil HP Pavilion 15', 'Informatica', '16GB RAM, SSD 512GB', 'vendedor1'),
    ('Portatil ASUS Zenbook 14', 'Informatica', 'Pantalla OLED, SSD 512GB', 'vendedor2'),
    ('Portatil Acer Aspire 5', 'Informatica', 'Intel Core i5, 16GB RAM', 'vendedor1'),
    ('Portatil Dell Inspiron 15', 'Informatica', 'Pantalla Full HD, SSD 1TB', 'vendedor2'),
    ('Portatil Apple MacBook Air M3', 'Informatica', '13 pulgadas, 16GB RAM', 'vendedor1'),
    ('Portatil MSI Modern 14', 'Informatica', 'Intel Core i7, SSD 512GB', 'vendedor2'),
    ('Portatil Lenovo IdeaPad 5', 'Informatica', 'AMD Ryzen 5, 16GB RAM', 'vendedor1'),
    ('Portatil ASUS Vivobook 16', 'Informatica', 'Pantalla 16 pulgadas, SSD 512GB', 'vendedor2'),
    ('Portatil HP ProBook 450', 'Informatica', 'Intel Core i5, 16GB RAM', 'vendedor1'),
    ('Portatil Acer Swift Go 14', 'Informatica', 'Pantalla OLED, SSD 1TB', 'vendedor2'),
    ('Portatil Dell Latitude 5440', 'Informatica', 'Intel Core i5, SSD 512GB', 'vendedor1'),
    ('Monitor LG UltraGear 27', 'Informatica', '144Hz, panel IPS', 'vendedor2'),
    ('Raton Logitech MX Master 3S', 'Informatica', 'Raton inalambrico ergonomico', 'vendedor1'),
    ('Disco SSD Samsung 990 Pro', 'Informatica', '1TB NVMe', 'vendedor2'),
    ('Tablet Apple iPad Air', 'Electronica', 'Pantalla 11 pulgadas', 'vendedor1'),
    ('Smartphone Google Pixel 8', 'Electronica', '128GB, pantalla OLED', 'vendedor2'),
    ('Altavoz JBL Flip 6', 'Electronica', 'Bluetooth, resistente al agua', 'vendedor1'),
    ('Camara Canon EOS R50', 'Electronica', 'Sensor APS-C', 'vendedor2'),
    ('Libro Refactoring - Martin Fowler', 'Libros', 'Mejora del codigo existente', 'vendedor1'),
    ('Libro The Pragmatic Programmer', 'Libros', 'Buenas practicas de desarrollo', 'vendedor2'),
    ('Libro El Hobbit', 'Libros', 'Novela de fantasia', 'vendedor1'),
    ('Freidora de Aire Philips', 'Hogar y Cocina', 'Capacidad 4 litros', 'vendedor2'),
    ('Batidora Bosch ErgoMixx', 'Hogar y Cocina', '800W, accesorios incluidos', 'vendedor1'),
    ('Aspiradora Rowenta Compact', 'Hogar y Cocina', 'Sin bolsa', 'vendedor2'),
    ('Zapatillas Asics Gel Cumulus', 'Deportes', 'Zapatillas de running', 'vendedor1'),
    ('Raqueta Wilson Clash 100', 'Deportes', 'Raqueta de tenis', 'vendedor2');

    IF EXISTS (SELECT 1 FROM @Products p WHERE NOT EXISTS (SELECT 1 FROM Category c WHERE c.categoryName=p.categoryName)
        OR NOT EXISTS (SELECT 1 FROM UserProfile u WHERE u.loginName=p.sellerName))
        THROW 50001, 'Faltan categorias o vendedores del script inicial.', 1;

    /* Fechas variadas y estables para intercalar tipos de productos.
       Solo se actualizan productos de demostracion identificados por nombre y vendedor. */
    DECLARE @ProductDates TABLE (productName varchar(150), sellerName varchar(30), creationDate datetime,
        PRIMARY KEY (productName, sellerName));
    INSERT INTO @ProductDates VALUES
    ('Altavoz JBL Flip 6', 'vendedor1', '20261005'),
    ('Portatil ASUS Zenbook 14', 'vendedor2', '20261004'),
    ('Libro Design Patterns - Gang of Four', 'vendedor2', '20261001'),
    ('Freidora de Aire Philips', 'vendedor2', '20260929'),
    ('Portatil Lenovo ThinkPad T14', 'vendedor1', '20260928'),
    ('Smartphone Samsung Galaxy S23', 'vendedor1', '20260926'),
    ('Raqueta Wilson Clash 100', 'vendedor2', '20260925'),
    ('Portatil HP Pavilion 15', 'vendedor1', '20260922'),
    ('Monitor LG UltraGear 27', 'vendedor2', '20260920'),
    ('Cafetera Superautomatica DeLonghi', 'vendedor1', '20260919'),
    ('Portatil Acer Aspire 5', 'vendedor1', '20260917'),
    ('Libro The Pragmatic Programmer', 'vendedor2', '20260916'),
    ('Camara Canon EOS R50', 'vendedor2', '20260913'),
    ('Portatil Dell Inspiron 15', 'vendedor2', '20260911'),
    ('Bicicleta de Montana Rockrider ST 540', 'vendedor2', '20260910'),
    ('Portatil Apple MacBook Air M3', 'vendedor1', '20260908'),
    ('Raton Logitech MX Master 3S', 'vendedor1', '20260907'),
    ('Libro El Hobbit', 'vendedor1', '20260904'),
    ('Portatil MSI Modern 14', 'vendedor2', '20260902'),
    ('Auriculares Inalambricos Sony WH-1000XM5', 'vendedor2', '20260901'),
    ('Batidora Bosch ErgoMixx', 'vendedor1', '20260830'),
    ('Portatil Lenovo IdeaPad 5', 'vendedor1', '20260829'),
    ('Smartphone Google Pixel 8', 'vendedor2', '20260826'),
    ('Monitor Dell UltraSharp 27 pulgadas 4K', 'vendedor1', '20260824'),
    ('Portatil ASUS Vivobook 16', 'vendedor2', '20260823'),
    ('Zapatillas Asics Gel Cumulus', 'vendedor1', '20260821'),
    ('Libro Clean Code - Robert C. Martin', 'vendedor2', '20260820'),
    ('Portatil HP ProBook 450', 'vendedor1', '20260817'),
    ('Tablet Apple iPad Air', 'vendedor1', '20260815'),
    ('Aspiradora Rowenta Compact', 'vendedor2', '20260814'),
    ('Portatil Acer Swift Go 14', 'vendedor2', '20260812'),
    ('Disco SSD Samsung 990 Pro', 'vendedor2', '20260811'),
    ('Teclado Mecanico Inalambrico Keychron K2', 'vendedor2', '20260808'),
    ('Portatil Dell Latitude 5440', 'vendedor1', '20260806'),
    ('Libro Refactoring - Martin Fowler', 'vendedor1', '20260805');

    INSERT INTO Product (productName, creationDate, description, image, categoryId, sellerId)
    SELECT p.productName, d.creationDate, p.description, NULL, c.categoryId, u.usrId
    FROM @Products p
    JOIN @ProductDates d ON d.productName=p.productName AND d.sellerName=p.sellerName
    JOIN Category c ON c.categoryName=p.categoryName
    JOIN UserProfile u ON u.loginName=p.sellerName
    WHERE NOT EXISTS (SELECT 1 FROM Product x WHERE x.productName=p.productName AND x.sellerId=u.usrId);

    /* Actualiza tambien los datos de ejemplo ya cargados, sin eliminar registros. */
    UPDATE p SET creationDate=d.creationDate
    FROM Product p
    JOIN UserProfile u ON u.usrId=p.sellerId
    JOIN @ProductDates d ON d.productName=p.productName AND d.sellerName=u.loginName
    WHERE p.creationDate<>d.creationDate;

    /* 3. Comentarios: numeros locales del script, no IDs de la base de datos */
    DECLARE @Comments TABLE (sampleNo int PRIMARY KEY, productName varchar(150), loginName varchar(30), commentText varchar(1000));
    INSERT INTO @Comments VALUES
    (1, 'Portatil Lenovo ThinkPad T14', 'comprador1', 'El equipo funciona muy bien para estudiar.'),
    (2, 'Portatil Lenovo ThinkPad T14', 'comprador2', 'La pantalla tiene buena calidad.'),
    (3, 'Portatil Lenovo ThinkPad T14', 'comprador3', 'La bateria dura toda la jornada.'),
    (4, 'Portatil Lenovo ThinkPad T14', 'comprador4', 'El teclado resulta comodo para escribir.'),
    (5, 'Portatil Lenovo ThinkPad T14', 'comprador5', 'El arranque es bastante rapido.'),
    (6, 'Portatil Lenovo ThinkPad T14', 'comprador6', 'Mensaje repetitivo de publicidad (ejemplo de moderacion).'),
    (7, 'Portatil Lenovo ThinkPad T14', 'comprador7', 'La conexion wifi funciona sin problemas.'),
    (8, 'Portatil Lenovo ThinkPad T14', 'comprador8', 'Es ligero y facil de transportar.'),
    (9, 'Portatil Lenovo ThinkPad T14', 'comprador1', 'Me gustaria que tuviese mas puertos USB.'),
    (10, 'Portatil Lenovo ThinkPad T14', 'comprador2', 'La construccion parece resistente.'),
    (11, 'Portatil Lenovo ThinkPad T14', 'comprador3', 'La relacion calidad precio es buena.'),
    (12, 'Portatil Lenovo ThinkPad T14', 'comprador4', 'El cargador ocupa poco espacio.'),
    (13, 'Portatil Lenovo ThinkPad T14', 'comprador5', 'Funciona bien con varias aplicaciones abiertas.'),
    (14, 'Portatil Lenovo ThinkPad T14', 'comprador6', 'Promocion repetitiva no relacionada (ejemplo de moderacion).'),
    (15, 'Portatil Lenovo ThinkPad T14', 'comprador7', 'El sonido es suficiente para videollamadas.'),
    (16, 'Portatil Lenovo ThinkPad T14', 'comprador8', 'La memoria es adecuada para programar.'),
    (17, 'Portatil Lenovo ThinkPad T14', 'comprador1', 'El almacenamiento resulta suficiente.'),
    (18, 'Portatil Lenovo ThinkPad T14', 'comprador2', 'La pantalla se ve bien en interiores.'),
    (19, 'Portatil Lenovo ThinkPad T14', 'comprador3', 'Publicidad ajena al producto (ejemplo de moderacion).'),
    (20, 'Portatil Lenovo ThinkPad T14', 'comprador4', 'El touchpad responde correctamente.'),
    (21, 'Portatil Lenovo ThinkPad T14', 'comprador5', 'El rendimiento cumple mis expectativas.'),
    (22, 'Portatil Lenovo ThinkPad T14', 'comprador6', 'Mensaje fuera de tema (ejemplo de moderacion).'),
    (23, 'Portatil Lenovo ThinkPad T14', 'comprador7', 'Lo recomendaria para uso diario.'),
    (24, 'Portatil HP Pavilion 15', 'comprador8', 'El equipo funciona muy bien para estudiar.'),
    (25, 'Portatil HP Pavilion 15', 'comprador1', 'La pantalla tiene buena calidad.'),
    (26, 'Portatil HP Pavilion 15', 'comprador2', 'La bateria dura toda la jornada.'),
    (27, 'Portatil HP Pavilion 15', 'comprador3', 'El teclado resulta comodo para escribir.'),
    (28, 'Portatil HP Pavilion 15', 'comprador4', 'El arranque es bastante rapido.'),
    (29, 'Portatil HP Pavilion 15', 'comprador5', 'El ventilador hace ruido cuando se exige mucho.'),
    (30, 'Portatil HP Pavilion 15', 'comprador6', 'La conexion wifi funciona sin problemas.'),
    (31, 'Portatil HP Pavilion 15', 'comprador7', 'Es ligero y facil de transportar.'),
    (32, 'Portatil HP Pavilion 15', 'comprador8', 'Me gustaria que tuviese mas puertos USB.'),
    (33, 'Portatil HP Pavilion 15', 'comprador1', 'La construccion parece resistente.'),
    (34, 'Portatil HP Pavilion 15', 'comprador2', 'La relacion calidad precio es buena.'),
    (35, 'Portatil HP Pavilion 15', 'comprador3', 'El cargador ocupa poco espacio.'),
    (36, 'Auriculares Inalambricos Sony WH-1000XM5', 'comprador4', 'El sonido es claro.'),
    (37, 'Auriculares Inalambricos Sony WH-1000XM5', 'comprador5', 'Son comodos durante varias horas.'),
    (38, 'Auriculares Inalambricos Sony WH-1000XM5', 'comprador6', 'La funda protege bien.'),
    (39, 'Auriculares Inalambricos Sony WH-1000XM5', 'comprador7', 'El precio es elevado.'),
    (40, 'Auriculares Inalambricos Sony WH-1000XM5', 'comprador8', 'La bateria cumple lo anunciado.'),
    (41, 'Libro Clean Code - Robert C. Martin', 'comprador1', 'Los ejemplos ayudan a entender las ideas.'),
    (42, 'Libro Clean Code - Robert C. Martin', 'comprador2', 'Muy util para preparar las practicas.'),
    (43, 'Libro Clean Code - Robert C. Martin', 'comprador3', 'Algunos ejemplos se han quedado antiguos.'),
    (44, 'Libro Clean Code - Robert C. Martin', 'comprador4', 'La lectura merece la pena.'),
    (45, 'Monitor Dell UltraSharp 27 pulgadas 4K', 'comprador5', 'Los colores se ven muy bien.'),
    (46, 'Monitor Dell UltraSharp 27 pulgadas 4K', 'comprador6', 'La base permite ajustar la altura.'),
    (47, 'Monitor Dell UltraSharp 27 pulgadas 4K', 'comprador7', 'Buena resolucion para trabajar.'),
    (48, 'Monitor Dell UltraSharp 27 pulgadas 4K', 'comprador8', 'El embalaje llego en buen estado.'),
    (49, 'Cafetera Superautomatica DeLonghi', 'comprador1', 'El cafe sale muy bien.'),
    (50, 'Cafetera Superautomatica DeLonghi', 'comprador2', 'La limpieza es sencilla.'),
    (51, 'Cafetera Superautomatica DeLonghi', 'comprador3', 'Hace bastante ruido al moler.'),
    (52, 'Bicicleta de Montana Rockrider ST 540', 'comprador4', 'Los frenos responden bien.'),
    (53, 'Bicicleta de Montana Rockrider ST 540', 'comprador5', 'Es comoda en rutas cortas.'),
    (54, 'Bicicleta de Montana Rockrider ST 540', 'comprador6', 'El cambio funciona correctamente.'),
    (55, 'Monitor LG UltraGear 27', 'comprador7', 'La imagen es fluida.'),
    (56, 'Libro El Hobbit', 'comprador8', 'Una lectura muy entretenida.'),
    (57, 'Portatil ASUS Zenbook 14', 'comprador4', 'La pantalla OLED destaca por sus colores y contraste.'),
    (58, 'Portatil ASUS Zenbook 14', 'comprador8', 'Lo llevo a clase todos los dias y apenas pesa.'),
    (59, 'Portatil ASUS Zenbook 14', 'comprador4', 'La autonomia baja bastante si uso el brillo al maximo.'),
    (60, 'Portatil Acer Aspire 5', 'comprador5', 'Va bien para ofimatica y navegar con varias pestanas.'),
    (61, 'Portatil Acer Aspire 5', 'comprador1', 'Por este precio me parece una compra acertada.'),
    (62, 'Portatil Acer Aspire 5', 'comprador5', 'La carcasa se marca con facilidad.'),
    (63, 'Portatil Dell Inspiron 15', 'comprador6', 'La pantalla es amplia para trabajar con documentos.'),
    (64, 'Portatil Dell Inspiron 15', 'comprador2', 'El SSD permite abrir los programas sin esperas.'),
    (65, 'Portatil Dell Inspiron 15', 'comprador6', 'Pesa un poco mas de lo que esperaba.'),
    (66, 'Portatil Apple MacBook Air M3', 'comprador7', 'Muy silencioso incluso con varias aplicaciones abiertas.'),
    (67, 'Portatil Apple MacBook Air M3', 'comprador3', 'La bateria aguanta un dia entero de universidad.'),
    (68, 'Portatil Apple MacBook Air M3', 'comprador7', 'Echo de menos tener mas conexiones disponibles.'),
    (69, 'Portatil MSI Modern 14', 'comprador8', 'El procesador responde bien al compilar proyectos.'),
    (70, 'Portatil MSI Modern 14', 'comprador4', 'La ventilacion se nota cuando compilo durante mucho tiempo.'),
    (71, 'Portatil MSI Modern 14', 'comprador8', 'Buen tamano para llevar en la mochila.'),
    (72, 'Portatil Lenovo IdeaPad 5', 'comprador1', 'El teclado es comodo y tiene buen recorrido.'),
    (73, 'Portatil Lenovo IdeaPad 5', 'comprador5', 'La pantalla podria tener algo mas de brillo.'),
    (74, 'Portatil Lenovo IdeaPad 5', 'comprador1', 'Lo uso para estudiar y me da buen resultado.'),
    (75, 'Portatil ASUS Vivobook 16', 'comprador2', 'Las 16 pulgadas son perfectas para dividir la pantalla.'),
    (76, 'Portatil ASUS Vivobook 16', 'comprador6', 'El acabado me parece bonito y sencillo.'),
    (77, 'Portatil ASUS Vivobook 16', 'comprador2', 'El cargador es un poco voluminoso.'),
    (78, 'Portatil HP ProBook 450', 'comprador3', 'Me gusta la sensacion de solidez de la carcasa.'),
    (79, 'Portatil HP ProBook 450', 'comprador7', 'La webcam cumple para reuniones de trabajo.'),
    (80, 'Portatil Acer Swift Go 14', 'comprador1', 'Es muy ligero para llevarlo de viaje.'),
    (81, 'Portatil Acer Swift Go 14', 'comprador5', 'Los negros de la pantalla OLED son excelentes.'),
    (82, 'Portatil Acer Swift Go 14', 'comprador1', 'La bateria me parece suficiente para su tamano.'),
    (83, 'Monitor LG UltraGear 27', 'comprador2', 'Los juegos se ven fluidos a alta frecuencia.'),
    (84, 'Monitor LG UltraGear 27', 'comprador6', 'El soporte ocupa bastante espacio en el escritorio.'),
    (85, 'Monitor LG UltraGear 27', 'comprador2', 'Buena nitidez y colores por el precio.'),
    (86, 'Raton Logitech MX Master 3S', 'comprador3', 'La rueda de desplazamiento es muy precisa.'),
    (87, 'Raton Logitech MX Master 3S', 'comprador7', 'Los clics son discretos y no molestan.'),
    (88, 'Raton Logitech MX Master 3S', 'comprador3', 'Es comodo para manos grandes, pero algo pesado.'),
    (89, 'Disco SSD Samsung 990 Pro', 'comprador4', 'Las transferencias de archivos son muy rapidas.'),
    (90, 'Disco SSD Samsung 990 Pro', 'comprador8', 'La instalacion fue sencilla en mi ordenador.'),
    (91, 'Disco SSD Samsung 990 Pro', 'comprador4', 'Lo compraria otra vez para ampliar el almacenamiento.'),
    (92, 'Tablet Apple iPad Air', 'comprador5', 'La pantalla responde muy bien al dibujar.'),
    (93, 'Tablet Apple iPad Air', 'comprador1', 'Muy practica para tomar apuntes en clase.'),
    (94, 'Tablet Apple iPad Air', 'comprador5', 'Los accesorios originales me parecen caros.'),
    (95, 'Smartphone Google Pixel 8', 'comprador6', 'Las fotos nocturnas tienen muy buen resultado.'),
    (96, 'Smartphone Google Pixel 8', 'comprador2', 'El sistema va fluido en el uso diario.'),
    (97, 'Smartphone Google Pixel 8', 'comprador6', 'Con uso intenso necesito cargarlo por la tarde.'),
    (98, 'Altavoz JBL Flip 6', 'comprador7', 'Suena bastante bien para su tamano.'),
    (99, 'Altavoz JBL Flip 6', 'comprador3', 'Lo llevo a la piscina sin preocuparme por salpicaduras.'),
    (100, 'Altavoz JBL Flip 6', 'comprador7', 'Los graves se notan incluso a volumen bajo.'),
    (101, 'Camara Canon EOS R50', 'comprador8', 'El enfoque automatico me facilita hacer fotos en movimiento.'),
    (102, 'Camara Canon EOS R50', 'comprador4', 'Es una camara ligera para empezar a hacer videos.'),
    (103, 'Camara Canon EOS R50', 'comprador8', 'Me gustaria que incluyese otra bateria.'),
    (104, 'Libro Refactoring - Martin Fowler', 'comprador1', 'Los ejemplos explican muy bien como mejorar codigo existente.'),
    (105, 'Libro Refactoring - Martin Fowler', 'comprador5', 'Me ha servido para entender cuando aplicar refactorizaciones.'),
    (106, 'Libro Refactoring - Martin Fowler', 'comprador1', 'Conviene tener conocimientos previos para aprovecharlo.'),
    (107, 'Libro The Pragmatic Programmer', 'comprador2', 'Los consejos se aplican muy bien a proyectos reales.'),
    (108, 'Libro The Pragmatic Programmer', 'comprador6', 'Es un buen complemento para la carrera.'),
    (109, 'Libro The Pragmatic Programmer', 'comprador2', 'Se lee facilmente aunque algunos capitulos son densos.'),
    (110, 'Libro Design Patterns - Gang of Four', 'comprador3', 'Es una referencia muy buena para patrones de diseno.'),
    (111, 'Libro Design Patterns - Gang of Four', 'comprador7', 'Algunos ejemplos necesitan un poco de paciencia.'),
    (112, 'Libro Design Patterns - Gang of Four', 'comprador3', 'Me ayuda a repasar conceptos de arquitectura.'),
    (113, 'Freidora de Aire Philips', 'comprador4', 'Las patatas quedan crujientes con poco aceite.'),
    (114, 'Freidora de Aire Philips', 'comprador8', 'La cesta se limpia con facilidad.'),
    (115, 'Freidora de Aire Philips', 'comprador4', 'Para una familia grande se queda algo pequena.'),
    (116, 'Batidora Bosch ErgoMixx', 'comprador5', 'Tritura verduras sin dejar trozos grandes.'),
    (117, 'Batidora Bosch ErgoMixx', 'comprador1', 'El mango es comodo de sujetar.'),
    (118, 'Batidora Bosch ErgoMixx', 'comprador5', 'Los accesorios se desmontan rapidamente para limpiar.'),
    (119, 'Aspiradora Rowenta Compact', 'comprador6', 'Aspira bien el polvo y los pelos de mascota.'),
    (120, 'Aspiradora Rowenta Compact', 'comprador2', 'Es facil de guardar en un armario pequeno.'),
    (121, 'Aspiradora Rowenta Compact', 'comprador6', 'Hace mas ruido del que esperaba.'),
    (122, 'Zapatillas Asics Gel Cumulus', 'comprador7', 'La amortiguacion es agradable en carreras largas.'),
    (123, 'Zapatillas Asics Gel Cumulus', 'comprador3', 'La talla coincide con la que uso habitualmente.'),
    (124, 'Zapatillas Asics Gel Cumulus', 'comprador7', 'Me gustan para entrenar varios dias a la semana.'),
    (125, 'Teclado Mecanico Inalambrico Keychron K2', 'comprador8', 'Los interruptores tienen un tacto agradable.'),
    (126, 'Teclado Mecanico Inalambrico Keychron K2', 'comprador4', 'Puedo cambiar facilmente entre el ordenador y la tablet.'),
    (127, 'Teclado Mecanico Inalambrico Keychron K2', 'comprador8', 'El sonido de las teclas se nota en una oficina tranquila.');

    /* Cada producto de ejemplo debe identificarse sin ambiguedad. */
    IF EXISTS (SELECT 1 FROM @Comments s WHERE (SELECT COUNT(*) FROM Product p WHERE p.productName=s.productName) <> 1
        OR NOT EXISTS (SELECT 1 FROM UserProfile u WHERE u.loginName=s.loginName))
        THROW 50002, 'Falta un producto o usuario inicial, o hay productos con nombre ambiguo.', 1;

    INSERT INTO Comment (productId, userId, commentText, commentDate, isInReview)
    SELECT p.productId, u.usrId, s.commentText,
           CASE WHEN s.sampleNo <= 56 THEN
               CASE WHEN DATEADD(day, -s.sampleNo, @Now) < p.creationDate
                   THEN p.creationDate ELSE DATEADD(day, -s.sampleNo, @Now) END
           ELSE DATEADD(hour, -((s.sampleNo - 57) * 11 + 24), @Now) END, 0
    FROM @Comments s
    JOIN Product p ON p.productName=s.productName
    JOIN UserProfile u ON u.loginName=s.loginName
    WHERE NOT EXISTS (SELECT 1 FROM Comment c WHERE c.productId=p.productId AND c.userId=u.usrId AND c.commentText=s.commentText);

    DECLARE @CommentIds TABLE (sampleNo int PRIMARY KEY, commentId bigint NOT NULL);
    INSERT INTO @CommentIds
    SELECT s.sampleNo, MIN(c.commentId)
    FROM @Comments s
    JOIN Product p ON p.productName=s.productName
    JOIN UserProfile u ON u.loginName=s.loginName
    JOIN Comment c ON c.productId=p.productId AND c.userId=u.usrId AND c.commentText=s.commentText
    GROUP BY s.sampleNo;

    /* 4. Etiquetas y asociaciones. Algunas etiquetas quedan sin uso. */
    INSERT INTO Tag (tagName)
    SELECT t.tagName FROM (VALUES
    ('ganga'),
    ('calidad'),
    ('recomendado'),
    ('rapido'),
    ('pesimo'),
    ('oferta'),
    ('bateria'),
    ('pantalla'),
    ('comodo'),
    ('ligero'),
    ('rendimiento'),
    ('ruidoso'),
    ('caro'),
    ('resistente'),
    ('practico'),
    ('diseno'),
    ('facil'),
    ('mejorable'),
    ('lectura'),
    ('sonido'),
    ('accesorios'),
    ('almacenamiento'),
    ('amortiguacion'),
    ('aprendizaje'),
    ('capacidad'),
    ('cocina'),
    ('compacto'),
    ('conectividad'),
    ('deporte'),
    ('ergonomico'),
    ('estudiantes'),
    ('fluido'),
    ('fotografia'),
    ('gaming'),
    ('instalacion'),
    ('limpieza'),
    ('materiales'),
    ('ofimatica'),
    ('portabilidad'),
    ('precision'),
    ('principiantes'),
    ('programacion'),
    ('running'),
    ('silencioso'),
    ('talla'),
    ('teclado'),
    ('util')
    ) AS t(tagName)
    WHERE NOT EXISTS (SELECT 1 FROM Tag x WHERE x.tagName=t.tagName);

    INSERT INTO CommentTag (commentId, tagId)
    SELECT c.commentId, t.tagId
    FROM (VALUES
    (1, 'calidad'),
    (1, 'recomendado'),
    (2, 'calidad'),
    (2, 'recomendado'),
    (3, 'rendimiento'),
    (4, 'calidad'),
    (4, 'recomendado'),
    (4, 'oferta'),
    (6, 'rendimiento'),
    (7, 'calidad'),
    (7, 'recomendado'),
    (8, 'calidad'),
    (8, 'recomendado'),
    (8, 'oferta'),
    (9, 'rendimiento'),
    (11, 'calidad'),
    (11, 'recomendado'),
    (12, 'rendimiento'),
    (12, 'oferta'),
    (13, 'calidad'),
    (13, 'recomendado'),
    (14, 'calidad'),
    (14, 'recomendado'),
    (16, 'calidad'),
    (16, 'recomendado'),
    (16, 'oferta'),
    (17, 'calidad'),
    (17, 'recomendado'),
    (18, 'rendimiento'),
    (19, 'calidad'),
    (19, 'recomendado'),
    (21, 'rendimiento'),
    (22, 'calidad'),
    (22, 'recomendado'),
    (23, 'calidad'),
    (23, 'recomendado'),
    (24, 'rendimiento'),
    (24, 'oferta'),
    (26, 'calidad'),
    (26, 'recomendado'),
    (27, 'rendimiento'),
    (28, 'calidad'),
    (28, 'recomendado'),
    (28, 'oferta'),
    (29, 'calidad'),
    (29, 'recomendado'),
    (31, 'calidad'),
    (31, 'recomendado'),
    (32, 'calidad'),
    (32, 'recomendado'),
    (32, 'oferta'),
    (33, 'rendimiento'),
    (34, 'calidad'),
    (34, 'recomendado'),
    (36, 'sonido'),
    (36, 'oferta'),
    (37, 'sonido'),
    (37, 'recomendado'),
    (38, 'sonido'),
    (38, 'recomendado'),
    (39, 'sonido'),
    (41, 'lectura'),
    (41, 'recomendado'),
    (42, 'lectura'),
    (43, 'lectura'),
    (43, 'recomendado'),
    (44, 'lectura'),
    (44, 'recomendado'),
    (44, 'oferta'),
    (46, 'practico'),
    (46, 'recomendado'),
    (47, 'practico'),
    (47, 'recomendado'),
    (48, 'practico'),
    (48, 'oferta'),
    (49, 'practico'),
    (49, 'recomendado'),
    (51, 'practico'),
    (52, 'practico'),
    (52, 'recomendado'),
    (52, 'oferta'),
    (53, 'practico'),
    (53, 'recomendado'),
    (54, 'practico'),
    (56, 'lectura'),
    (56, 'recomendado'),
    (56, 'oferta'),
    (1, 'rapido'),
    (2, 'pantalla'),
    (3, 'bateria'),
    (4, 'comodo'),
    (6, 'ruidoso'),
    (8, 'ligero'),
    (10, 'resistente'),
    (11, 'ganga'),
    (14, 'mejorable'),
    (19, 'pesimo'),
    (22, 'diseno'),
    (37, 'caro'),
    (48, 'facil'),
    (57, 'pantalla'),
    (57, 'diseno'),
    (57, 'calidad'),
    (58, 'ligero'),
    (58, 'portabilidad'),
    (58, 'estudiantes'),
    (59, 'bateria'),
    (59, 'mejorable'),
    (60, 'ofimatica'),
    (60, 'rendimiento'),
    (61, 'calidad'),
    (61, 'ganga'),
    (61, 'recomendado'),
    (62, 'materiales'),
    (62, 'mejorable'),
    (63, 'pantalla'),
    (63, 'ofimatica'),
    (64, 'rapido'),
    (64, 'rendimiento'),
    (66, 'silencioso'),
    (66, 'rendimiento'),
    (66, 'calidad'),
    (67, 'bateria'),
    (67, 'estudiantes'),
    (67, 'recomendado'),
    (68, 'conectividad'),
    (68, 'mejorable'),
    (68, 'caro'),
    (69, 'programacion'),
    (69, 'rapido'),
    (69, 'rendimiento'),
    (70, 'ruidoso'),
    (70, 'mejorable'),
    (71, 'portabilidad'),
    (71, 'ligero'),
    (72, 'teclado'),
    (72, 'comodo'),
    (72, 'calidad'),
    (73, 'pantalla'),
    (73, 'mejorable'),
    (74, 'estudiantes'),
    (74, 'recomendado'),
    (75, 'pantalla'),
    (75, 'ofimatica'),
    (76, 'diseno'),
    (76, 'calidad'),
    (77, 'accesorios'),
    (77, 'mejorable'),
    (79, 'ofimatica'),
    (79, 'practico'),
    (80, 'ligero'),
    (80, 'portabilidad'),
    (80, 'recomendado'),
    (81, 'pantalla'),
    (81, 'calidad'),
    (82, 'bateria'),
    (83, 'gaming'),
    (83, 'pantalla'),
    (83, 'fluido'),
    (84, 'diseno'),
    (84, 'mejorable'),
    (85, 'calidad'),
    (85, 'oferta'),
    (85, 'recomendado'),
    (86, 'precision'),
    (86, 'ofimatica'),
    (86, 'calidad'),
    (87, 'silencioso'),
    (87, 'comodo'),
    (88, 'ergonomico'),
    (88, 'mejorable'),
    (89, 'rapido'),
    (89, 'almacenamiento'),
    (89, 'rendimiento'),
    (90, 'facil'),
    (90, 'instalacion'),
    (92, 'pantalla'),
    (92, 'precision'),
    (92, 'diseno'),
    (93, 'estudiantes'),
    (93, 'practico'),
    (93, 'portabilidad'),
    (94, 'accesorios'),
    (94, 'caro'),
    (95, 'fotografia'),
    (95, 'calidad'),
    (95, 'recomendado'),
    (96, 'fluido'),
    (96, 'rendimiento'),
    (97, 'bateria'),
    (97, 'mejorable'),
    (98, 'sonido'),
    (98, 'calidad'),
    (98, 'portabilidad'),
    (99, 'resistente'),
    (99, 'practico'),
    (100, 'sonido'),
    (100, 'recomendado'),
    (101, 'fotografia'),
    (101, 'precision'),
    (101, 'facil'),
    (102, 'ligero'),
    (102, 'portabilidad'),
    (102, 'principiantes'),
    (103, 'bateria'),
    (103, 'accesorios'),
    (103, 'mejorable'),
    (105, 'programacion'),
    (105, 'util'),
    (105, 'recomendado'),
    (106, 'aprendizaje'),
    (107, 'programacion'),
    (107, 'util'),
    (107, 'recomendado'),
    (108, 'estudiantes'),
    (108, 'lectura'),
    (108, 'aprendizaje'),
    (109, 'lectura'),
    (109, 'mejorable'),
    (110, 'programacion'),
    (110, 'aprendizaje'),
    (110, 'calidad'),
    (111, 'lectura'),
    (111, 'mejorable'),
    (112, 'util'),
    (112, 'recomendado'),
    (113, 'cocina'),
    (113, 'recomendado'),
    (113, 'calidad'),
    (114, 'limpieza'),
    (114, 'facil'),
    (114, 'practico'),
    (115, 'capacidad'),
    (115, 'mejorable'),
    (116, 'cocina'),
    (116, 'rendimiento'),
    (116, 'calidad'),
    (118, 'accesorios'),
    (118, 'limpieza'),
    (118, 'facil'),
    (119, 'limpieza'),
    (119, 'rendimiento'),
    (119, 'recomendado'),
    (120, 'practico'),
    (120, 'compacto'),
    (121, 'ruidoso'),
    (121, 'mejorable'),
    (122, 'running'),
    (122, 'amortiguacion'),
    (122, 'comodo'),
    (123, 'talla'),
    (123, 'recomendado'),
    (124, 'deporte'),
    (124, 'calidad'),
    (125, 'teclado'),
    (125, 'comodo'),
    (125, 'calidad'),
    (126, 'conectividad'),
    (126, 'practico'),
    (127, 'ruidoso'),
    (127, 'mejorable')
    ) AS s(sampleNo, tagName)
    JOIN @CommentIds c ON c.sampleNo=s.sampleNo
    JOIN Tag t ON t.tagName=s.tagName
    WHERE NOT EXISTS (SELECT 1 FROM CommentTag ct WHERE ct.commentId=c.commentId AND ct.tagId=t.tagId);

    /* 5. Reportes: 1, 2, 3 y 4 reportes de usuarios distintos. */
    INSERT INTO CommentReport (commentId, userId, reason, reportDate)
    SELECT c.commentId, u.usrId, s.reason, @Now
    FROM (VALUES
    (6, 'comprador1', 'Contenido poco apropiado'),
    (19, 'comprador1', 'Comentario ofensivo'),
    (19, 'comprador2', 'Contenido inapropiado'),
    (22, 'comprador1', 'Posible spam'),
    (22, 'comprador2', 'Contenido inapropiado'),
    (22, 'comprador3', 'Comentario ofensivo'),
    (14, 'comprador1', 'Contenido inapropiado'),
    (14, 'comprador2', 'Posible spam'),
    (14, 'comprador3', 'Comentario ofensivo'),
    (14, 'comprador4', 'Contenido poco apropiado')
    ) AS s(sampleNo, loginName, reason)
    JOIN @CommentIds c ON c.sampleNo=s.sampleNo
    JOIN UserProfile u ON u.loginName=s.loginName
    WHERE NOT EXISTS (SELECT 1 FROM CommentReport r WHERE r.commentId=c.commentId AND r.userId=u.usrId);

    /* Al insertar por SQL no se ejecuta CommentService.ReportComment.
       Reproducimos su umbral de 3 reportes solo para los comentarios de ejemplo. */
    UPDATE c SET isInReview=1
    FROM Comment c JOIN @CommentIds s ON s.commentId=c.commentId
    WHERE (SELECT COUNT(*) FROM CommentReport r WHERE r.commentId=c.commentId)>=3;

    /* 6. Valoraciones de vendedores, sin duplicados por vendedor/producto/comprador */
    INSERT INTO SellerRating (sellerId, productId, buyerUserId, score, comment, ratingDate)
    SELECT p.sellerId, p.productId, u.usrId, s.score, s.comment, DATEADD(day, -s.score, @Now)
    FROM (VALUES
    ('Portatil HP Pavilion 15', 'comprador1', 3, 'Buena comunicacion.'),
    ('Portatil ASUS Zenbook 14', 'comprador2', 4, 'Entrega puntual.'),
    ('Portatil Acer Aspire 5', 'comprador3', 5, 'Todo correcto.'),
    ('Portatil Dell Inspiron 15', 'comprador4', 3, 'Buena comunicacion.'),
    ('Portatil Apple MacBook Air M3', 'comprador5', 4, 'Entrega puntual.'),
    ('Portatil MSI Modern 14', 'comprador6', 5, 'Todo correcto.'),
    ('Portatil Lenovo IdeaPad 5', 'comprador7', 3, 'Buena comunicacion.'),
    ('Portatil ASUS Vivobook 16', 'comprador8', 4, 'Entrega puntual.'),
    ('Portatil HP ProBook 450', 'comprador1', 5, 'Todo correcto.'),
    ('Portatil Acer Swift Go 14', 'comprador2', 3, 'Buena comunicacion.'),
    ('Portatil Dell Latitude 5440', 'comprador3', 4, 'Entrega puntual.'),
    ('Monitor LG UltraGear 27', 'comprador4', 5, 'Todo correcto.'),
    ('Raton Logitech MX Master 3S', 'comprador5', 3, 'Buena comunicacion.'),
    ('Disco SSD Samsung 990 Pro', 'comprador6', 4, 'Entrega puntual.'),
    ('Tablet Apple iPad Air', 'comprador7', 5, 'Todo correcto.'),
    ('Smartphone Google Pixel 8', 'comprador8', 3, 'Buena comunicacion.'),
    ('Altavoz JBL Flip 6', 'comprador1', 4, 'Entrega puntual.'),
    ('Camara Canon EOS R50', 'comprador2', 5, 'Todo correcto.'),
    ('Libro Refactoring - Martin Fowler', 'comprador3', 3, 'Buena comunicacion.'),
    ('Libro The Pragmatic Programmer', 'comprador4', 4, 'Entrega puntual.'),
    ('Libro El Hobbit', 'comprador5', 5, 'Todo correcto.'),
    ('Freidora de Aire Philips', 'comprador6', 3, 'Buena comunicacion.'),
    ('Batidora Bosch ErgoMixx', 'comprador7', 4, 'Entrega puntual.'),
    ('Aspiradora Rowenta Compact', 'comprador8', 5, 'Todo correcto.'),
    ('Zapatillas Asics Gel Cumulus', 'comprador1', 3, 'Buena comunicacion.'),
    ('Raqueta Wilson Clash 100', 'comprador2', 4, 'Entrega puntual.'),
    ('Portatil HP Pavilion 15', 'comprador8', 4, 'Respondio a todas mis dudas.')
    ) AS s(productName, loginName, score, comment)
    JOIN @Products d ON d.productName=s.productName
    JOIN UserProfile v ON v.loginName=d.sellerName
    JOIN Product p ON p.productName=s.productName AND p.sellerId=v.usrId
    JOIN UserProfile u ON u.loginName=s.loginName
    WHERE p.sellerId<>u.usrId AND NOT EXISTS (SELECT 1 FROM SellerRating r
        WHERE r.sellerId=p.sellerId AND r.productId=p.productId AND r.buyerUserId=u.usrId);

    COMMIT TRANSACTION;
    PRINT 'Datos adicionales insertados correctamente.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

/* Resumen para comprobar los datos cargados */
SELECT 'Productos' AS Tabla, COUNT(*) AS Total FROM Product
UNION ALL SELECT 'Comentarios', COUNT(*) FROM Comment
UNION ALL SELECT 'Etiquetas', COUNT(*) FROM Tag
UNION ALL SELECT 'Asociaciones', COUNT(*) FROM CommentTag
UNION ALL SELECT 'Reportes', COUNT(*) FROM CommentReport
UNION ALL SELECT 'Valoraciones', COUNT(*) FROM SellerRating;

SELECT p.productName, COUNT(c.commentId) AS TotalComentarios
FROM Product p LEFT JOIN Comment c ON c.productId=p.productId
GROUP BY p.productId,p.productName ORDER BY TotalComentarios DESC;
GO

/* Distribucion de etiquetas y orden del catalogo, utiles para las pruebas. */
SELECT t.tagName, COUNT(ct.commentId) AS Frecuencia
FROM Tag t LEFT JOIN CommentTag ct ON ct.tagId=t.tagId
GROUP BY t.tagId,t.tagName ORDER BY Frecuencia DESC,t.tagName;
SELECT productName,creationDate FROM Product ORDER BY creationDate DESC,productName ASC;
GO

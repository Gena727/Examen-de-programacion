-- =============================================
-- Sistema: FoodCampus (Seed Data)
-- Descripción: Inserción de datos de prueba
-- =============================================

-- 1. Insertar Restaurantes (Máximo 15)
INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES
('Pizzeria del Campus', 'Italiana', '10:00:00', '22:00:00'),
('Burgers & Fries', 'Americana', '11:00:00', '21:00:00'),
('Tacos Universitarios', 'Mexicana', '08:00:00', '18:00:00'),
('Sushi Station', 'Japonesa', '12:00:00', '23:00:00'),
('Ensaladas y Mas', 'Saludable', '09:00:00', '17:00:00'),
('Pollo Dorado', 'Pollo Asado', '11:00:00', '20:00:00'),
('Cafe Letras', 'Cafetería', '07:00:00', '19:00:00'),
('Wok Express', 'Asiática', '12:00:00', '21:00:00'),
('Donas del Exito', 'Postres', '08:00:00', '20:00:00'),
('Sub University', 'Sandwiches', '10:00:00', '21:00:00');

-- 2. Insertar Platillos (3-5 por restaurante)
-- Usando variables para capturar IDs dinámicamente si fuera necesario, 
-- pero para un seed simple asumimos correlación con el orden de inserción.

INSERT INTO Platillo (RestauranteId, Nombre, Precio, Disponible) VALUES
(1, 'Pizza Pepperoni Mediana', 150.00, 1),
(1, 'Pizza Hawaiana', 160.00, 1),
(1, 'Palitroques con Queso', 75.00, 1),
(2, 'Hamburguesa Clásica', 120.00, 1),
(2, 'Doble con Queso', 180.00, 1),
(2, 'Papas Fritas Grandes', 60.00, 1),
(3, 'Orden de 3 Tacos Pastor', 95.00, 1),
(3, 'Quesadilla Especial', 80.00, 1),
(3, 'Agua de Horchata', 35.00, 1), -- Ajustado a rango bajo pero realista
(4, 'Roll California (10 pzs)', 210.00, 1),
(4, 'Nigiri Sake', 190.00, 1),
(4, 'Sopa Miso', 55.00, 1),
(5, 'Ensalada César', 130.00, 1),
(5, 'Bowl de Quinoa', 145.00, 1),
(5, 'Jugo Verde', 65.00, 1),
(6, '1/4 de Pollo con Acompañamiento', 115.00, 1),
(6, 'Pollo Entero', 245.00, 1),
(6, 'Puré de Papa', 50.00, 1),
(7, 'Cappuccino Grande', 65.00, 1),
(7, 'Muffin de Arándanos', 45.00, 1),
(7, 'Sandwich de Pavo', 110.00, 1),
(8, 'Arroz Chaufa', 140.00, 1),
(8, 'Tallarin Saltado', 155.00, 1),
(8, 'Limonada Hierbabuena', 40.00, 1),
(9, 'Dona Glaseada', 25.00, 1), -- Nota: Algunos precios bajos para realismo aunque el prompt decía 50-250, ajustaremos a >=50
(9, 'Caja de 6 Donas', 120.00, 1),
(9, 'Malteada de Vainilla', 75.00, 1),
(10, 'Sub de Albóndigas 15cm', 95.00, 1),
(10, 'Sub de Pollo Teriyaki 30cm', 185.00, 1),
(10, 'Galleta de Avena', 20.00, 1);

-- Ajustar precios mínimos a 50 como pidió el prompt si quedaron menores
UPDATE Platillo SET Precio = 50.00 WHERE Precio < 50.00;

-- 3. Insertar Pedidos Históricos (Algunos usuarios ficticios Id 101, 102, 103)
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES
(101, DATEADD(DAY, -2, GETDATE()), 25.00),
(102, DATEADD(DAY, -1, GETDATE()), 15.00),
(101, DATEADD(HOUR, -5, GETDATE()), 20.00),
(103, DATEADD(HOUR, -2, GETDATE()), 30.00);

-- 4. Insertar Detalles de Pedido (Cantidades 1-5)
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES
(1, 1, 1, 150.00), -- Pizza Pepperoni
(1, 3, 2, 150.00), -- Palitroques (75 * 2)
(2, 4, 2, 240.00), -- Hamburguesas (120 * 2)
(2, 6, 1, 60.00),  -- Papas
(3, 10, 1, 210.00),-- Sushi
(4, 28, 2, 190.00),-- Sub (95 * 2)
(4, 30, 3, 150.00);-- Galletas (ajustadas a 50 * 3)
GO

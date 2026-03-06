Actúa como un arquitecto senior de bases de datos especializado en SQL Server.

Necesito crear el script SQL para la base de datos de un sistema llamado FoodCampus, un sistema de delivery universitario.

La base de datos estará alojada en Somee y debe ser compatible con SQL Server.

Debes crear las siguientes tablas:

Restaurante
- Id (INT IDENTITY PRIMARY KEY)
- Nombre (NVARCHAR(100) NOT NULL)
- Especialidad (NVARCHAR(100))
- HorarioApertura (TIME)
- HorarioCierre (TIME)

Platillo
- Id (INT IDENTITY PRIMARY KEY)
- RestauranteId (INT FOREIGN KEY)
- Nombre (NVARCHAR(100) NOT NULL)
- Precio (DECIMAL(10,2) NOT NULL)
- Disponible (BIT)

Pedido
- IdPedido (INT IDENTITY PRIMARY KEY)
- IdUsuario (INT NOT NULL)
- FechaHora (DATETIME NOT NULL)
- CostoEnvio (DECIMAL(10,2) NOT NULL CHECK(CostoEnvio >= 0))

DetallePedido
- IdDetalle (INT IDENTITY PRIMARY KEY)
- IdPedido (INT FOREIGN KEY)
- IdPlatillo (INT FOREIGN KEY)
- Cantidad (INT NOT NULL CHECK(Cantidad > 0))
- Subtotal (DECIMAL(10,2) NOT NULL)

Requisitos importantes:

1. Debe ser compatible con SQL Server.
2. Usar claves foráneas correctamente.
3. Incluir restricciones CHECK.
4. Incluir ON DELETE CASCADE donde tenga sentido.
5. Optimizar para un sistema pequeño (Somee límite 30MB).

Devuelve solo el script SQL listo para ejecutar.
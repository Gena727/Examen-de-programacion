-- =============================================
-- Sistema: FoodCampus (Delivery Universitario)
-- Descripción: Script de creación de tablas
-- Compatibilidad: SQL Server (Somee)
-- =============================================

-- Tabla: Restaurante
CREATE TABLE Restaurante (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100),
    HorarioApertura TIME,
    HorarioCierre TIME
);

-- Tabla: Platillo
CREATE TABLE Platillo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RestauranteId INT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Disponible BIT DEFAULT 1,
    CONSTRAINT FK_Platillo_Restaurante FOREIGN KEY (RestauranteId) 
        REFERENCES Restaurante(Id) ON DELETE CASCADE
);

-- Tabla: Pedido
-- Nota: IdUsuario se define como INT NOT NULL según el requerimiento.
CREATE TABLE Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    FechaHora DATETIME NOT NULL DEFAULT GETDATE(),
    CostoEnvio DECIMAL(10,2) NOT NULL,
    CONSTRAINT CHK_CostoEnvio CHECK(CostoEnvio >= 0)
);

-- Tabla: DetallePedido
CREATE TABLE DetallePedido (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT NOT NULL,
    IdPlatillo INT NOT NULL,
    Cantidad INT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT CHK_Cantidad CHECK(Cantidad > 0),
    CONSTRAINT FK_DetallePedido_Pedido FOREIGN KEY (IdPedido) 
        REFERENCES Pedido(IdPedido) ON DELETE CASCADE,
    CONSTRAINT FK_DetallePedido_Platillo FOREIGN KEY (IdPlatillo) 
        REFERENCES Platillo(Id) ON DELETE NO ACTION
);
GO

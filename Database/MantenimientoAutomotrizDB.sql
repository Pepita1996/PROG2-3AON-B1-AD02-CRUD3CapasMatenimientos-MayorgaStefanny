CREATE DATABASE MantenimientoAutomotrizDB;
GO
USE MantenimientoAutomotrizDB;
GO

CREATE TABLE Vehiculos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa NVARCHAR(15) NOT NULL UNIQUE,
    Marca NVARCHAR(50) NOT NULL,
    Modelo NVARCHAR(50) NOT NULL,
    Anio INT NOT NULL,
    Kilometraje INT NOT NULL DEFAULT 0
);

CREATE TABLE TiposMantenimiento (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL
);

CREATE TABLE Mantenimientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdVehiculo INT NOT NULL,
    IdTipoMantenimiento INT NOT NULL,
    Fecha DATE NOT NULL,
    Hora TIME NOT NULL,
    Kilometraje INT NOT NULL,
    Estado NVARCHAR(30) NOT NULL DEFAULT 'Pendiente',
    Observaciones NVARCHAR(500) NULL,
    CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo) REFERENCES Vehiculos(Id),
    CONSTRAINT FK_Mantenimientos_TiposMantenimiento FOREIGN KEY (IdTipoMantenimiento) REFERENCES TiposMantenimiento(Id),
    CONSTRAINT CHK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0)
);

INSERT INTO TiposMantenimiento (Nombre, Descripcion) VALUES
(N'Cambio de aceite y filtro', N'Lubricación de motor y reemplazo de filtro'),
(N'Frenos', N'Revisión y cambio de pastillas o discos'),
(N'Alineación y balanceo', N'Ajuste de dirección y balanceo de ruedas'),
(N'Revisión general', N'Inspección preventiva integral');

INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
(N'GYA-1024', N'Chevrolet', N'Sail', 2021, 54200),
(N'PBC-4890', N'Hyundai', N'Accent', 2022, 38900);
GO
USE ProgramacionV;
GO

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Marca NVARCHAR(100) NOT NULL,
        Modelo NVARCHAR(100) NOT NULL,
        Patente NVARCHAR(20) NOT NULL,
        Anio INT NOT NULL,
        Color NVARCHAR(50) NULL,
        Estado NVARCHAR(50) NOT NULL DEFAULT 'Activo',
        Borrado BIT NOT NULL DEFAULT 0
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Patente = 'AB123CD')
BEGIN
    INSERT INTO dbo.Vehiculos (Marca, Modelo, Patente, Anio, Color, Estado, Borrado)
    VALUES
    ('Toyota', 'Corolla', 'AB123CD', 2022, 'Blanco', 'Activo', 0),
    ('Ford', 'Ranger', 'AC456EF', 2021, 'Gris', 'En mantenimiento', 0),
    ('Fiat', 'Cronos', 'AD789GH', 2023, 'Rojo', 'Activo', 0);
END
GO

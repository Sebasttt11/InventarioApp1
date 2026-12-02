IF DB_ID(N'SistemaInventarioEscolarDb') IS NULL
    EXEC(N'CREATE DATABASE SistemaInventarioEscolarDb');
GO

USE SistemaInventarioEscolarDb;
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
        NombreUsuario nvarchar(50) NOT NULL,
        PasswordHash nvarchar(200) NOT NULL,
        Rol nvarchar(20) NOT NULL,
        CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario)
    );
END;
GO

IF OBJECT_ID(N'dbo.TiposEquipo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposEquipo
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TiposEquipo PRIMARY KEY,
        Nombre nvarchar(50) NOT NULL,
        CONSTRAINT UQ_TiposEquipo_Nombre UNIQUE (Nombre)
    );
END;
GO

IF OBJECT_ID(N'dbo.Equipos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipos
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Equipos PRIMARY KEY,
        NumeroInventario nvarchar(50) NOT NULL,
        TipoEquipoId int NOT NULL,
        Marca nvarchar(50) NULL,
        Modelo nvarchar(50) NULL,
        NumeroSerie nvarchar(50) NULL,
        Departamento nvarchar(100) NULL,
        Responsable nvarchar(100) NULL,
        Ubicacion nvarchar(100) NULL,
        Observaciones nvarchar(300) NULL,
        Estado nvarchar(50) NOT NULL CONSTRAINT DF_Equipos_Estado DEFAULT (N'Activo'),
        MotivoBaja nvarchar(300) NULL,
        FechaBaja datetime NULL,
        FechaRegistro datetime NOT NULL CONSTRAINT DF_Equipos_FechaRegistro DEFAULT (GETDATE()),
        RegistradoPorId int NULL,
        CONSTRAINT UQ_Equipos_NumeroInventario UNIQUE (NumeroInventario),
        CONSTRAINT FK_Equipos_TiposEquipo
            FOREIGN KEY (TipoEquipoId) REFERENCES dbo.TiposEquipo(Id),
        CONSTRAINT FK_Equipos_Usuarios
            FOREIGN KEY (RegistradoPorId) REFERENCES dbo.Usuarios(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TiposEquipo)
BEGIN
    INSERT INTO dbo.TiposEquipo (Nombre)
    VALUES (N'Computadora'), (N'Impresora'), (N'Proyector');
END;
GO

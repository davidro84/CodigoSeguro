-- =============================================
-- Script de Base de Datos para CodigoSeguro
-- Sistema de Validación de Entrada y Consultas Parametrizadas
-- =============================================

-- Crear la base de datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CodigoSeguroDB')
BEGIN
    CREATE DATABASE CodigoSeguroDB;
END
GO

USE CodigoSeguroDB;
GO

-- =============================================
-- Tabla: Users
-- Descripción: Almacena información de usuarios con validación
-- =============================================
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
    DROP TABLE dbo.Users;
GO

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    
    -- Constraints para integridad de datos
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CHK_Username_Length CHECK (LEN(Username) >= 3 AND LEN(Username) <= 100),
    CONSTRAINT CHK_Email_Length CHECK (LEN(Email) >= 5 AND LEN(Email) <= 100)
);
GO

-- =============================================
-- Índices para mejorar rendimiento
-- =============================================
CREATE NONCLUSTERED INDEX IX_Users_Email ON Users(Email);
CREATE NONCLUSTERED INDEX IX_Users_Username ON Users(Username);
CREATE NONCLUSTERED INDEX IX_Users_CreatedAt ON Users(CreatedAt DESC);
GO

-- =============================================
-- Stored Procedure: Insertar Usuario (Consulta Parametrizada)
-- =============================================
CREATE OR ALTER PROCEDURE sp_InsertUser
    @Username NVARCHAR(100),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validar que no exista el email
        IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
        BEGIN
            RAISERROR('El email ya está registrado', 16, 1);
            RETURN;
        END
        
        -- Insertar usuario con parámetros (protección contra SQL Injection)
        INSERT INTO Users (Username, Email)
        VALUES (@Username, @Email);
        
        -- Retornar el ID del usuario creado
        SELECT SCOPE_IDENTITY() AS UserID;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Obtener Usuario por Email (Consulta Parametrizada)
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetUserByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Consulta parametrizada para prevenir SQL Injection
    SELECT 
        UserID,
        Username,
        Email,
        CreatedAt,
        UpdatedAt
    FROM Users
    WHERE Email = @Email;
END
GO

-- =============================================
-- Stored Procedure: Obtener Usuario por ID (Consulta Parametrizada)
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetUserById
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserID,
        Username,
        Email,
        CreatedAt,
        UpdatedAt
    FROM Users
    WHERE UserID = @UserID;
END
GO

-- =============================================
-- Stored Procedure: Actualizar Usuario (Consulta Parametrizada)
-- =============================================
CREATE OR ALTER PROCEDURE sp_UpdateUser
    @UserID INT,
    @Username NVARCHAR(100),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Verificar que el usuario existe
        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @UserID)
        BEGIN
            RAISERROR('Usuario no encontrado', 16, 1);
            RETURN;
        END
        
        -- Verificar que el email no esté en uso por otro usuario
        IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email AND UserID != @UserID)
        BEGIN
            RAISERROR('El email ya está en uso por otro usuario', 16, 1);
            RETURN;
        END
        
        -- Actualizar con parámetros
        UPDATE Users
        SET 
            Username = @Username,
            Email = @Email,
            UpdatedAt = GETUTCDATE()
        WHERE UserID = @UserID;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Eliminar Usuario (Consulta Parametrizada)
-- =============================================
CREATE OR ALTER PROCEDURE sp_DeleteUser
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Verificar que el usuario existe
        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @UserID)
        BEGIN
            RAISERROR('Usuario no encontrado', 16, 1);
            RETURN;
        END
        
        -- Eliminar usuario
        DELETE FROM Users WHERE UserID = @UserID;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Listar Usuarios con Paginación
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetUsersWithPagination
    @PageNumber INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Calcular offset
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    -- Obtener usuarios paginados
    SELECT 
        UserID,
        Username,
        Email,
        CreatedAt,
        UpdatedAt
    FROM Users
    ORDER BY UserID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Retornar total de registros
    SELECT COUNT(*) AS TotalRecords FROM Users;
END
GO

-- =============================================
-- Datos de Prueba (Opcional)
-- =============================================
-- Insertar algunos usuarios de ejemplo
-- EXEC sp_InsertUser @Username = 'john_doe', @Email = 'john@example.com';
-- EXEC sp_InsertUser @Username = 'jane_smith', @Email = 'jane@example.com';
-- EXEC sp_InsertUser @Username = 'admin_user', @Email = 'admin@example.com';

-- =============================================
-- Ejemplos de Uso Seguro
-- =============================================

-- CORRECTO: Usando consulta parametrizada
-- EXEC sp_GetUserByEmail @Email = 'john@example.com';

-- INCORRECTO (NO HACER): Concatenación de strings (vulnerable a SQL Injection)
-- DECLARE @sql NVARCHAR(MAX) = 'SELECT * FROM Users WHERE Email = ''' + @Email + '''';
-- EXEC sp_executesql @sql;

-- CORRECTO: Usando sp_executesql con parámetros
-- DECLARE @sql NVARCHAR(MAX) = N'SELECT * FROM Users WHERE Email = @Email';
-- EXEC sp_executesql @sql, N'@Email NVARCHAR(100)', @Email = 'john@example.com';

GO

PRINT 'Base de datos configurada correctamente con consultas parametrizadas.';
GO

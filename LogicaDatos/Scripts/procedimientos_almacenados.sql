use smv;

CREATE PROCEDURE sp_ListarRoles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Nombre,
        Descripcion
    FROM Rol
    ORDER BY Nombre;
END
GO

create procedure sp_RegistrarRol 
@Nombre varchar(50), 
@Descripcion varchar(200)
as
begin
	set nocount on;
	insert into Rol(Nombre,Descripcion)
	values(@Nombre, @Descripcion);
end
go



CREATE PROCEDURE sp_ListarUsuariosClientes
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        uc.Id,
        uc.Cedula,
        uc.Nombre,
        uc.Apellido,
        uc.FechaNacimiento,
        uc.Correo,
        uc.PasswordHash,
        uc.Activo,

        uc.RolId            AS RolId,      
        r.Nombre            AS RolNombre,  

        c.LicenciaId,
        c.FechaInicio,
        c.Frecuente,
        c.Actividad,
        c.Puntos
    FROM Usuario uc
    INNER JOIN Cliente c ON c.Id = uc.Id
    INNER JOIN Rol r ON r.Id = uc.RolId
    ORDER BY uc.Apellido, uc.Nombre;
END
GO


CREATE PROCEDURE sp_ListarUsuariosEmpleados
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ue.Id,
        ue.Cedula,
        ue.Nombre,
        ue.Apellido,
        ue.FechaNacimiento,
        ue.Correo,
        ue.PasswordHash,
        ue.Activo,

        e.FechaIngreso,
        e.Salario,
        e.BonoPorcentaje,
        e.Foto,

        r.Id     AS RolId,
        r.Nombre AS RolNombre,

        c.Id     AS CargoId,
        c.NombreCargo

    FROM Usuario ue
    INNER JOIN Empleado e
        ON e.Id = ue.Id
    INNER JOIN Rol r
        ON ue.RolId = r.Id
    INNER JOIN Cargo c
        ON e.CargoId = c.Id

    ORDER BY
        ue.Apellido,
        ue.Nombre;
END
GO

CREATE PROCEDURE sp_LoginUsuario
    @Correo VARCHAR(100)
AS
BEGIN
    SELECT
        u.Id,
        u.Correo,
        u.PasswordHash,
        u.Activo,
        r.Id AS RolId,
        r.Nombre AS RolNombre
    FROM Usuario u
    INNER JOIN Rol r ON u.RolId = r.Id
    WHERE u.Correo = @Correo;
END

CREATE PROCEDURE sp_ObtenerUsuario
    @Correo VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Id,
        u.Correo,
        u.PasswordHash,
        u.Activo,
        r.Id     AS RolId,
        r.Nombre AS RolNombre
    FROM Usuario u
    INNER JOIN Rol r ON u.RolId = r.Id
    WHERE u.Correo = @Correo;
END
GO

CREATE PROCEDURE sp_RegistrarUsuario
(
    @Cedula VARCHAR(8),
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @Correo VARCHAR(100),
    @PasswordHash VARCHAR(255),
    @RolId INT,
    @Activo BIT,
    @Id INT OUTPUT
)
AS
BEGIN
    INSERT INTO Usuario
    (
        Cedula,
        Nombre,
        Apellido,
        FechaNacimiento,
        Correo,
        PasswordHash,
        RolId,
        Activo
    )
    VALUES
    (
        @Cedula,
        @Nombre,
        @Apellido,
        @FechaNacimiento,
        @Correo,
        @PasswordHash,
        @RolId,
        @Activo
    );

    SET @Id = SCOPE_IDENTITY();
END;

CREATE PROCEDURE sp_RegistrarCliente
(
    @Id INT,
    @LicenciaId VARCHAR(20),
    @FechaInicio DATE,
    @Frecuente BIT,
    @Actividad VARCHAR(50)
)
AS
BEGIN
    INSERT INTO Cliente
    (
        Id,
        LicenciaId,
        FechaInicio,
        Frecuente,
        Actividad,
        Puntos
    )
    VALUES
    (
        @Id,
        @LicenciaId,
        @FechaInicio,
        @Frecuente,
        @Actividad,
        0  -- puntos iniciales
    );
END;

CREATE PROCEDURE sp_ObtenerRolPorNombre
    @Nombre VARCHAR(50)
AS
BEGIN
    SELECT Id, Nombre, Descripcion
    FROM Rol
    WHERE Nombre = @Nombre
END
















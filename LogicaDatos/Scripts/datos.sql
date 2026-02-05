use smv;

INSERT INTO Rol (Nombre, Descripcion)
VALUES
('Administrador', 'Acceso total al sistema, configuración y gestión de usuarios'),
('Empleado', 'Acceso a funcionalidades operativas del sistema'),
('Cliente', 'Acceso limitado a información y servicios propios');


INSERT INTO Usuario
(
    Cedula,
    Nombre,
    Apellido,
    FechaNacimiento,
    Correo,
    Contrasenia,
    Activo
)
VALUES
-- Administrador
('12345678', 'Federico', 'Feltrini', '1990-05-12', 'federico@empresa.com', 'HASH_admin', 1),

-- Empleado
('23456789', 'María', 'Gómez', '1988-08-23', 'maria@empresa.com', 'HASH_empleado', 1),

-- Cliente
('34567890', 'Juan', 'Pérez', '1995-02-10', 'juan@gmail.com', 'HASH_cliente', 1),

-- Cliente inactivo
('45678901', 'Ana', 'Rodríguez', '1985-11-30', 'ana@gmail.com', 'HASH_cliente', 0);

INSERT INTO Usuario
(
    Cedula, Nombre, Apellido, FechaNacimiento,
    Correo, PasswordHash, RolId, Activo
)
VALUES
(
    '00000000',
    'Administrador',
    'Sistema',
    '1990-01-01',
    'admin@smv.com',
    '$2a$11$L9DZf/sybaYDps9aeXefguABZt6GuRIjZx2M9PifPqJo0JEGsk2B.',
    1,
    1
);

select * from Usuario

select * from Cliente

EXEC sp_ListarUsuariosClientes



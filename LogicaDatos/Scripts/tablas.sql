create database smv;

use smv;

create table Rol
(
    Id INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(50) UNIQUE NOT NULL,
    Descripcion VARCHAR(200)
);

CREATE TABLE Usuario
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Cedula VARCHAR(8) NOT NULL UNIQUE,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Correo VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    RolId INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Usuario_Rol FOREIGN KEY (RolId) REFERENCES Rol(Id)
);


create table Cliente
(
	Id int primary key,
	LicenciaId varchar(20),
	FechaInicio date,
	Frecuente bit,
	Actividad varchar(50),
	Puntos int
	constraint FK_Cliente_Usuario foreign key (Id) references Usuario(Id)
);

create table Cargo
(
	Id int identity(1,1) primary key,
	NombreCargo varchar(30) not null unique
);

create table Empleado
(
	Id int primary key,
	CargoId int not null,
	Foto nvarchar(255),
	FechaIngreso date,
	Salario decimal(10,2),
	BonoPorcentaje DECIMAL(5,2) NOT NULL DEFAULT 0,
	constraint FK_Empleado_Usuario foreign key (Id) references Usuario(Id),
	constraint FK_Empleado_Cargo foreign key (CargoId) references Cargo(Id)
);

----- hasta acá tablas creadas

create table Proveedor
(
	Id int identity primary key,
	Nombre varchar(50) not null,
	FechaInicio date not null,
	Nacional bit
);

create table Repuesto
(
	Id int identity primary key,
	Codigo varchar(9) not null,
	Nombre varchar(20) not null,
	Descripcion varchar(50) not null,
	Unidad varchar(20) not null,
	CantidadMinima int not null
);

create table Compra
(
	Id int identity(1,1) primary key,
	Fecha datetime not null,
	ProveedorId int not null,
	ResponsableId int not null,
	Recibida bit not null,
	FechaRecepcion datetime,
	foreign key(ProveedorId) references Proveedor(Id),
	foreign key(ResponsableId) references Empleado(Id)
);

create table CompraRepuesto
(
	Id int identity(1,1) primary key,
	Precio decimal not null,
	Cantidad int not null,
	CompraId int not null,
	RepuestoId int not null,
	foreign key(CompraId) references Compra(Id),
	foreign key(RepuestoId) references Repuesto(Id)
);

create table Mantenimiento
(
	Id int identity(1,1) primary key,
	Tarea varchar(50) not null unique,
	Descripcion varchar(500),
	Duracion time not null,
	Frecuencia int not null
);

create table TipoMantenimiento
(
	Id int identity(1,1) primary key,
	Tipo varchar(50) not null unique
);

create table Etapa
(
	Id int identity(1,1) primary key,
	EtapaNombre varchar(50) not null unique
);

create table TipoVehiculo
(
	Id int identity(1,1) primary key,
	Marca varchar(50) not null unique,
	Modelo varchar(50) not null,
	Motor varchar(20) not null,
	Torque int not null,
	Potencia int not null,
	Neumaticos varchar(50)
);

create table Aseguradora
(
	Id int identity(1,1) primary key,
	Nombre varchar(50) not null,
	Telefono varchar(12) not null
);


create table Vehiculo
(
	Id int identity(1,1) primary key,
	Matricula varchar(7) not null unique,
	IdMotor int not null,
	TipoVehiculoId int not null,
	Anio date not null,
	Color varchar(30),
	Inspeccion varchar(50),
	AseguradoraId int not null,
	Imagen nvarchar(255),
	ClienteId int not null,
	foreign key(TipoVehiculoId) references TipoVehiculo(Id),
	foreign key(AseguradoraId) references Aseguradora(Id),
	foreign key(ClienteId) references Cliente(Id)
);

create table Servicio
(
	Id int identity primary key,
	Fecha date not null,
	Km int not null,
	Siniestro bit not null,
	ProximoServicio date not null,
	VehiculoId int not null,
	foreign key (VehiculoId) references Vehiculo(Id)
);

create table ServicioMantenimiento
(
	Id int identity(1,1) primary key,
	ServicioId int not null,
	MantenimientoId int not null,
	Inicio datetime not null,
	Fin datetime, 
	EtapaId int not null,
	Observaciones varchar(50),
	TipoMantenimientoId int not null,
	foreign key(EtapaId) references Etapa(Id),
	foreign key(TipoMantenimientoId) references TipoMantenimiento(Id),
	foreign key(ServicioId) references Servicio(Id),
	foreign key(MantenimientoId) references Mantenimiento(Id)
);

create table RepuestoLote
(
	Id int identity(1,1) primary key,
	RepuestoId int not null,
	Lote varchar(6) not null,
	FechaVencimiento datetime not null,
	CantidadDisponible int not null,
	foreign key(RepuestoId) references Repuesto(Id),
);

create table RepuestoUtilizado
(
	Id int identity(1,1) primary key,
	ServicioMantenimientoId int not null,
	RepuestoLoteId int not null,
	Fecha datetime not null, 
	Cantidad int not null,
	foreign key(ServicioMantenimientoId) references ServicioMantenimiento(Id),
	foreign key(RepuestoLoteId) references RepuestoLote(Id)
);


create table Posicion
(
	Id int identity(1,1) primary key,
	Numero int not null unique,
	Reservada bit not null, 
	ServicioId int not null, 
	foreign key(ServicioId) references Servicio(Id)
);

create table Factura
(
	Id int identity(1,1) primary key,
	NumeroFactura varchar(12),
	Fecha date not null,
	Direccion varchar(50),
	Telefono varchar(12),
	Total decimal not null
);

create table FacturaServicio
(
	Id int identity(1,1) primary key,
	FacturaId int not null, 
	ServicioId int not null,
	Cantidad int not null,
	Costo decimal not null,
	foreign key(FacturaId) references Factura(Id),
	foreign key(ServicioId) references Servicio(Id)
);











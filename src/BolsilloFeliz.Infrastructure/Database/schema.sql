-- BolsilloFelizDB
-- Ejecutar en una base de datos vacía previamente creada.

/****** Object:  Table [dbo].[AportesAhorros]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AportesAhorros](
	[IdAporteAhorro] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdMetaAhorro] [int] NOT NULL,
	[IdCuenta] [int] NULL,
	[Monto] [money] NOT NULL,
	[Fecha] [date] NOT NULL,
	[Nota] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAporteAhorro] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Categorias]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categorias](
	[IdCategoria] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Tipo] [bit] NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCategoria] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Categoria_IdCategoria_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdCategoria] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Categoria_Nombre_Usuario_Tipo] UNIQUE NONCLUSTERED 
(
	[IdUsuario] ASC,
	[Nombre] ASC,
	[Tipo] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cuentas]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cuentas](
	[IdCuenta] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdMoneda] [int] NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Tipo] [nvarchar](30) NOT NULL,
	[SaldoInicial] [money] NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCuenta] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Cuenta_IdCuenta_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdCuenta] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DetallesDeudas]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallesDeudas](
	[IdDetalleDeuda] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdDeuda] [int] NOT NULL,
	[IdTransaccion] [int] NOT NULL,
	[MontoPagado] [money] NOT NULL,
	[FechaPago] [datetime2](7) NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdDetalleDeuda] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdTransaccion] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DetallesPrestamos]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallesPrestamos](
	[IdDetallePrestamo] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdPrestamo] [int] NOT NULL,
	[IdTransaccion] [int] NOT NULL,
	[MontoPagado] [money] NOT NULL,
	[FechaPago] [datetime2](7) NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdDetallePrestamo] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdTransaccion] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Deudas]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Deudas](
	[IdDeuda] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdEntidad] [int] NOT NULL,
	[IdTransaccionDesembolso] [int] NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[MontoOriginal] [money] NOT NULL,
	[FechaDeuda] [date] NOT NULL,
	[FechaVencimiento] [date] NULL,
	[CuotaMensual] [money] NULL,
	[Estado] [nvarchar](20) NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdDeuda] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Deuda_IdDeuda_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdDeuda] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Entidades]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Entidades](
	[IdEntidad] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[Nombre] [nvarchar](150) NOT NULL,
	[TipoEntidad] [nvarchar](30) NOT NULL,
	[Identificacion] [nvarchar](30) NULL,
	[Telefono] [nvarchar](20) NULL,
	[Email] [nvarchar](150) NULL,
	[Direccion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdEntidad] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Entidad_IdEntidad_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdEntidad] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MetasAhorros]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MetasAhorros](
	[IdMetaAhorro] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdMoneda] [int] NOT NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[MontoObjetivo] [money] NOT NULL,
	[FechaInicio] [date] NOT NULL,
	[FechaObjetivo] [date] NULL,
	[Descripcion] [nvarchar](250) NULL,
	[Estado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdMetaAhorro] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_MetaAhorro_IdMetaAhorro_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdMetaAhorro] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Monedas]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Monedas](
	[IdMoneda] [int] IDENTITY(1,1) NOT NULL,
	[Codigo] [char](3) NOT NULL,
	[Nombre] [nvarchar](50) NOT NULL,
	[Simbolo] [nvarchar](5) NOT NULL,
	[Activa] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdMoneda] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Codigo] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Notificaciones]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Notificaciones](
	[IdNotificacion] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[Titulo] [nvarchar](120) NOT NULL,
	[Mensaje] [nvarchar](500) NOT NULL,
	[Tipo] [nvarchar](30) NOT NULL,
	[Fecha] [datetime2](7) NOT NULL,
	[Leida] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdNotificacion] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Prestamos]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Prestamos](
	[IdPrestamo] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdEntidad] [int] NOT NULL,
	[IdTransaccionDesembolso] [int] NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[MontoOriginal] [money] NOT NULL,
	[FechaPrestamo] [date] NOT NULL,
	[FechaVencimiento] [date] NULL,
	[CuotaMensual] [money] NULL,
	[Estado] [nvarchar](20) NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPrestamo] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Prestamo_IdPrestamo_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdPrestamo] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Presupuestos]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Presupuestos](
	[IdPresupuesto] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCategoria] [int] NOT NULL,
	[IdCuenta] [int] NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[Monto] [money] NOT NULL,
	[FechaInicio] [date] NOT NULL,
	[FechaFin] [date] NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
	[Estado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPresupuesto] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Roles]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[IdRol] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED 
(
	[IdRol] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Roles_Nombre] UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Transacciones]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Transacciones](
	[IdTransaccion] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCuenta] [int] NULL,
	[IdCategoria] [int] NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[Monto] [money] NOT NULL,
	[Tipo] [nvarchar](30) NOT NULL,
	[Fecha] [datetime2](7) NOT NULL,
	[Descripcion] [nvarchar](250) NULL,
	[Estado] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdTransaccion] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Transaccion_IdTransaccion_IdUsuario] UNIQUE NONCLUSTERED 
(
	[IdTransaccion] ASC,
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Transferencias]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Transferencias](
	[IdTransferencia] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdTransaccion] [int] NOT NULL,
	[IdCuentaOrigen] [int] NOT NULL,
	[IdCuentaDestino] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdTransferencia] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdTransaccion] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Usuarios]    Script Date: 12/7/2026 8:00:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[IdRol] [int] NOT NULL,
	[Nombres] [nvarchar](100) NOT NULL,
	[Apellidos] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](254) NOT NULL,
	[PasswordHash] [varchar](255) NOT NULL,
	[FechaRegistro] [datetime2](0) NOT NULL,
	[Estado] [bit] NOT NULL,
 CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Usuario_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Cuentas] ADD  DEFAULT ((0)) FOR [SaldoInicial]
GO
ALTER TABLE [dbo].[DetallesDeudas] ADD  DEFAULT (sysdatetime()) FOR [FechaPago]
GO
ALTER TABLE [dbo].[DetallesPrestamos] ADD  DEFAULT (sysdatetime()) FOR [FechaPago]
GO
ALTER TABLE [dbo].[Deudas] ADD  DEFAULT ('Activa') FOR [Estado]
GO
ALTER TABLE [dbo].[MetasAhorros] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Monedas] ADD  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[Notificaciones] ADD  DEFAULT (sysdatetime()) FOR [Fecha]
GO
ALTER TABLE [dbo].[Notificaciones] ADD  DEFAULT ((0)) FOR [Leida]
GO
ALTER TABLE [dbo].[Prestamos] ADD  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Presupuestos] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Transacciones] ADD  DEFAULT (sysdatetime()) FOR [Fecha]
GO
ALTER TABLE [dbo].[Transacciones] ADD  DEFAULT ('Completada') FOR [Estado]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuario_IdRol]  DEFAULT ((2)) FOR [IdRol]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuario_FechaRegistro]  DEFAULT (sysdatetime()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuario_Estado]  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[AportesAhorros]  WITH CHECK ADD  CONSTRAINT [FK_AporteAhorro_Cuenta] FOREIGN KEY([IdCuenta], [IdUsuario])
REFERENCES [dbo].[Cuentas] ([IdCuenta], [IdUsuario])
GO
ALTER TABLE [dbo].[AportesAhorros] CHECK CONSTRAINT [FK_AporteAhorro_Cuenta]
GO
ALTER TABLE [dbo].[AportesAhorros]  WITH CHECK ADD  CONSTRAINT [FK_AporteAhorro_Meta] FOREIGN KEY([IdMetaAhorro], [IdUsuario])
REFERENCES [dbo].[MetasAhorros] ([IdMetaAhorro], [IdUsuario])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AportesAhorros] CHECK CONSTRAINT [FK_AporteAhorro_Meta]
GO
ALTER TABLE [dbo].[AportesAhorros]  WITH CHECK ADD  CONSTRAINT [FK_AporteAhorro_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[AportesAhorros] CHECK CONSTRAINT [FK_AporteAhorro_Usuario]
GO
ALTER TABLE [dbo].[Categorias]  WITH CHECK ADD  CONSTRAINT [FK_Categoria_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Categorias] CHECK CONSTRAINT [FK_Categoria_Usuario]
GO
ALTER TABLE [dbo].[Cuentas]  WITH CHECK ADD  CONSTRAINT [FK_Cuenta_Moneda] FOREIGN KEY([IdMoneda])
REFERENCES [dbo].[Monedas] ([IdMoneda])
GO
ALTER TABLE [dbo].[Cuentas] CHECK CONSTRAINT [FK_Cuenta_Moneda]
GO
ALTER TABLE [dbo].[Cuentas]  WITH CHECK ADD  CONSTRAINT [FK_Cuenta_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Cuentas] CHECK CONSTRAINT [FK_Cuenta_Usuario]
GO
ALTER TABLE [dbo].[DetallesDeudas]  WITH CHECK ADD  CONSTRAINT [FK_DetalleDeuda_Deuda] FOREIGN KEY([IdDeuda], [IdUsuario])
REFERENCES [dbo].[Deudas] ([IdDeuda], [IdUsuario])
GO
ALTER TABLE [dbo].[DetallesDeudas] CHECK CONSTRAINT [FK_DetalleDeuda_Deuda]
GO
ALTER TABLE [dbo].[DetallesDeudas]  WITH CHECK ADD  CONSTRAINT [FK_DetalleDeuda_Transaccion] FOREIGN KEY([IdTransaccion], [IdUsuario])
REFERENCES [dbo].[Transacciones] ([IdTransaccion], [IdUsuario])
GO
ALTER TABLE [dbo].[DetallesDeudas] CHECK CONSTRAINT [FK_DetalleDeuda_Transaccion]
GO
ALTER TABLE [dbo].[DetallesPrestamos]  WITH CHECK ADD  CONSTRAINT [FK_DetallePrestamo_Prestamo] FOREIGN KEY([IdPrestamo], [IdUsuario])
REFERENCES [dbo].[Prestamos] ([IdPrestamo], [IdUsuario])
GO
ALTER TABLE [dbo].[DetallesPrestamos] CHECK CONSTRAINT [FK_DetallePrestamo_Prestamo]
GO
ALTER TABLE [dbo].[DetallesPrestamos]  WITH CHECK ADD  CONSTRAINT [FK_DetallePrestamo_Transaccion] FOREIGN KEY([IdTransaccion], [IdUsuario])
REFERENCES [dbo].[Transacciones] ([IdTransaccion], [IdUsuario])
GO
ALTER TABLE [dbo].[DetallesPrestamos] CHECK CONSTRAINT [FK_DetallePrestamo_Transaccion]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [FK_Deuda_Entidad] FOREIGN KEY([IdEntidad], [IdUsuario])
REFERENCES [dbo].[Entidades] ([IdEntidad], [IdUsuario])
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [FK_Deuda_Entidad]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [FK_Deuda_Transaccion] FOREIGN KEY([IdTransaccionDesembolso], [IdUsuario])
REFERENCES [dbo].[Transacciones] ([IdTransaccion], [IdUsuario])
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [FK_Deuda_Transaccion]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [FK_Deuda_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [FK_Deuda_Usuario]
GO
ALTER TABLE [dbo].[Entidades]  WITH CHECK ADD  CONSTRAINT [FK_Entidad_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Entidades] CHECK CONSTRAINT [FK_Entidad_Usuario]
GO
ALTER TABLE [dbo].[MetasAhorros]  WITH CHECK ADD  CONSTRAINT [FK_MetaAhorro_Moneda] FOREIGN KEY([IdMoneda])
REFERENCES [dbo].[Monedas] ([IdMoneda])
GO
ALTER TABLE [dbo].[MetasAhorros] CHECK CONSTRAINT [FK_MetaAhorro_Moneda]
GO
ALTER TABLE [dbo].[MetasAhorros]  WITH CHECK ADD  CONSTRAINT [FK_MetaAhorro_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[MetasAhorros] CHECK CONSTRAINT [FK_MetaAhorro_Usuario]
GO
ALTER TABLE [dbo].[Notificaciones]  WITH CHECK ADD  CONSTRAINT [FK_Notificacion_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Notificaciones] CHECK CONSTRAINT [FK_Notificacion_Usuario]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [FK_Prestamo_Entidad] FOREIGN KEY([IdEntidad], [IdUsuario])
REFERENCES [dbo].[Entidades] ([IdEntidad], [IdUsuario])
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [FK_Prestamo_Entidad]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [FK_Prestamo_Transaccion] FOREIGN KEY([IdTransaccionDesembolso], [IdUsuario])
REFERENCES [dbo].[Transacciones] ([IdTransaccion], [IdUsuario])
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [FK_Prestamo_Transaccion]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [FK_Prestamo_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [FK_Prestamo_Usuario]
GO
ALTER TABLE [dbo].[Presupuestos]  WITH CHECK ADD  CONSTRAINT [FK_Presupuesto_Categoria] FOREIGN KEY([IdCategoria], [IdUsuario])
REFERENCES [dbo].[Categorias] ([IdCategoria], [IdUsuario])
GO
ALTER TABLE [dbo].[Presupuestos] CHECK CONSTRAINT [FK_Presupuesto_Categoria]
GO
ALTER TABLE [dbo].[Presupuestos]  WITH CHECK ADD  CONSTRAINT [FK_Presupuesto_Cuenta] FOREIGN KEY([IdCuenta], [IdUsuario])
REFERENCES [dbo].[Cuentas] ([IdCuenta], [IdUsuario])
GO
ALTER TABLE [dbo].[Presupuestos] CHECK CONSTRAINT [FK_Presupuesto_Cuenta]
GO
ALTER TABLE [dbo].[Presupuestos]  WITH CHECK ADD  CONSTRAINT [FK_Presupuesto_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Presupuestos] CHECK CONSTRAINT [FK_Presupuesto_Usuario]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [FK_Transaccion_Categoria] FOREIGN KEY([IdCategoria], [IdUsuario])
REFERENCES [dbo].[Categorias] ([IdCategoria], [IdUsuario])
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [FK_Transaccion_Categoria]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [FK_Transaccion_Cuenta] FOREIGN KEY([IdCuenta], [IdUsuario])
REFERENCES [dbo].[Cuentas] ([IdCuenta], [IdUsuario])
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [FK_Transaccion_Cuenta]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [FK_Transaccion_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [FK_Transaccion_Usuario]
GO
ALTER TABLE [dbo].[Transferencias]  WITH CHECK ADD  CONSTRAINT [FK_Transferencia_CuentaDestino] FOREIGN KEY([IdCuentaDestino], [IdUsuario])
REFERENCES [dbo].[Cuentas] ([IdCuenta], [IdUsuario])
GO
ALTER TABLE [dbo].[Transferencias] CHECK CONSTRAINT [FK_Transferencia_CuentaDestino]
GO
ALTER TABLE [dbo].[Transferencias]  WITH CHECK ADD  CONSTRAINT [FK_Transferencia_CuentaOrigen] FOREIGN KEY([IdCuentaOrigen], [IdUsuario])
REFERENCES [dbo].[Cuentas] ([IdCuenta], [IdUsuario])
GO
ALTER TABLE [dbo].[Transferencias] CHECK CONSTRAINT [FK_Transferencia_CuentaOrigen]
GO
ALTER TABLE [dbo].[Transferencias]  WITH CHECK ADD  CONSTRAINT [FK_Transferencia_Transaccion] FOREIGN KEY([IdTransaccion], [IdUsuario])
REFERENCES [dbo].[Transacciones] ([IdTransaccion], [IdUsuario])
GO
ALTER TABLE [dbo].[Transferencias] CHECK CONSTRAINT [FK_Transferencia_Transaccion]
GO
ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD  CONSTRAINT [FK_Usuario_Rol] FOREIGN KEY([IdRol])
REFERENCES [dbo].[Roles] ([IdRol])
GO
ALTER TABLE [dbo].[Usuarios] CHECK CONSTRAINT [FK_Usuario_Rol]
GO
ALTER TABLE [dbo].[AportesAhorros]  WITH CHECK ADD CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[Cuentas]  WITH CHECK ADD  CONSTRAINT [CK_Cuenta_Tipo] CHECK  (([Tipo]='Efectivo' OR [Tipo]='Banco' OR [Tipo]='Ahorro' OR [Tipo]='Tarjeta de credito' OR [Tipo]='Inversion' OR [Tipo]='Otro'))
GO
ALTER TABLE [dbo].[Cuentas] CHECK CONSTRAINT [CK_Cuenta_Tipo]
GO
ALTER TABLE [dbo].[DetallesDeudas]  WITH CHECK ADD  CONSTRAINT [CK_DetalleDeuda_Monto] CHECK  (([MontoPagado]>(0)))
GO
ALTER TABLE [dbo].[DetallesDeudas] CHECK CONSTRAINT [CK_DetalleDeuda_Monto]
GO
ALTER TABLE [dbo].[DetallesPrestamos]  WITH CHECK ADD  CONSTRAINT [CK_DetallePrestamo_Monto] CHECK  (([MontoPagado]>(0)))
GO
ALTER TABLE [dbo].[DetallesPrestamos] CHECK CONSTRAINT [CK_DetallePrestamo_Monto]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [CK_Deuda_Cuota] CHECK  (([CuotaMensual] IS NULL OR [CuotaMensual]>(0)))
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [CK_Deuda_Cuota]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [CK_Deuda_Estado] CHECK  (([Estado]='Cancelada' OR [Estado]='Vencida' OR [Estado]='Pagada' OR [Estado]='Activa'))
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [CK_Deuda_Estado]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [CK_Deuda_Fechas] CHECK  (([FechaVencimiento] IS NULL OR [FechaVencimiento]>=[FechaDeuda]))
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [CK_Deuda_Fechas]
GO
ALTER TABLE [dbo].[Deudas]  WITH CHECK ADD  CONSTRAINT [CK_Deuda_Monto] CHECK  (([MontoOriginal]>(0)))
GO
ALTER TABLE [dbo].[Deudas] CHECK CONSTRAINT [CK_Deuda_Monto]
GO
ALTER TABLE [dbo].[Entidades]  WITH CHECK ADD  CONSTRAINT [CK_Entidad_Tipo] CHECK  (([TipoEntidad]='Persona' OR [TipoEntidad]='Banco' OR [TipoEntidad]='Empresa' OR [TipoEntidad]='Cooperativa' OR [TipoEntidad]='Otro'))
GO
ALTER TABLE [dbo].[Entidades] CHECK CONSTRAINT [CK_Entidad_Tipo]
GO
ALTER TABLE [dbo].[MetasAhorros]  WITH CHECK ADD CHECK  (([MontoObjetivo]>(0)))
GO
ALTER TABLE [dbo].[Notificaciones]  WITH CHECK ADD  CONSTRAINT [CK_Notificacion_Tipo] CHECK  (([Tipo]='Sistema' OR [Tipo]='Prestamo' OR [Tipo]='Deuda' OR [Tipo]='Presupuesto'))
GO
ALTER TABLE [dbo].[Notificaciones] CHECK CONSTRAINT [CK_Notificacion_Tipo]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [CK_Prestamo_Cuota] CHECK  (([CuotaMensual] IS NULL OR [CuotaMensual]>(0)))
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [CK_Prestamo_Cuota]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [CK_Prestamo_Estado] CHECK  (([Estado]='Cancelado' OR [Estado]='Vencido' OR [Estado]='Pagado' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [CK_Prestamo_Estado]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [CK_Prestamo_Fechas] CHECK  (([FechaVencimiento] IS NULL OR [FechaVencimiento]>=[FechaPrestamo]))
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [CK_Prestamo_Fechas]
GO
ALTER TABLE [dbo].[Prestamos]  WITH CHECK ADD  CONSTRAINT [CK_Prestamo_Monto] CHECK  (([MontoOriginal]>(0)))
GO
ALTER TABLE [dbo].[Prestamos] CHECK CONSTRAINT [CK_Prestamo_Monto]
GO
ALTER TABLE [dbo].[Presupuestos]  WITH CHECK ADD  CONSTRAINT [CK_Presupuesto_Fechas] CHECK  (([FechaFin]>=[FechaInicio]))
GO
ALTER TABLE [dbo].[Presupuestos] CHECK CONSTRAINT [CK_Presupuesto_Fechas]
GO
ALTER TABLE [dbo].[Presupuestos]  WITH CHECK ADD  CONSTRAINT [CK_Presupuesto_Monto] CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[Presupuestos] CHECK CONSTRAINT [CK_Presupuesto_Monto]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [CK_Transaccion_Estado] CHECK  (([Estado]='Anulada' OR [Estado]='Pendiente' OR [Estado]='Completada'))
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [CK_Transaccion_Estado]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [CK_Transaccion_Monto] CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [CK_Transaccion_Monto]
GO
ALTER TABLE [dbo].[Transacciones]  WITH CHECK ADD  CONSTRAINT [CK_Transaccion_Tipo] CHECK  (([Tipo]='Pago de deuda' OR [Tipo]='Abono de prestamo' OR [Tipo]='Deuda recibida' OR [Tipo]='Prestamo otorgado' OR [Tipo]='Transferencia' OR [Tipo]='Gasto' OR [Tipo]='Ingreso'))
GO
ALTER TABLE [dbo].[Transacciones] CHECK CONSTRAINT [CK_Transaccion_Tipo]
GO
ALTER TABLE [dbo].[Transferencias]  WITH CHECK ADD  CONSTRAINT [CK_Transferencia_Cuentas] CHECK  (([IdCuentaOrigen]<>[IdCuentaDestino]))
GO
ALTER TABLE [dbo].[Transferencias] CHECK CONSTRAINT [CK_Transferencia_Cuentas]
GO

-- Datos iniciales de monedas y roles.
SET IDENTITY_INSERT [dbo].[Monedas] ON
INSERT [dbo].[Monedas] ([IdMoneda], [Codigo], [Nombre], [Simbolo], [Activa]) VALUES (1, N'DOP', N'Peso dominicano', N'RD$', 1)
INSERT [dbo].[Monedas] ([IdMoneda], [Codigo], [Nombre], [Simbolo], [Activa]) VALUES (2, N'USD', N'Dólar estadounidense', N'$', 1)
INSERT [dbo].[Monedas] ([IdMoneda], [Codigo], [Nombre], [Simbolo], [Activa]) VALUES (3, N'EUR', N'Euro', N'€', 1)
SET IDENTITY_INSERT [dbo].[Monedas] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON
INSERT [dbo].[Roles] ([IdRol], [Nombre]) VALUES (1, N'Administrador')
INSERT [dbo].[Roles] ([IdRol], [Nombre]) VALUES (2, N'Usuario')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO

# BolsilloFeliz

Proyecto Final de Programación IV.

BolsilloFeliz es un sistema multiplataforma de gestión de finanzas personales que permite administrar cuentas, ingresos, gastos, transferencias, presupuestos, metas de ahorro, deudas y préstamos desde diferentes dispositivos.

## Colaboradores

- Winiffer Angelica Hernandez Garcia
- Jason Daniel Disla Tejana

## Calidad de Código y CI/CD

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BolsilloFeliz_2026_03&metric=alert_status)](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)

[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BolsilloFeliz_2026_03&metric=reliability_rating)](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)

[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BolsilloFeliz_2026_03&metric=security_rating)](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)

[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BolsilloFeliz_2026_03&metric=sqale_rating)](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)

[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BolsilloFeliz_2026_03&metric=duplicated_lines_density)](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)

[![CI/CD](https://github.com/WinifferAngelica/BolsilloFeliz/actions/workflows/dotnet.yml/badge.svg)](https://github.com/WinifferAngelica/BolsilloFeliz/actions/workflows/dotnet.yml)

- [Panel de SonarCloud](https://sonarcloud.io/dashboard?id=TesisEnel_UASD_BolsilloFeliz_2026_03)
- [GitHub Actions](https://github.com/WinifferAngelica/BolsilloFeliz/actions)

El proyecto cuenta con un pipeline de CI/CD mediante GitHub Actions, configurado para realizar la compilación de la solución .NET, ejecutar las pruebas automatizadas y realizar el análisis de calidad del código con SonarCloud en los push a main y pull requests dirigidos a main.

El archivo de configuración se encuentra en `.github/workflows/dotnet.yml`.

## Funcionalidades del Sistema

- Registro e inicio de sesión de usuarios.
- Administración de cuentas.
- Gestión de categorías.
- Registro de ingresos y gastos.
- Transferencias entre cuentas.
- Administración de presupuestos.
- Metas de ahorro y aportes.
- Gestión de deudas y préstamos.
- Administración de entidades.
- Manejo de diferentes monedas.
- Notificaciones.
- Consulta del resumen financiero mediante un dashboard.

## Arquitectura de la Solución

La solución BolsilloFeliz.slnx está organizada siguiendo los principios de Clean Architecture, separando las entidades del dominio, la lógica de negocio, el acceso a datos y las interfaces de usuario.

### BolsilloFeliz.Domain

Contiene las entidades del dominio:

Usuario, Rol, Cuenta, Moneda, Categoria, Transaccion, Transferencia, Presupuesto, MetaAhorro, AporteAhorro, Entidad, Deuda, DetalleDeuda, Prestamo, DetallePrestamo y Notificacion.

Ruta: `src/BolsilloFeliz.Domain`

### BolsilloFeliz.Application

Contiene los DTOs, las validaciones y los servicios encargados de la lógica de negocio del sistema.

Los servicios utilizan el contrato IServiceResult del paquete Aplicada1.Core para estandarizar las respuestas de las operaciones.

Ruta: `src/BolsilloFeliz.Application`

### BolsilloFeliz.Infrastructure

Contiene la configuración de Entity Framework Core, el contexto BolsilloFelizDbContext y los componentes necesarios para el acceso a la base de datos SQL Server.

Ruta: `src/BolsilloFeliz.Infrastructure`

### BolsilloFeliz.Api

API REST encargada de proporcionar los servicios utilizados por los diferentes clientes del sistema.

Utiliza autenticación mediante JWT y documentación de los endpoints mediante OpenAPI y Scalar.

Ruta: `src/BolsilloFeliz.Api`

### BlazorClient

Cliente web desarrollado con Blazor que consume los servicios proporcionados por la API REST.

Ruta: `src/BlazorClient`

### WinFormsClient

Cliente de escritorio desarrollado con Windows Forms para el sistema operativo Windows.

La interfaz utiliza los formularios y controles del diseñador visual de Visual Studio.

Ruta: `src/WinFormsClient`

### AndroidClient

Cliente móvil desarrollado en Kotlin mediante Android Studio.

Utiliza Retrofit y OkHttp para consumir la API REST, View Binding para acceder a los componentes de la interfaz y un sistema de manejo de sesiones para la autenticación de los usuarios.

Ruta: `src/AndroidClient`

### BolsilloFeliz.Tests

Proyecto de pruebas automatizadas desarrollado con xUnit y SQLite en memoria para verificar el funcionamiento de los servicios y las reglas de negocio.

## Tecnologías Utilizadas

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Azure SQL Database
- Blazor
- Windows Forms
- Kotlin
- Android Studio
- Retrofit
- OkHttp
- JWT
- OpenAPI y Scalar
- xUnit
- SQLite
- Git y GitHub
- GitHub Actions
- SonarCloud

## Base de Datos

El sistema utiliza SQL Server como motor de base de datos y Entity Framework Core para el acceso a los datos.

La base de datos utilizada en producción se encuentra alojada en Azure SQL Database.

El script SQL contiene la creación de las tablas, claves primarias, claves foráneas, restricciones, valores predeterminados y los datos iniciales correspondientes a las tablas Roles y Monedas.

El archivo se encuentra disponible en:

[Descargar script SQL](src/BolsilloFeliz.Infrastructure/Database/schema.sql)

### Configuración de la Base de Datos

1. Abrir SQL Server Management Studio.
2. Conectarse a una instancia de SQL Server o Azure SQL Database.
3. Crear una base de datos vacía llamada BolsilloFelizDB.
4. Conectarse a la base de datos creada.
5. Abrir y ejecutar el archivo `src/BolsilloFeliz.Infrastructure/Database/schema.sql`.
6. Configurar la cadena de conexión en la API.

## Requisitos Previos

Para ejecutar el proyecto se necesita:

- .NET 10 SDK.
- Visual Studio con las herramientas de desarrollo de ASP.NET y Windows Forms.
- SQL Server o acceso a Azure SQL Database.
- SQL Server Management Studio.
- Android Studio.
- Android SDK correspondiente a la configuración del proyecto.
- JDK compatible con Gradle.
- Git.
- Un dispositivo Android o emulador para ejecutar el cliente móvil.

## Configuración y Pasos de Ejecución

### 1. Clonar el Repositorio

```bash
git clone https://github.com/WinifferAngelica/BolsilloFeliz.git
cd BolsilloFeliz
```

### 2. Configurar la Cadena de Conexión

La cadena de conexión se configura en el proyecto BolsilloFeliz.Api.

Para evitar almacenar credenciales directamente en el repositorio, se recomienda utilizar User Secrets durante el desarrollo.

```bash
dotnet user-secrets --project src/BolsilloFeliz.Api set "ConnectionStrings:BolsilloFelizDB" "Server=localhost;Database=BolsilloFelizDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

La cadena de conexión debe modificarse según la instancia de SQL Server utilizada.

Para utilizar Azure SQL Database, se debe configurar la cadena de conexión correspondiente al servidor de Azure.

### 3. Configurar JWT

Configurar una clave secreta segura para la generación y validación de los tokens JWT.

```bash
dotnet user-secrets --project src/BolsilloFeliz.Api set "Jwt:Key" "REEMPLAZAR_POR_UNA_CLAVE_SECRETA_SEGURA"
```

La clave debe ser aleatoria, tener suficiente longitud para el algoritmo de firma utilizado y mantenerse fuera del repositorio.

En producción se pueden utilizar variables de entorno:

- ConnectionStrings__BolsilloFelizDB
- Jwt__Key

### 4. Restaurar Dependencias

```bash
dotnet restore BolsilloFeliz.slnx
```

### 5. Compilar la Solución

```bash
dotnet build BolsilloFeliz.slnx --configuration Release --no-restore
```

La compilación de Windows Forms debe realizarse en un entorno compatible con Windows.

El cliente Android se compila de manera independiente mediante Gradle.

### 6. Ejecutar las Pruebas Automatizadas

```bash
dotnet test BolsilloFeliz.slnx --configuration Release --no-build
```

Las pruebas permiten verificar el comportamiento de los servicios, las validaciones y las reglas de negocio del sistema.

### 7. Ejecutar la API REST

```bash
dotnet run --project src/BolsilloFeliz.Api
```

Direcciones locales configuradas:

- HTTPS: https://localhost:7198
- HTTP: http://localhost:5286

Los puertos pueden variar según la configuración del entorno.

La documentación de los endpoints se encuentra disponible mediante Scalar cuando está habilitado.

### 8. Ejecutar el Cliente Blazor

Con la API en ejecución, abrir otra terminal y ejecutar:

```bash
dotnet run --project src/BlazorClient/BlazorClient
```

Abrir en el navegador la dirección indicada en la terminal.

Verificar que la dirección de la API configurada en el cliente corresponda a la API que se está utilizando.

### 9. Ejecutar el Cliente Windows Forms

Con la API en ejecución, abrir otra terminal y ejecutar:

```bash
dotnet run --project src/WinFormsClient
```

También se puede ejecutar desde Visual Studio seleccionando WinFormsClient como proyecto de inicio.

Verificar que la dirección de la API configurada en el cliente sea correcta.

### 10. Ejecutar el Cliente Android

1. Abrir Android Studio.
2. Seleccionar la opción Open.
3. Abrir la carpeta src/AndroidClient.
4. Esperar que Gradle sincronice las dependencias.
5. Verificar la configuración de la dirección de la API.
6. Conectar un dispositivo Android o iniciar un emulador.
7. Presionar Run para instalar y ejecutar la aplicación.

También se puede compilar desde PowerShell:

```powershell
cd src/AndroidClient
.\gradlew.bat assembleDebug
```

El archivo APK generado se encuentra en:

`app/build/outputs/apk/debug/app-debug.apk`

Si se utiliza la API publicada en Azure, se debe configurar su dirección HTTPS en el cliente Android.

Si se utiliza una API local desde el emulador de Android Studio, se puede utilizar la dirección 10.0.2.2 en lugar de localhost, siempre que la API y la configuración de red permitan la conexión.

## Seguridad

El sistema utiliza autenticación mediante JWT para proteger los endpoints de la API.

Los usuarios deben iniciar sesión para acceder a las funcionalidades protegidas del sistema.

La información financiera se administra tomando en cuenta el identificador del usuario autenticado.

Las contraseñas se almacenan mediante hashes y las credenciales de conexión y claves JWT deben mantenerse fuera del repositorio.

## Pruebas Automatizadas

El proyecto cuenta con pruebas automatizadas mediante xUnit para verificar los servicios de negocio.

Se utiliza SQLite en memoria para realizar las pruebas sin necesidad de modificar la base de datos de producción.

Las pruebas se pueden ejecutar desde Visual Studio o mediante el comando dotnet test.

## Integración Continua

GitHub Actions permite automatizar los siguientes procesos:

- Restauración de dependencias.
- Compilación de la solución .NET.
- Ejecución de pruebas automatizadas.
- Análisis de calidad del código mediante SonarCloud, cuando las credenciales están configuradas.
- Publicación de los resultados de las pruebas.

## Información Académica

Universidad Autónoma de Santo Domingo (UASD).

Asignatura: Programación IV.

Proyecto Final: BolsilloFeliz.

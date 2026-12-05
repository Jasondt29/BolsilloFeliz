Colaboradores:
Winiffer Angelica Hernandez Garcia
Jason Daniel Disla Tejana


Proyeto final de programacion IV Bolsillo Feliz

BolsilloFeliz

Proyecto Final de Programación IV — Sistema multiplataforma de gestión de finanzas personales (cuentas, transacciones, transferencias, presupuestos, metas de ahorro, deudas y préstamos).

Colaboradores

Winiffer Angelica Hernandez Garcia

Jason Daniel Disla Tejana

Calidad de Código y CI/CD

Quality Gate Status
Reliability Rating
Security Rating
Maintainability Rating
Duplicated Lines (%)

Panel público en SonarCloud: TesisEnel_UASD_BolsilloFeliz_2026_03

Pipeline de CI/CD: GitHub Actions (.github/workflows/dotnet.yml) ejecuta compilación, pruebas automatizadas y análisis de SonarCloud en cada push y pull_request hacia main.

Arquitectura de la Solución

La solución (BolsilloFeliz.slnx) sigue Clean Architecture y está dividida en los siguientes proyectos:

src/BolsilloFeliz.Domain: Entidades del dominio (Usuario, Cuenta, Transaccion, Transferencia, Presupuesto, MetaAhorro, AporteAhorro, Deuda, DetalleDeuda, Prestamo, DetallePrestamo, Categoria, Entidad, Moneda, Notificacion, Rol).

src/BolsilloFeliz.Application: DTOs y servicios de negocio implementando el contrato uniforme Aplicada1.Core.IServiceResult.

src/BolsilloFeliz.Infrastructure: Contexto de Entity Framework Core (BolsilloFelizDbContext) configurado para SQL Server y registro de dependencias.

src/BolsilloFeliz.Api: API REST con autenticación JWT y documentación OpenAPI/Scalar.

src/BlazorClient y src/BlazorClient.Client: Cliente web Blazor conectado a la API REST.

src/WinFormsClient: Cliente de escritorio para Windows (interfaz diseñada manualmente en el diseñador visual).

BolsilloFeliz.Tests: Suite de pruebas automatizadas de servicios y reglas de negocio usando SQLite en memoria.

Requisitos Previos

.NET 10 SDK

SQL Server (LocalDB, Express o instancia completa)

Configuración y Pasos de Ejecución

Clonar el repositorio:

git clone https://github.com/WinifferAngelica/BolsilloFeliz.git
cd BolsilloFeliz


Configurar la base de datos y JWT en src/BolsilloFeliz.Api:
Configura la cadena de conexión BolsilloFelizDB y la clave Jwt:Key usando appsettings.Development.json o dotnet user-secrets:

dotnet user-secrets --project src/BolsilloFeliz.Api set "ConnectionStrings:BolsilloFelizDB" "Server=localhost;Database=BolsilloFelizDB;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets --project src/BolsilloFeliz.Api set "Jwt:Key" "TU_CLAVE_SECRETA_DE_AL_MENOS_32_CARACTERES"


Restaurar dependencias y compilar la solución:

dotnet restore BolsilloFeliz.slnx
dotnet build BolsilloFeliz.slnx --configuration Release --no-restore


Ejecutar las pruebas automatizadas:

dotnet test BolsilloFeliz.slnx --configuration Release --no-build


Ejecutar la API REST:

dotnet run --project src/BolsilloFeliz.Api


Por defecto escucha en https://localhost:7198 y http://localhost:5286.

Ejecutar los clientes:

Blazor:

dotnet run --project src/BlazorClient/BlazorClient


Windows (WinForms):

dotnet run --project src/WinFormsClient

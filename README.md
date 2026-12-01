# CompuAccesorios

Sistema web desarrollado en **ASP.NET Core MVC**

## Requisitos Previos
* [.NET SDK 10.0](https://microsoft.com) 
* **SQL Server**

## Instalación y Configuración

### 1. Clonar el repositorio
```bash
git clone https://github.com/JhosepCampos/CompuAccesorios.git
cd CompuAccesorios
```

### 2. Crear la Base de Datos
1. Abre **SQL Server Management Studio (SSMS)** o Azure Data Studio.
2. Ejecuta en orden los scripts ubicados en la carpeta `/Database`:
   * Primero `01_CrearTablas.sql` (crea la base de datos , las tablas y los datos iniciales).
   * Luego `02_ProcedimientosAlmacenados.sql`.
   
### 3. Configurar la Cadena de Conexión (User Secrets)
Por seguridad, las credenciales no están incluidas en `appsettings.json`. Configura tu conexión local ejecutando en la carpeta del proyecto:

```bash
dotnet user-secrets set "ConnectionStrings:CompuAccesoriosBD" "Server=TU_SERVIDOR;Database=TU_BASE_DE_DATOS;User ID=TU_USUARIO;Password=TU_CONTRASEÑA;TrustServerCertificate=True;Connect Timeout=15;"
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```
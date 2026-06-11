# ProgramacionV - ABM de Vehículos

Proyecto ASP.NET Core MVC desarrollado para la materia Programación V.

La actividad solicitaba agregar nuevas funcionalidades a un proyecto .NET aplicando el patrón MVC. Para esta entrega se agregó un módulo de **ABM de Vehículos**, que permite listar, buscar, crear, modificar y eliminar vehículos mediante baja lógica.

## Funcionalidades agregadas

- Listado de vehículos.
- Alta de vehículos.
- Modificación de vehículos existentes.
- Eliminación lógica mediante el campo `Borrado`.
- Búsqueda por marca, modelo, patente, año, color o estado.
- Vistas Razor para cada operación.
- Controller MVC específico para vehículos.
- ViewModel propio para representar la entidad vehículo.
- Script SQL para crear la tabla `Vehiculos` y cargar datos iniciales.

## Tecnologías utilizadas

- ASP.NET Core MVC
- .NET 9
- C#
- Razor Views
- SQL Server
- Microsoft.Data.SqlClient
- Bootstrap

## Estructura principal del proyecto

```text
ProgramacionV/
├── Controllers/
│   ├── HomeController.cs
│   ├── RolController.cs
│   ├── UsuarioController.cs
│   └── VehiculoController.cs
├── Models/
│   ├── RolViewModel.cs
│   ├── UsuarioViewModel.cs
│   └── VehiculoViewModel.cs
├── Views/
│   ├── Home/
│   ├── Rol/
│   ├── Usuario/
│   └── Vehiculo/
├── Scripts/
│   └── CrearTablaVehiculos.sql
├── appsettings.json
├── appsettings.Development.example.json
└── ProgramacionV.csproj
```

## Requisitos previos

Antes de ejecutar el proyecto se necesita tener instalado:

- Visual Studio 2022 o superior.
- SDK de .NET 9.
- SQL Server o SQL Server Express.
- SQL Server Management Studio, Azure Data Studio o una herramienta similar para ejecutar scripts SQL.

## Pasos para desplegar el proyecto en entorno local

### 1. Descargar o clonar el proyecto

Descargar el ZIP del proyecto o clonarlo desde el repositorio compartido.

Si se descarga como ZIP, descomprimirlo en una carpeta local.

Ejemplo:

```text
C:\Proyectos\ProgramacionV
```

### 2. Abrir la solución

Abrir Visual Studio y seleccionar el archivo:

```text
ProgramacionV.slnx
```

También se puede abrir directamente la carpeta del proyecto desde Visual Studio.

### 3. Restaurar paquetes NuGet

Visual Studio normalmente restaura los paquetes automáticamente al abrir el proyecto.

Si no lo hace, ejecutar desde una terminal ubicada en la carpeta del proyecto:

```bash
dotnet restore
```

### 4. Crear la base de datos

Crear una base de datos en SQL Server con el nombre:

```sql
ProgramacionV
```

Ejemplo:

```sql
CREATE DATABASE ProgramacionV;
GO
```

### 5. Crear la tabla de vehículos

Ejecutar el script incluido en el proyecto:

```text
ProgramacionV/Scripts/CrearTablaVehiculos.sql
```

Este script crea la tabla `Vehiculos` y carga algunos registros iniciales para poder probar el ABM.

### 6. Configurar la cadena de conexión

El proyecto incluye un archivo de ejemplo:

```text
appsettings.Development.example.json
```

Tomar ese archivo como referencia y configurar la cadena de conexión real en:

```text
appsettings.Development.json
```

Ejemplo con autenticación SQL Server:

```json
{
  "ConnectionStrings": {
    "MiBaseLocal": "Server=localhost;Database=ProgramacionV;User Id=usuario;Password=contraseña;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

Ejemplo con autenticación integrada de Windows:

```json
{
  "ConnectionStrings": {
    "MiBaseLocal": "Server=localhost;Database=ProgramacionV;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

Importante: no subir credenciales reales al repositorio. Para compartir el proyecto, usar valores de ejemplo.

### 7. Ejecutar el proyecto

Desde Visual Studio, presionar:

```text
F5
```

o ejecutar sin depuración con:

```text
Ctrl + F5
```

También se puede ejecutar desde consola:

```bash
dotnet run --project ProgramacionV/ProgramacionV.csproj
```

### 8. Probar el ABM de Vehículos

Una vez iniciado el proyecto, ingresar desde la pantalla principal a la sección:

```text
ABM de Vehículos
```

Desde ahí se puede:

- Ver el listado de vehículos.
- Buscar vehículos.
- Crear un nuevo vehículo.
- Modificar un vehículo existente.
- Eliminar un vehículo de forma lógica.

## Archivos principales agregados para la actividad

### Modelo

```text
Models/VehiculoViewModel.cs
```

Representa los datos principales de la entidad vehículo.

### Controlador

```text
Controllers/VehiculoController.cs
```

Contiene la lógica de consulta, alta, modificación, búsqueda y eliminación lógica de vehículos.

### Vistas

```text
Views/Vehiculo/Index.cshtml
Views/Vehiculo/Create.cshtml
Views/Vehiculo/Modify.cshtml
Views/Vehiculo/ModifyForm.cshtml
```

Permiten interactuar con el ABM desde la interfaz web.

### Script SQL

```text
Scripts/CrearTablaVehiculos.sql
```

Crea la tabla necesaria para el funcionamiento del módulo.

## Aclaración sobre el uso de IA

Para esta actividad se utilizó asistencia de IA como apoyo para estructurar la funcionalidad, generar código base, revisar el patrón MVC y documentar el despliegue del proyecto.

La implementación fue adaptada al proyecto existente, respetando la estructura de controladores, modelos y vistas que ya tenía la aplicación.

## Consideraciones para el docente

El módulo agregado corresponde a una entidad nueva llamada `Vehiculo`. La funcionalidad fue integrada al proyecto MVC existente y puede probarse desde la pantalla principal de la aplicación.

Para ejecutar correctamente el proyecto, es necesario configurar una cadena de conexión válida y ejecutar previamente el script de creación de tabla incluido en la carpeta `Scripts`.

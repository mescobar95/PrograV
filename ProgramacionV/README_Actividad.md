# Actividad Programación V

## Funcionalidad agregada

Se agregó un nuevo módulo MVC para administrar vehículos.

## Entidad utilizada

**Vehículo**

Campos principales:

- Id
- Marca
- Modelo
- Patente
- Año
- Color
- Estado
- Borrado lógico

## Funciones implementadas

- Listado de vehículos.
- Búsqueda por marca, modelo, patente, año, color o estado.
- Alta de vehículos.
- Modificación de vehículos.
- Baja lógica de vehículos.
- Validaciones básicas en el controlador.
- Vistas Razor separadas para listar, crear y modificar.
- Acceso desde la página principal del sistema.

## Archivos agregados

- `Models/VehiculoViewModel.cs`
- `Controllers/VehiculoController.cs`
- `Views/Vehiculo/Index.cshtml`
- `Views/Vehiculo/Create.cshtml`
- `Views/Vehiculo/Modify.cshtml`
- `Views/Vehiculo/ModifyForm.cshtml`
- `Scripts/CrearTablaVehiculos.sql`

## Base de datos

Antes de probar el módulo, ejecutar el script:

```sql
Scripts/CrearTablaVehiculos.sql
```

## Observación sobre uso de IA

La IA se utilizó como asistencia para proponer la estructura MVC, generar el controlador, las vistas y validar la coherencia del ABM con el proyecto existente.

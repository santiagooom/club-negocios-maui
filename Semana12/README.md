# DBCC Taller Semana 12

Aplicación independiente de la versión P2. El prompt se obtuvo ejecutando la función original `build` del generador de la Semana 12 con los valores de `configuracion_generador.json`. No se añadieron requisitos a su plantilla. Abrir `Generador_DBCC.html` permite consultar los campos y volver a descargarlo.

## Abrir en Visual Studio

1. Instalar la carga de trabajo de desarrollo .NET MAUI con SDK .NET 10.
2. Abrir `DBCC/DBCC.csproj`.
3. Seleccionar Windows Machine o un emulador Android y ejecutar.
4. Iniciar con `admin` / `Admin123` (solo datos académicos ficticios).

El código usa NavigationPage, CreateWindow y archivos .xaml.cs; no usa Shell, MVVM ni servicios propios con inyección de dependencias. `Datos/BaseDatos.cs` solo abre la conexión y crea las tablas. Las operaciones CRUD se encuentran en cada página.

## Compilar

```powershell
dotnet workload install maui
dotnet build DBCC/DBCC.csproj -f net10.0-windows10.0.19041.0
dotnet build DBCC/DBCC.csproj -f net10.0-android
```

## Pruebas manuales

- Entrar con credenciales válidas e inválidas y cerrar sesión; no debe poderse volver al menú sin iniciar otra vez.
- Crear, buscar, seleccionar, editar y eliminar un registro en cada módulo; cancelar también una eliminación.
- Comprobar correo institucional, progreso 0–100, hora HH:mm, horas positivas y XP no negativo.
- Comprobar selección de miembros y actividades desde listas y protección de registros referenciados.
- Cerrar y volver a abrir la aplicación: los cambios deben mantenerse y los datos de ejemplo no duplicarse.

## Evidencias automáticas de ejecución

En compilación Debug, si se define `DBCC_EVIDENCE_DIR` antes de ejecutar, la aplicación recorre el login y los controles CRUD, comprueba la persistencia y guarda capturas reales con Screenshot.CaptureAsync. El resultado se escribe en `resultado.txt`. Esta opción es un apoyo de pruebas, no sustituye documentar lo que realmente se logró ejecutar. El workflow `DBCC Semana 12 build and evidence` intenta compilar y ejecutar en Windows.

Los registros se guardan en un archivo SQLite dentro de FileSystem.AppDataDirectory. No hay sincronización entre dispositivos ni conexión automática con Teams o Telegram. Los enlaces a recursos conservan los permisos del proveedor.

## Asistencia de IA

Herramienta utilizada en esta actividad: ChatGPT (Codex). Se generaron el código, las pruebas y la documentación a partir del prompt del docente. Revisar los resultados y registros adjuntos para distinguir pruebas ejecutadas de tareas pendientes.

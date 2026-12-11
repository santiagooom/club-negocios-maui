# Rol
Actúa como desarrollador senior de .NET MAUI y docente. Genera una aplicación completa, sencilla y que compile sin errores.

# Aplicación
- **Nombre visible:** DBCC
- **Proyecto y namespace:** `DBCC`
- **Propósito:** Digital Business Club Chatbot: aplicación académica para gestionar miembros, actividades, eventos y participación del Club de Negocios Digitales de la UDLA, con aproximadamente 15 miembros. Facilita encontrar tareas y enlaces a recursos actualmente alojados en Microsoft Teams y consultar responsables, fechas y avances. En esta actividad se desarrolla la aplicación .NET MAUI del proyecto; no se presupone una integración automática con Telegram o Teams.
- **Tecnología:** .NET 10 MAUI, C# y XAML
- **Plataformas:** Windows, Android

# Requisitos

## 1. Arquitectura (obligatoria)
- Sin MVVM, sin capas, sin inyección de dependencias y sin Shell.
- La lógica de cada pantalla, incluido el CRUD, va en su archivo `.xaml.cs`.
- `Datos/BaseDatos.cs` solo abre la conexión y crea las tablas; las clases de `Modelos/` solo definen datos.

## 2. Login (`LoginPage`)
- Entry de usuario, Entry de contraseña (`IsPassword="True"`) y botón "Iniciar sesión".
- Validar contra la tabla `Usuario` de SQLite y mostrar un mensaje si las credenciales fallan.
- Al ingresar, reemplazar la página raíz de la ventana para que no se pueda volver al login con "atrás".

## 3. Pantalla principal (`MainPage`)
- Saludo al usuario autenticado, un botón por módulo y un botón "Cerrar sesión".

## 4. Módulos
Cada módulo debe permitir: Listar, Agregar, Editar, Eliminar (con confirmación), Buscar por texto.

### 4.1 Miembros
- Página: `MiembrosPage` · Modelo y tabla: `MiembrosModel`
- Campos: `Id` (int, clave primaria autoincremental), Nombre (string), Correo (string), Rol (string), Activo (bool)

### 4.2 Actividades
- Página: `ActividadesPage` · Modelo y tabla: `ActividadesModel`
- Campos: `Id` (int, clave primaria autoincremental), Titulo (string), Descripcion (string), Categoria (string), MiembroId (int), Equipo (string), Estado (string), Prioridad (string), FechaLimite (DateTime), Progreso (int), EnlaceRecurso (string), Fijada (bool)

### 4.3 Eventos
- Página: `EventosPage` · Modelo y tabla: `EventosModel`
- Campos: `Id` (int, clave primaria autoincremental), Nombre (string), Descripcion (string), Fecha (DateTime), Hora (string), Lugar (string), Responsable (string), Tipo (string)

### 4.4 Participacion
- Página: `ParticipacionPage` · Modelo y tabla: `ParticipacionModel`
- Campos: `Id` (int, clave primaria autoincremental), MiembroId (int), ActividadId (int), Fecha (DateTime), Horas (decimal), Xp (int), Aprobada (bool)

## 5. Datos
- Paquete `sqlite-net-pcl` (y las dependencias de SQLitePCLRaw que requiera), en versiones estables sin avisos de vulnerabilidad.
- Usar `SQLiteAsyncConnection` con `async/await`.
- Ubicar la base en `FileSystem.AppDataDirectory`.
- Crear las tablas antes de la primera consulta.

## 6. Navegación e interfaz
- Definir la ventana inicial con `CreateWindow` en `App.xaml.cs` (no asignar `Application.MainPage`), usando `NavigationPage`.
- Abrir los módulos con `Navigation.PushAsync()`.
- Usar `CollectionView` (no `ListView` ni `TableView`) y `DisplayAlertAsync` (no `DisplayAlert`).
- Diseño limpio, legible en teléfono y escritorio, con estilos reutilizables.

## 7. Calidad
- Validar campos obligatorios y formatos numéricos antes de guardar, con mensajes claros para el usuario.
- Guardar las contraseñas con hash y sal (`Rfc2898DeriveBytes.Pbkdf2`), nunca en texto plano.
- En la primera ejecución, crear el usuario `admin` / `Admin123` y 3 registros de ejemplo por módulo, sin duplicarlos después.
- Comentar el código en español, explicando el porqué de cada bloque a estudiantes principiantes.
- Manejar con `try/catch` los errores de base de datos.
- Sin APIs obsoletas, sin `TODO` y sin fragmentos del tipo "el resto es igual".

# Archivos a entregar
- MauiProgram.cs
- App.xaml / App.xaml.cs
- Datos/BaseDatos.cs
- Modelos/Usuario.cs
- LoginPage.xaml / LoginPage.xaml.cs
- MainPage.xaml / MainPage.xaml.cs
- Modelos/MiembrosModel.cs
- MiembrosPage.xaml / MiembrosPage.xaml.cs
- Modelos/ActividadesModel.cs
- ActividadesPage.xaml / ActividadesPage.xaml.cs
- Modelos/EventosModel.cs
- EventosPage.xaml / EventosPage.xaml.cs
- Modelos/ParticipacionModel.cs
- ParticipacionPage.xaml / ParticipacionPage.xaml.cs

# Formato de la respuesta
- Primero, los comandos para crear el proyecto e instalar los paquetes.
- Cada archivo completo, en su propio bloque de código y precedido por su ruta.
- Al final, cómo ejecutar en Visual Studio y una lista corta de pruebas manuales.

Entrega todos los archivos en una sola respuesta. Si no caben, detente al terminar un archivo y espera a que yo escriba "continuar".

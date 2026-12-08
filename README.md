# PlataformaStreaming

[Español](#español) | [English](#english)

---

## Español

Plataforma cliente-servidor de música y películas desarrollada en **.NET** mediante **Web Services SOAP / XML** sobre HTTP, con transmisión multimedia progresiva por bloques y reproducción integrada con **LibVLCSharp**[cite: 5].

### Arquitectura y Componentes
* **Cliente (`ClienteStreaming` — Windows Forms, .NET 10):** Interfaz gráfica con autenticación por rol (`LoginForm`), panel de administración para publicar o eliminar multimedia (`AdminForm`) y catálogo con favoritos y reproductor interno (`ClienteForm`) mediante el proxy WCF `proxyStreaming`[cite: 5, 6].
* **Servidor (`ServidorWebStreaming` — ASP.NET, .NET Framework 4.8):** Servicio web sin estado alojado en IIS (`GestorStreaming.asmx`) con 9 `[WebMethod]`, persistencia en `datos.xml` mediante `XmlSerializer` y almacenamiento físico en `Media/`[cite: 5, 8, 9].

### Funcionamiento Clave
* **Streaming progresivo por bloques:** El cliente solicita fragmentos de **512 KB** (`DescargarContenido`) mediante `FileStream.Seek` en el servidor, pre-carga el índice final en archivos `.mp4` y comienza la reproducción tras llenar un búfer inicial de **1 MB** en `%TEMP%` (`FileShare.ReadWrite`) mientras el resto descarga en segundo plano[cite: 7, 10].
* **Control de concurrencia y carga:** Lectura de bloques fuera de bloqueo para permitir múltiples clientes simultáneos, cancelación limpia con `CancellationTokenSource` y límite en `Web.config` ampliado a **50 MB** (archivos de hasta 35 MB)[cite: 7, 9, 10].

### Ejecución y Recomendación de Despliegue
1. Abrir `PlataformaStreaming.slnx` en Visual Studio[cite: 4, 12].
2. Para pruebas rápidas puedes iniciar `ServidorWebStreaming` con IIS Express; sin embargo, **se recomienda publicar y alojar `ServidorWebStreaming` en IIS** (con un *Application Pool* compatible con .NET Framework 4.8 y permisos de lectura/escritura sobre `datos.xml` y `Media/`)[cite: 5, 9].
3. Apuntar la referencia `proxyStreaming` del cliente a la URL del servicio (`GestorStreaming.asmx`), establecer `ClienteStreaming` como proyecto de inicio y ejecutar[cite: 4, 5, 9].

---

## English

Client-server music and movie streaming platform built on **.NET** using **SOAP / XML Web Services** over HTTP, featuring progressive chunk-based media streaming and an embedded **LibVLCSharp** player[cite: 5].

### Architecture & Components
* **Client (`ClienteStreaming` — Windows Forms, .NET 10):** Desktop UI featuring role-based authentication (`LoginForm`), admin content management (`AdminForm`), and user catalog, favorites, and embedded media playback (`ClienteForm`) via the `proxyStreaming` WCF proxy[cite: 5, 6].
* **Server (`ServidorWebStreaming` — ASP.NET, .NET Framework 4.8):** Stateless IIS web service (`GestorStreaming.asmx`) exposing 9 `[WebMethod]` endpoints, XML persistence (`datos.xml` via `XmlSerializer`), and physical media storage under `Media/`[cite: 5, 8, 9].

### Key Features
* **Progressive Chunk Streaming:** Streams files in **512 KB** blocks (`DescargarContenido`) using server-side `FileStream.Seek`, pre-fetches trailing `.mp4` index atoms, and starts playback after buffering **1 MB** into a temporary file (`FileShare.ReadWrite`) while downloading the remainder in the background[cite: 7, 10].
* **Concurrency & Limits:** Lock-free media block reads for concurrent clients, clean stream switching via `CancellationTokenSource`, and `Web.config` request limits raised to **50 MB** (supporting uploads up to 35 MB)[cite: 7, 9, 10].

### Quick Start & Deployment Note
1. Open `PlataformaStreaming.slnx` in Visual Studio[cite: 4, 12].
2. You can run `ServidorWebStreaming` via IIS Express for quick local testing, but **publishing and hosting `ServidorWebStreaming` on IIS is recommended** (using a .NET Framework 4.8 Application Pool with read/write permissions for `datos.xml` and `Media/`)[cite: 5, 9].
3. Point the client's `proxyStreaming` service reference to the hosted `GestorStreaming.asmx` URL, set `ClienteStreaming` as the startup project, and run[cite: 4, 5, 9].

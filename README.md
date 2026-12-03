# Auditoría y Corrección de Errores — Sistema de Reservas de Salas

Este documento resume la revisión funcional y de seguridad realizada sobre el **Sistema de Reservas de Salas** (arquitectura en capas: **Datos**, **Flujo**, **Presentación/Web** y **Configuración**), cubriendo tanto el uso normal del sistema como posibles intentos de abuso o escalamiento de privilegios.

---

## Resumen de los 11 errores corregidos

| # | Capa | Componente | Problema encontrado | Riesgo si no se corregía | Corrección aplicada |
|---|---|---|---|---|---|
| 1 | Datos | `RegistroDatos.cs` | `IRepositorioReservas` registrado con `AddTransient` | Cada inyección/petición obtenía una lista vacía; las reservas no persistían en memoria | Cambiado a `AddSingleton<IRepositorioReservas, RepositorioReservas>()` |
| 2 | Datos | `RepositorioSalas.cs` | Devolvía la lista interna `_salas` sin bloqueo (`lock`) | Mutación accidental/externa de la colección o condiciones de carrera en concurrencia | Sincronización con `_candado` y retorno de copia con `_salas.ToList()` |
| 3 | Flujo | `ServicioCuentas.cs` | `Registrar` no normalizaba datos ni validaba `clave` nula/vacía | `ArgumentNullException` al iniciar si faltaba una semilla o registro de datos inválidos | Validación de nulos/vacíos y normalización (`Trim()`) de correo y nombre |
| 4 | Flujo / Web | `IServicioReservas`, `ServicioReservas.cs`, `ReservasController.cs` | La creación de reservas se hacía directamente desde el controlador | Violación de capas, acoplamiento de reglas al controlador y falta de uso de `TimeProvider` | Método `Crear(NuevaReservaDto, usuarioCorreo)` en el servicio con `TimeProvider` |
| 5 | Flujo | `ServicioReservas.cs` | El solapamiento solo evaluaba si `Inicio` caía dentro de una reserva existente | Doble reserva cuando el nuevo rango iniciaba antes o envolvía una reserva confirmada | Condición completa de cruce de intervalos (`Inicio < r.Fin && Fin > r.Inicio`) |
| 6 | Flujo | `ServicioReservas.cs` | Faltaban validaciones de sala activa/existente, rango de fechas y fechas pasadas | Reservar salas inactivas/en mantenimiento (`SalaId = 4`), `Fin <= Inicio` o fechas pasadas | Validación de existencia y `Activa`, `Fin > Inicio`, reloj (`TimeProvider`) y motivo |
| 7 | Flujo / Web | `IServicioReservas`, `ServicioReservas.cs`, `ReservasController.cs` | No se validaba propiedad ni rol `Admin` al ver o cancelar una reserva | IDOR: un usuario podía consultar o cancelar reservas de otro usuario cambiando el `id` | Verificación de propietario o rol `Admin`; lanza `AccesoDenegadoException` si no aplica |
| 8 | Presentación / Seguridad | `AdminController.cs` | Falta de atributo `[Authorize(Roles = "Admin")]` en el controlador | Usuarios con rol `Estudiante` podían acceder a `/Admin/Reservas` y ver todas las reservas | Agregado `[Authorize(Roles = nameof(RolUsuario.Admin))]` a `AdminController` |
| 9 | Presentación | `ReservasController.cs` | `Detalle(int id)` hacía `MapearUna(reserva!)` sin validar `null` ni excepciones | `NullReferenceException` (error 500) al consultar IDs inexistentes y falta de control de acceso | Uso de `_servicio.Obtener(...)` con manejo de `NoEncontradoException` y `AccesoDenegadoException` |
| 10 | Seguridad / Config | `CuentaController.cs`, `Program.cs` | Contraseña en log, cookie con `HttpOnly = false` y `UseDeveloperExceptionPage` sin filtro | Exposición de contraseñas en logs, acceso a cookie vía JS ante XSS y fugas de detalle de error | Eliminada clave del log, `Cookie.HttpOnly = true` y `UseDeveloperExceptionPage` solo en `Development` |
| 11 | Presentación | `ReservasController.cs`, `CuentaController.cs`, `Crear.cshtml` | Binding directo a `Reserva`, sin `ModelState.IsValid` ni `[ValidateAntiForgeryToken]` | Over-posting de campos de entidad, procesamiento de datos inválidos y vulnerabilidad CSRF | Uso de `NuevaReservaVm`, validación de `ModelState.IsValid` y `[ValidateAntiForgeryToken]` en `POST` |

---

## Detalle por capa

### 1. Capa de Datos y Configuración
* **`RegistroDatos.cs` (#1):** Se registra `IRepositorioReservas` como `Singleton` para mantener las reservas en memoria compartidas a lo largo del ciclo de vida de la aplicación.
* **`RepositorioSalas.cs` (#2):** Se protege `ObtenerTodas()` y `ObtenerPorId(int id)` con `_candado` y se devuelve una nueva lista (`_salas.ToList()`) para evitar mutaciones externas.
* **`Program.cs` (#10):** Se configura `o.Cookie.HttpOnly = true`, `SameSite = SameSiteMode.Lax` y `CookieSecurePolicy.SameAsRequest`. El middleware `UseDeveloperExceptionPage()` queda únicamente dentro de `if (app.Environment.IsDevelopment())`, usando `UseExceptionHandler("/Home/Error")` y `UseHsts()` en otros entornos.

### 2. Capa de Flujo (Reglas de Negocio)
* **`ServicioCuentas.cs` (#3):** Se limpian espacios con `Trim()` en correo y nombre, y se valida que correo, nombre y contraseña no sean nulos ni vacíos antes de registrar o validar.
* **`ServicioReservas.cs` (#4, #5, #6, #7):**
  * Centraliza `Crear(NuevaReservaDto, usuarioCorreo)` utilizando `TimeProvider`.
  * Verifica existencia de la sala (`NoEncontradoException` si no existe) y que `sala.Activa` sea `true` (`ReglaNegocioException` si está inactiva).
  * Valida que `Fin > Inicio`, que `Inicio` no sea anterior a la fecha/hora actual del reloj configurado y que `Motivo` tenga entre 3 y 200 caracteres.
  * Detecta cualquier solapamiento con reservas en estado `Confirmada` de la misma sala mediante `dto.Inicio < r.Fin && dto.Fin > r.Inicio`.
  * Exige ser el propietario de la reserva o tener rol `Admin` tanto en `Obtener` como en `Cancelar`, lanzando `AccesoDenegadoException` en caso contrario.

### 3. Capa de Presentación (Controladores y Vistas)
* **`AdminController.cs` (#8):** Restringido mediante `[Authorize(Roles = nameof(RolUsuario.Admin))]`.
* **`ReservasController.cs` (#4, #7, #9, #11):**
  * `Crear` (GET y POST) trabaja con `NuevaReservaVm`, valida `ModelState.IsValid` recargando `ViewBag.Salas` ante errores, delega en `_servicio.Crear(...)` y captura `ReglaNegocioException` / `NoEncontradoException`.
  * `Detalle` y `Cancelar` delegan en el servicio pasando el usuario actual y si es `Admin`, manejando `NoEncontradoException` y `AccesoDenegadoException`.
  * Las acciones `POST` (`Crear`, `Cancelar`) incluyen `[ValidateAntiForgeryToken]`.
* **`CuentaController.cs` (#10, #11):** Se retira `vm.Clave` del log de inicio de sesión y se mantiene `[ValidateAntiForgeryToken]` en las acciones `POST`.
* **`Views/Reservas/Crear.cshtml` (#11):** Se actualiza el modelo de la vista a `@model NuevaReservaVm` para alinear el formulario con las validaciones del view model.

---

## Pruebas realizadas (usuario normal vs. intento de abuso)

* **Flujo normal:** Iniciar sesión, listar salas activas, crear una reserva válida, consultar "Mis reservas", ver el detalle de una reserva propia y cancelarla.
* **Intento de abuso y casos límite:**
  1. Un usuario `Estudiante` intenta acceder a `/Admin/Reservas` -> redirigido a `Cuenta/Denegado`.
  2. Un usuario intenta ver o cancelar (`/Reservas/Detalle/{id}` o `/Reservas/Cancelar/{id}`) una reserva de otro usuario -> redirigido a `Cuenta/Denegado`.
  3. Solicitar un `id` inexistente en `Detalle` o `Cancelar` -> mensaje controlado en `TempData["Error"]` sin `NullReferenceException`.
  4. Intentar reservar `SalaId = 4` (inactiva), con `Fin <= Inicio`, en fecha pasada o solapando un rango existente (inicio previo o intervalo envolvente) -> rechazado con mensaje de regla de negocio.
  5. Enviar formularios `POST` sin token antiforgery o con campos inválidos -> rechazado por validación de antiforgery o `ModelState`.

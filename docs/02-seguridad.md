# Parte 2 — Usuarios y seguridad

Rama feature/02-seguridad creada desde feature/01-interfaz porque main todavía no contiene la interfaz. No fusionar hasta validar ambas partes. Mantiene .NET 8 (sin soporte; solo prototipo local ficticio) y EF Core 8.0.34.

## Instalación en Windows
Detener F5. En la raíz del repositorio, comprobar git status y conservar cambios propios.
```powershell
git fetch origin
git switch --track origin/feature/02-seguridad
dotnet restore SIGEC.sln
dotnet build SIGEC.sln
```
Si ya existe localmente: git switch feature/02-seguridad; git pull --ff-only origin feature/02-seguridad.
En SSMS conectado a BRAVO, respaldar SIGEC_DB y ejecutar database/02-seguridad.sql completo con F5. Debe mostrar 02-seguridad y tres roles. No ejecutar migraciones automáticas, EnsureCreated o recrear la BD. Conservar User Secrets SigecDb.
Crear primer administrador desde terminal interactiva (sin contraseña en parámetros o secretos):
```powershell
dotnet run --project src/SIGEC.Web/SIGEC.Web.csproj --launch-profile SIGEC -- --crear-admin
```
Capturar nombre, correo y contraseña privada, luego confirmarla. No se muestran caracteres. Mínimo 12 caracteres, mayúscula, minúscula, número, símbolo y 5 caracteres distintos. No compartir credenciales. El proceso finaliza y no inicia el sitio; si ya existe administrador no modifica nada. Si falla, verificar SQL y ejecutar nuevamente.
F5 en SIGEC.Web, abrir https://localhost:7180. Iniciar sesión con el correo y contraseña elegidos. En Configuración > Usuarios y seguridad crear cuentas Auditor y Responsable empresarial de prueba.

## Funcionalidad
Identity almacena hash con salt, no contraseñas en claro. Cookie HTTPS HttpOnly SameSite Lax, sesión no persistente 30 minutos con renovación por actividad; validación de security stamp por petición. Bloqueo de cuenta 15 minutos tras 5 fallos para cuentas activas y límite 15 solicitudes de login/minuto/IP. Antiforgery global para POST, redirección local validada, roles exigidos por defecto. No hay autorregistro. Admin inicial protegido; alta y cambio de rol entre Auditor/Responsable, activar/desactivar cuentas operativas, cambiar contraseña propia, cierre de sesión, bitácora reciente. Bitácora guarda eventos e IDs, no contraseñas ni correo de intentos fallidos. Las políticas Evaluar y Capturar están registradas para acciones futuras; no existen datos empresariales accesibles en estas pantallas aún. El alcance por empresa y las membresías se implementan en Parte 3 y deben verificarse antes de habilitar datos. No hay recuperación automática ni MFA todavía.

## Validación local
1. Compilar, ejecutar SQL dos veces y comprobar que no duplica roles ni borra empresas.
2. Alta admin inicial y repetir comando; no debe crear otro.
3. Abrir / en incógnito: redirige a login. Verificar contraseña incorrecta y bloqueo con cuenta operativa de prueba.
4. Login admin, verificar diseño, crear Auditor y Responsable; correo duplicado y rol no permitido deben rechazarse.
5. Probar acceso directo a /Usuarios y /modulos/configuracion como cuentas operativas: denegado. /Home/Conexion solo admin en Development.
6. Cambiar rol/desactivar una cuenta operativa desde otra sesión; la sesión anterior debe invalidarse al siguiente acceso. Confirmar que admin protegido no cambia.
7. Cambiar contraseña propia, volver a iniciar sesión y cerrar sesión. Acceso posterior a / debe pedir login.
8. Verificar bitácora y hashes sin copiar ni publicar sus valores.
9. Probar login y menú en móvil. No se ejecutó compilación o SQL remoto desde la edición de GitHub; prueba local pendiente.

Antes de usar información real: migrar a .NET soportado, validar aislamiento por empresa, MFA, recuperación y políticas de respaldo, revisar seguridad y privacidad.
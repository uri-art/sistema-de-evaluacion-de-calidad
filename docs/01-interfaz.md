# Parte 1 — Interfaz general (v0.2.0 prevista)

Rama: feature/01-interfaz. Base: main con infraestructura validada.

Diseño propio inspirado en las referencias aportadas: barra lateral azul oscuro agrupada por módulos, tarjetas de indicadores de color, paneles blancos, navegación activa, iconos SVG locales y diseño adaptable. Layout MVC compartido, vistas parciales de cabecera y menú, catálogo de rutas y pantallas de estado pendiente. Sin CDN ni dependencias adicionales. Los indicadores se muestran como guiones y gráficos vacíos, no como datos de la base. No hay autenticación, carga de archivos ni acciones de auditoría aún.

## Actualizar
Detener F5, abrir terminal en la raíz, ejecutar git status y guardar/confirmar cambios propios antes de cambiar de rama. Después:
```powershell
git fetch origin
git switch --track origin/feature/01-interfaz
dotnet restore SIGEC.sln
dotnet build SIGEC.sln
```
Si ya existe la rama local, usar git switch feature/01-interfaz y git pull --ff-only origin feature/01-interfaz. Ejecutar SIGEC.Web con F5. No ejecutar SQL nuevo: SIGEC_DB y secrets.json se conservan.

## Pruebas locales pendientes
- Inicio: cuatro tarjetas sin cifras inventadas, paneles de cumplimiento, histórico y auditorías vacíos.
- Cada enlace del menú abre su módulo y marca la opción activa. Ruta inexistente /modulos/no-existe devuelve 404.
- Contraer/expandir menú de escritorio; preferencia persistente al recargar.
- A 375 px de ancho, abrir menú, navegar, cerrar con Escape o fondo; comprobar desplazamiento y ausencia de recortes.
- Abrir y cerrar notificaciones y perfil, que explican su estado pendiente.
- Probar conexión desde Inicio: muestra mensaje sin salir de la página. /Home/Conexion conserva respuesta JSON en desarrollo.
- Revisar consola y recursos CSS/JS/SVG (sin errores).
- Confirmar que Program.cs, configuración de secretos, infraestructura y SQL no cambiaron.

Solo datos ficticios; repositorio público. Integrar a main después de las pruebas locales. No se ha ejecutado la compilación ni probado la aplicación en BRAVO desde el entorno de edición.

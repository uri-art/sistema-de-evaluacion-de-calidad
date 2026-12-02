# SIGEC — Plan maestro de desarrollo

Estado inicial validado por el usuario: solución MVC de cuatro capas, SQL Server 2022 local, SIGEC_DB, dbo.Empresas y endpoint de conexión exitoso. Main de referencia: f81f30e1331e5ddfecc572b4a641c8c22c447471.

## Entregas
Cada rama se crea desde main después de integrar y validar la anterior. No se crean ramas futuras desde una base obsoleta. Versiones previstas (no etiquetas publicadas):

| Parte | Versión | Rama | Diseño, código y datos | Criterio de aceptación |
|---|---|---|---|---|
| 0 | 0.1.0 | main | Infraestructura inicial; database/01-inicial.sql | Conexión exitosa y página inicial (confirmado por usuario) |
| 1 | 0.2.0 | feature/01-interfaz | Layout MVC, navegación, diseño responsivo, estados vacíos, CSS/JS locales; sin cambio SQL | Navegación y diseño en escritorio y móvil, sin métricas ficticias presentadas como reales |
| 2 | 0.3.0 | feature/02-seguridad | ASP.NET Core Identity, usuarios, roles Admin/Auditor/Responsable, autorización, bitácora inicial; 02-seguridad.sql | Acceso por rol, contraseñas seguras, bloqueo, no acceso anónimo a datos |
| 3 | 0.4.0 | feature/03-empresas | CRUD, sectores, perfil de empresa, áreas, procesos, certificaciones y membresías; 03-empresas.sql | Registrar, editar, consultar, desactivar y verificar separación por empresa |
| 4 | 0.5.0 | feature/04-catalogo | Normas, categorías, tipos, versiones, jurisdicción, fuentes, referencias cruzadas; 04-catalogo.sql | Catálogo completo de referencias de las capturas y adicionales acordadas, sin duplicar familias/partes |
| 5 | 0.6.0 | feature/05-requisitos | Requisitos, preguntas reutilizables, ponderaciones, plantillas de evidencia, versiones; 05-requisitos.sql | Editar y publicar cuestionarios con trazabilidad, distinguir borrador de contenido validado |
| 6 | 0.7.0 | feature/06-aplicabilidad | Motor de reglas, diagnóstico por perfil, confirmación de alcance, justificación N/A; 06-aplicabilidad.sql | Empresas de distintos sectores reciben sugerencias distintas y explicables |
| 7 | 0.8.0 | feature/07-auditorias | Crear auditoría, alcance, asignación, instantáneas de requisitos, respuestas y avance; 07-auditorias.sql | Guardar, reanudar y consultar una auditoría sin alterar su historia |
| 8 | 0.9.0 | feature/08-evidencias | Archivos fuera de wwwroot, límites/tipos, hash SHA-256, acceso por empresa, entrevistas, inspecciones, registros; 08-evidencias.sql | Carga/descarga autorizada y rechazo de archivos inválidos; solo datos ficticios |
| 9 | 0.10.0 | feature/09-evaluacion | Revisión humana, aceptación/rechazo, evaluación por requisito, hallazgos y criticidad; 09-evaluacion.sql | Una declaración sin verificar no se convierte en cumplimiento; decisiones trazables |
| 10 | 0.11.0 | feature/10-dashboard | Métricas ponderadas, cobertura, evolución, filtros, gráficos con Chart.js local; 10-resultados.sql | Resultados reproducibles a partir de datos reales de prueba, N/A justificado excluido |
| 11 | 0.12.0 | feature/11-mejora | Acciones correctivas, responsables, plazos, evidencias, reevaluación; 11-mejora.sql | Flujo de hallazgo a cierre verificado e histórico |
| 12 | 0.13.0 | feature/12-reportes | Informes PDF/Excel, filtros, alcance, fechas y leyenda de diagnóstico; 12-reportes.sql solo si se requiere | Exportaciones coherentes con métricas y permisos |
| 13 | 0.14.0 | feature/13-administracion | Configuración, trazabilidad, administración de catálogos, respaldo/restauración de BD y archivos, retención; 13-administracion.sql | Restauración de prueba y revisión de permisos |
| 14 | 0.15.0 | feature/14-pruebas | Pruebas unitarias, integración SQL, seguridad, aislamiento, accesibilidad, rendimiento y cobertura normativa | Pruebas documentadas y errores críticos resueltos |
| 15 | 1.0.0 | feature/15-entrega | Manuales, instalación local, datos de demostración, revisión de dependencias y migración a plataforma soportada antes de uso real | Flujo integral validado por usuario, revisión experta de cobertura, entrega académica; no certificación |

## Reglas de implementación
- Clean Architecture: Domain, Application, Infrastructure y Web. Mantener User Secrets y autenticación Windows de SQL Server local.
- SQL versionado, incremental y reproducible: verificar base y prerrequisitos, transacciones cuando proceda, no eliminar datos; mantener modelo EF sincronizado. Un solo mecanismo de actualización (scripts SQL manuales), no aplicar migraciones automáticas paralelas. Registrar scripts aplicados; respaldar antes de cambios.
- No almacenar secretos, archivos de evidencia reales, copias de BD o información de empresas en GitHub. Repositorio público. .NET 8 solo para prototipo local ficticio; migrar a plataforma soportada antes de uso empresarial real.
- Identidad y autorización por organización desde el diseño, no solo ocultar botones. Validación servidor y antiforgery.
- Catálogo: todas las referencias proporcionadas, incluidas leyes mexicanas y referencias sectoriales, más ISO 9001, 9000, 9004, 19011, 31000, ISO/IEC 25010, ISO 14001 y 45001. Distinguir obligaciones legales, contractuales, normas voluntarias, guías y formatos. Registrar fuentes, ediciones y vigencia, revisar con especialista y respetar licencias (no reproducir normas de pago sin autorización). No afirmar cobertura de todas las leyes existentes.
- Evaluación: cumple verificado 1, parcial verificado 0.5, no cumple 0, pendiente/no verificado 0 provisional. Excluir N/A aprobado; si no hay requisitos aplicables, mostrar sin evaluación. Separar cobertura, criticidad y obligaciones legales del promedio. No emitir certificaciones.
- Cada entrega: descripción, rama, commit, scripts (si aplica), pasos de actualización, casos de prueba, limitaciones. PR a main después de confirmar pruebas locales.
- El desarrollo de código y la ejecución de SQL local de las partes 1–15 aún están pendientes. Este archivo es planificación, no implementación.

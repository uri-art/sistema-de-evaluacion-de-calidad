# Diseño inicial

## Arquitectura
- Domain: entidades y reglas.
- Application: casos de uso e interfaces.
- Infrastructure: EF Core y persistencia.
- Web: MVC y composición de dependencias.

## Flujo previsto
Perfil de organización → diagnóstico de aplicabilidad → aprobación de alcance → auditoría → evidencias → revisión humana → hallazgos → acciones correctivas → reevaluación.

## Reglas
Distinguir legislación obligatoria, requisitos contractuales, normas voluntarias, guías y formatos técnicos. Registrar edición, jurisdicción, fuente, criterio de aplicabilidad y versión del cuestionario. No aplicar todas las normas a todas las empresas. Las respuestas sin evidencia no acreditan cumplimiento. Justificar no aplicabilidad. Conservar historial de auditorías y evidencias con acceso restringido y hash. No publicar datos reales.

## Métricas propuestas
Por requisito aplicable: cumple verificado 1, parcial verificado 0.5, no cumple 0, pendiente/no verificado 0 provisional. Excluir N/A justificado. Cumplimiento = suma ponderada / peso total aplicable. Mostrar cobertura y requisitos críticos separados. La cifra es diagnóstico interno, no certificación.

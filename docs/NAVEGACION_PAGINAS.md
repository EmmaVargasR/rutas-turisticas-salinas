# Navegación por páginas

El menú reúne cinco páginas. Recorridos concentra la planificación de las visitas:

| Página | Dirección local |
| --- | --- |
| Conoce Salinas | `/` (también `/conoce-salinas`) |
| Explorar Salinas | `/explorar-salinas` |
| Lugares | `/lugares` |
| Esquema | `/esquema` |
| Recorridos | `/recorridos` |

El servidor C++ entrega la entrada compartida en esas direcciones. El módulo `navegacion.js` muestra únicamente los bloques de la página elegida, actualiza el título y `aria-current`, y mantiene el historial del navegador sin recargar los formularios en cada clic. `paginas.js` reúne las direcciones y la compatibilidad con los enlaces antiguos como `/#planificador`. Las URL con barra final funcionan gracias a la base de recursos `/`.

La portada y la galería pertenecen a Conoce Salinas. Lugares presenta un catálogo para visitantes sin registro, edición, eliminación ni controles de guardado. Recorridos muestra el planificador y su resultado, sin tarjetas adicionales de trayectos. Las conexiones se conservan en C++ para calcular las rutas.

Al calcular una ruta disponible se abre Explorar Salinas y se carga Unity. Al salir de esa página se retira el iframe para liberar recursos, conservando el último resultado. Volver al mapa permite cargarlo de nuevo. Desde el resultado se puede abrir el esquema o la representación interactiva. Seleccionar un extremo desde el esquema abre Recorridos.

Revisión del 29 de noviembre de 2026: se probaron los seis enlaces, los títulos y contenidos visibles, Atrás/Adelante, recarga de Recorridos y acceso directo a `/caminos/`. Museo → Confites abrió la página de exploración y Unity llegó a 50 m, 2 min y 100 %. El resultado se conservó al regresar a Recorridos y al abrir el esquema. No se alteraron los datos turísticos para estas comprobaciones.

Validación: `node tests/paginas.mjs` (3 pruebas), las 13 pruebas de diagrama y comunicación con Unity y `node tests/api.mjs` (incluye las seis páginas con y sin barra final, recursos base y 404 para una página inexistente). La aplicación se recompiló con el servidor actualizado.

## Vista amplia de Explorar Salinas

Al abrir Unity, la página compacta su encabezado y coloca la × de cierre junto al título. El visor ocupa el ancho disponible, con 16 píxeles de margen lateral en computadora y 8 en móvil. Su altura se calcula a partir de la ventana y la altura real del menú, observada con `ResizeObserver`; se mantienen alturas mínimas para que los controles no desaparezcan en ventanas bajas. La información adicional se encuentra en «Sobre el mapa y las medidas».

Comprobado con viewport de 1440 × 900: visor de aproximadamente 1393 × 696 píxeles, desde y=152 hasta y=848, con vista y controles dentro de la ventana. También se revisó a 390 × 844. La búsqueda Museo → Confites abrió el visor ampliado y llegó al 100 % con 50 m y 2 min. No fue necesario regenerar Unity ni modificar su escena para este ajuste.

## Planificación sin tarjetas de trayectos

Recorridos presenta únicamente el formulario para elegir origen, destino y criterio, seguido del resultado. Las conexiones siguen disponibles para C++ y el esquema. Caminos no aparece en el menú; /caminos, /caminos/ y /#caminos siguen abriendo /recorridos.

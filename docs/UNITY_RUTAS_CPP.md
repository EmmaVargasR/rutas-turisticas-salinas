# Rutas de C++ en el visor Unity

La página consulta `/api/ruta` y entrega la respuesta de C++ al visor. Unity conserva los lugares en su orden, las distancias y los tiempos de los tramos, y comienza la animación automáticamente. No ejecuta Dijkstra ni sustituye las medidas del planificador por las longitudes del dibujo.

El mapa se abre automáticamente al encontrar un recorrido. Si Unity sigue cargando, se conserva únicamente la última ruta solicitada. Cambiar origen, destino o criterio, actualizar el catálogo, iniciar otra búsqueda o recibir una ruta no encontrada limpia la representación anterior. Cerrar y reabrir el visor recupera la última ruta vigente. El visor se utiliza dentro de la página y se cierra con una ×.

## Qué puede representar

La escena contiene los IDs 2 (Plaza), 4 (Museo), 5 (Confites) y 6 (Minas), y trazados visuales entre esos lugares. Admite el sentido inverso cuando C++ lo autoriza. Un origen igual al destino muestra el lugar sin movimiento, con cero metros y minutos. Si falta un lugar o el trazado visual de un tramo, Unity rechaza la ruta completa y retira la línea y el visitante anteriores; la página conserva el resultado numérico y explica el motivo. No se inventan coordenadas para lugares nuevos.

Las medidas del catálogo y partes de los accesos siguen siendo aproximadas. La geometría cartográfica sirve para representar el paseo, no para medirlo ni confirmar el acceso real.

## Conexión y comprobaciones

`frontend/ruta-unity.js` conserva la última respuesta y su revisión. El visor avisa cuando están preparadas tanto la instancia WebAssembly como la escena. La plantilla recibe mensajes únicamente del anfitrión y del mismo origen, y llama a `RecorridoSalinas.CargarYReproducir` mediante `SendMessage`. Unity valida secuencia, medidas, totales, lugares y trazados antes de confirmar. `LimpiarDesdeWeb` detiene la reproducción y retira la representación anterior. El complemento `Assets/Plugins/WebGL/SalinasWeb.jslib` devuelve las confirmaciones a la plantilla y esta las remite a la página. Las confirmaciones antiguas no cambian el estado de una búsqueda nueva.

Referencia oficial: [interacción de Unity con JavaScript](https://docs.unity.com/en-us/engine/6000.5/manual/platform-specific/webgl/develop/interactingwithbrowserscripting/web-interacting-browser-js).

Pruebas automatizadas:

```powershell
node tests/ruta-unity.mjs
node tests/unity-template.mjs
node tests/api.mjs
node tests/diagrama.mjs
node unity/tools/verificar-exportacion.cjs
```

Las pruebas del transporte cubren carga en distinto orden, última ruta pendiente, limpieza, reapertura, origen de mensajes, revisión de respuestas y errores de carga. Las de la plantilla ejecutan el protocolo con una instancia Unity simulada; no equivalen a una comprobación visual de WebAssembly.

## Revisión visual pendiente

El control de Edge se detuvo durante esta etapa porque no pudo confirmar la URL actual con suficiente confianza para aplicar su política. No se continuó manejando el navegador. La carga del visor, texto y botones habían sido revisados en la etapa anterior, pero falta observar la conexión nueva de extremo a extremo desde el formulario.

Con `./iniciar.ps1` abierto, entrar en `http://127.0.0.1:8080/#planificador` y comprobar:

1. Parque central → Minas: 550 m y 16 min aproximados; animación por Museo y Confites, pausa, reanudación y reinicio.
2. Minas → Parque central, criterio tiempo: orden inverso y los mismos totales con el catálogo actual.
3. Minas → Minas: cero metros y minutos, sin desplazamiento.
4. Laguna → Laguna: resultado válido en C++, pero aviso de lugar sin representación en Unity y sin ruta anterior visible.
5. Laguna → Parque: sin ruta disponible, sin animación anterior.
6. Cambiar una selección durante la carga o durante el paseo: la ruta anterior desaparece; recalcular envía la nueva.
7. Cerrar y reabrir el mapa, y abrir otra pestaña: se transmite el último recorrido vigente.

No se modificaron los lugares, caminos ni medidas reales para realizar las consultas.

## Resultado de esta entrega

Exportación completada con Unity 6000.6.4f1: `Succeeded`, cero errores y cero avisos; informe UTC `2026-11-29T05:34:34.2223858Z`. Los cuatro archivos principales suman 7.084.361 bytes (6,76 MiB). Se verificaron sus formatos, compresión, el complemento de retorno y la igualdad de los archivos servidos por C++ con los originales. Se actualizó `build/salinas-unity-web.zip`.

Pasaron las cinco pruebas del transporte, las tres de la plantilla y las cinco del diagrama. La suite HTTP de C++ pasó al repetirla: la primera ejecución encontró un fallo al reemplazar un archivo temporal de sus datos ficticios, sin cambios en el motor C++ durante esta etapa. La revisión visual de la conexión sigue pendiente por la interrupción del control del navegador.

Para una primera prueba rápida desde la página, buscar **Museo Salinas Yuyay → Fábrica de Confites El Salinerito**: el catálogo actual devuelve 50 m y 2 min aproximados. La animación debe comenzar automáticamente y durar unos tres segundos; después se puede usar Reiniciar y Reproducir.

## Revisión posterior en navegador

Se buscó Museo → Confites desde el formulario de la web y se observó en Unity «Llegaste a Confites», 50 m, 2,0 min y 100 %. Al buscar Plaza → Minas, la web devolvió 550 m y 16 min y Unity confirmó la recepción, pero el lienzo conservaba la imagen anterior hasta hacer clic dentro del mapa. Tras interactuar mostró «Plaza central a Museo Yuyay», 11 m y 2 %: la ruta nueva estaba recibida, pero la ejecución se detenía al perder el foco.

Se detectó `runInBackground: 0` y se corrigió el exportador para activar `PlayerSettings.runInBackground`. La plantilla ahora recupera el foco del canvas al recibir una ruta, con `preventScroll`. La prueba de la plantilla comprueba esa recuperación. Referencia: [ejecución Web al perder foco](https://docs.unity3d.com/cn/2023.2/Manual/webgl-performance.html).

Después de regenerar la exportación se recargó la web y se buscó Plaza → Minas desde el formulario. Sin tocar el canvas, Unity inició y completó el recorrido: «Llegaste a Minas de Sal», 550 m, 16,0 min y 100 %. Al reproducirlo de nuevo se observaron 10 m, 0,2 min y 1 % en Plaza → Museo; después 395 m, 11,0 min y 69 % en Confites → Minas, y finalmente la llegada al 100 %. Queda comprobado el flujo formulario → C++ → Unity, el arranque automático y el avance entre tramos en el navegador integrado de ChatGPT. Esta revisión no cubre todavía móviles ni toda la lista de casos adicionales anterior.

Exportación corregida: `Succeeded`, cero errores y avisos, informe UTC `2026-11-29T20:36:00.2233917Z`.

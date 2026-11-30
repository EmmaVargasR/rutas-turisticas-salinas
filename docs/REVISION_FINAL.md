# Revisión final técnica

Estado actualizado el 30 de noviembre de 2026. Versión académica local con medidas aproximadas, sin comprobación de campo de los recorridos.

## Comprobaciones de la versión actual

| Área | Resultado |
|---|---|
| Navegación | Cinco páginas en el menú; enlaces antiguos /caminos y /#caminos abren Recorridos. Las 4 pruebas de paginas.mjs pasan. |
| Catálogo | Seis atractivos con fotografías ampliables, buscador y numeración del 1 al 6; sin edición ni registro visibles. |
| Planificador | Parque → Minas y regreso: 550 m y 16 min aproximados. Origen igual a destino: cero metros/minutos. Destino sin conexión: ruta no encontrada. |
| API | tests/api.mjs aprobado el 30 de noviembre; usa un servidor y archivos de prueba separados del mapa del pueblo. |
| Esquema | Las 5 pruebas de diagrama.mjs pasan; ampliación y restablecimiento de vista comprobados en navegador. |
| Comunicación con Unity | Las 5 pruebas de ruta-unity.mjs y las 3 de unity-template.mjs pasan. |
| Exportación Unity | Regenerada el 30 de noviembre a las 22:06:01 UTC: Succeeded, 0 errores, 0 avisos; archivos Web verificados. |
| Componentes de Unity | link.xml conserva los tipos usados por CreatePrimitive. Carga y llegada Parque → Minas al 100 % sin errores de consola en una pestaña nueva. |
| Presentación adaptable | Páginas web revisadas a 1440 × 900 y 390 × 844, sin desbordamiento horizontal. No equivale a una prueba en un teléfono físico. |
| Arranque local | iniciar.ps1 arrancó el servidor y recuperó el mapa de trabajo el 30 de noviembre; página, CSS, imagen, API y exportación responden correctamente. |
| Pruebas C++ previas | Las suites de estructuras, grafo, rutas y persistencia pasaron en la revisión anterior. Su implementación no cambió durante los ajustes de presentación. |

Las pruebas de Dijkstra incluyen grafos ficticios con alternativas de distancia y tiempo y comparación por enumeración exhaustiva. Esos datos no representan rutas reales del pueblo.

## Datos y alcance

- Seis lugares y tres conexiones en el mapa inicial y el mapa de trabajo.
- Circuito central: Parque → Museo → Confites → Minas, con tramos de 250 m / 6 min, 50 m / 2 min y 250 m / 8 min.
- Laguna de los Sueños y Mirador El Gavilán sin conexiones registradas ni representación de rutas en Unity. Se mantienen como atractivos del catálogo para una futura ampliación.
- Las medidas, alturas y algunos accesos son aproximados. La animación es acelerada y no incluye visitas.
- La aplicación se ejecuta en el equipo local. GitHub conserva fuentes y documentación; el mapa exportado y el ZIP están en build y se transportan aparte o se regeneran.
- La exposición está preparada en [ENTREGA.md](ENTREGA.md). La prueba en el equipo de entrega debe hacerse antes de presentar.

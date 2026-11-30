# Exploración de Salinas en Unity

## Cómo usarla

1. Abrir `unity/SalinasRecorrido` en Unity y la escena `Assets/Scenes/RecorridoSalinas.unity`.
2. Pulsar Play y abrir la pestaña Game.
3. Arrastrar sobre el mapa con el botón izquierdo para desplazarlo. Girar la rueda para acercar o alejar alrededor del puntero.
4. Pulsar la etiqueta de un lugar o su nombre en el panel del recorrido. También se puede pulsar cerca de su punto en el mapa.
5. Consultar la ficha, usar **Acercar este lugar**, cambiar entre los cuatro lugares desde sus botones o cerrar con **×**.
6. Usar **Vista general** para recuperar el encuadre y cerrar la ficha. **Vista desde arriba / Vista inclinada** cambia la orientación.

La cámara conserva el desplazamiento y el zoom entre fotogramas. Sus límites evitan desplazar el centro fuera de la zona cartografiada. Arrastrar no selecciona un lugar; los controles y la ficha no desplazan el mapa.

## Información mostrada

Se incluyen Plaza central, Museo Salinas Yuyay, Fábrica de Confites El Salinerito y Minas de Sal / Vertientes de Agua Sal. Las descripciones resumen los datos locales del proyecto y las referencias de la plaza facilitadas por la usuaria. No se añaden horarios, precios ni accesos confirmados que no tengamos.

Los valores de llegada proceden del JSON de ejemplo: plaza → museo, 250 m / 6 min; museo → confites, 50 m / 2 min; confites → minas, 250 m / 8 min. Son aproximados. No se recalculan midiendo las mallas de Unity.

## Implementación

`VistaRecorridoSalinas.Interaccion.cs` concentra los controles y las fichas. Emplea eventos de IMGUI, sin requerir cambios al sistema de entrada configurado. Los puntos y calles siguen usando la cartografía local. La animación, los datos de C++ y el planificador web conservan su funcionamiento independiente.

Esta etapa funciona en el editor. La exportación Web y la conexión en vivo con C++ siguen pendientes.

## Comprobaciones realizadas el 27 de noviembre de 2026

- Selección de los cuatro lugares desde etiquetas y botones de ficha; selección desde la lista del recorrido.
- Acercamiento a plaza, museo y minas; zoom alrededor del puntero y desplazamiento con arrastre.
- Cierre de ficha, recuperación de vista general y cambio entre vista inclinada y superior.
- Reproducción con ficha abierta y cambio de vista durante la animación: llegada a las minas al 100 %, con 550 m y 16 min aproximados. Captura: [llegada](unity-exploracion-llegada.jpg).
- Validador local de cartografía: marcadores, escala, seis trazados y mallas válidos.
- Ajuste final de texto comprobado en ventana amplia y reducida; el contenido dispone de desplazamiento si excede el espacio disponible.

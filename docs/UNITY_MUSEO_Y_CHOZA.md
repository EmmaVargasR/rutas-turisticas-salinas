# Museo Salinas Yuyay y choza de elaboración de sal

> Actualización del 28 de noviembre: para despejar las calles se compactó y retiró el conjunto, se orientó la entrada al norte y se ajustó su cámara. La choza sigue a la izquierda al mirar de frente. Los detalles de distribución y las capturas anteriores de este documento corresponden a la etapa previa. Ver [recorridos por las calles](UNITY_RECORRIDOS_CALLES.md).

Interpretación de las tres fotografías aportadas por la usuaria. La usuaria confirmó que la choza queda a la izquierda mirando de frente a la entrada principal del museo.

## Elementos representados

- Edificio de dos plantas, fachada gris clara, tres conjuntos de ventanas altas de madera y puerta central.
- Tejado rojo a cuatro aguas, claraboyas y conducto oscuro.
- Ala izquierda elevada con planta baja abierta y galería cubierta con baranda a la derecha.
- Rótulo Salinas Yuyay y jardineras junto a la entrada.
- Choza de paredes oscuras, cubierta de paja redondeada con hebras y flecos, entrada abierta, rótulo de elaboración de sal y dos bancas.
- Patio adoquinado que relaciona el museo y la choza.

La posición del museo conserva su marcador cartográfico. Las proporciones, la orientación del edificio, la distancia a la choza y los detalles menores son ilustrativos; no se dispone de un levantamiento medido. La ubicación de la choza a la izquierda sí está confirmada por la usuaria. No se reconstruyó su interior ni se añadieron equipos de producción no visibles en las fotos.

Las fotos se usaron como referencia de modelado; no se recortaron ni se importaron como texturas. El código está en `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Museo.cs`.

## Cartografía

Se reservó el espacio del modelo para evitar que se dibujen encima las cubiertas genéricas OSM. La base ahora contiene 161 huellas genéricas; el GeoJSON original se conserva. La regeneración confirmó que puntos turísticos, seis trazados, calles, senderos, agua y riberas coinciden exactamente con la versión anterior.

## Cómo revisar

En Play, seleccionar **Museo Yuyay** y pulsar **Acercar este lugar**. La vista cercana oculta la etiqueta central y la línea global del recorrido. La rueda permite acercar y el arrastre desplaza la cámara. **Vista general** recupera el mapa completo.

## Verificación final: 28 de noviembre de 2026

Se ejecutó la escena en Unity 6000.6.4f1. Se revisaron la selección del museo, el acercamiento con la rueda y las vistas inclinada y superior. Se ajustaron el tamaño de los rótulos, la altura de la choza y el ángulo de cámara para ver la fachada. El techo de paja queda cerrado en su parte superior y no se superpone con la galería izquierda.

La ficha incorpora la información confirmada sobre la choza. La animación completó la llegada a las minas con 550 m / 16 min aproximados / 100 %, también al explorar el museo durante el recorrido. La revisión del registro no mostró errores de compilación ni excepciones de referencias, índices o mallas en esta prueba. El validador cartográfico comprobó que el museo no queda atravesado por cubiertas genéricas.

Capturas reales: [museo y choza](unity-museo-y-choza.jpg) y [vista superior](unity-museo-y-choza-superior.jpg).

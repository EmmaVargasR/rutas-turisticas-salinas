# Recorridos por las calles: 28 de noviembre de 2026

La usuaria observó que el visitante atravesaba casas. Se encontraron segmentos de la referencia OSM que desviaban Los Panzaleos y el camino a las minas hasta un nodo junto a la plaza y regresaban al sur, cruzando varias huellas de edificios. La consulta de la vía pública 98683053 y del historial del nodo 1351891455 confirmó que esas coordenadas también están en la fuente; no se atribuye el problema a una modificación reciente ni se consideran correctas por ese motivo.

El archivo fuente `salinas-osm.geojson` se conserva intacto. `unity/tools/red-visual-salinas.cjs` crea una copia para Unity, omite el desvío en esas dos vías y une los extremos próximos del sector sur. Proyecta el inicio del acceso a las minas sobre ese segmento, compartiendo el mismo punto. **Este empalme es una reconstrucción visual aproximada y necesita comprobación local; no se ha medido un camino real.** Los identificadores de las vías, el punto omitido y el empalme propuesto quedan guardados en `ajustesVisuales` del recurso generado. No se publicó ningún cambio en OpenStreetMap.

La red visual ahora divide las calles en sus intersecciones geométricas. Los marcadores se conectan a la componente principal, evitando engancharse a pequeños segmentos aislados. Los accesos finales se dibujan con un tono distinto y se guardan como aproximados. El visitante y la línea usan exactamente la misma secuencia de puntos; no se suavizan las esquinas recortando por los edificios. Los cruces peatonales y permisos de acceso siguen sujetos a comprobación local.

## Modelos junto al recorrido

El museo estaba extendido sobre la calle: su volumen se hizo más compacto en planta (escala horizontal 0,48; vertical 0,80), se retiró 0,35 unidades hacia el oeste respecto al marcador y se orientó con la entrada al norte. La choza permanece a la izquierda al mirar la fachada. La cámara de detalle mira desde el norte para mostrar esa fachada. El marcador turístico mantiene sus coordenadas originales; la disposición de los volúmenes sigue siendo ilustrativa.

Confites ya está representado por una huella cartográfica con fachadas y tejado. Se dejó de generar el bloque adicional que invadía la esquina. Su punto y ficha siguen disponibles. Se ajustaron las reservas del relieve al museo y a Confites.

## Comprobaciones

Desde la raíz del proyecto:

```
node unity/tools/generar-cartografia.cjs
node unity/tools/verificar-cartografia.cjs
node unity/tools/verificar-viviendas.cjs
node unity/tools/verificar-recorridos.cjs
```

Los validadores pasaron: 161 huellas conservadas, seis rutas, ningún cruce entre sus segmentos y los muros de viviendas o los volúmenes principales del museo, choza y fachadas de la plaza. Se comprobaron además 17.494 posiciones del recorrido y que los tramos intermedios se apoyen en las calles o senderos dibujados. Los extremos son los accesos aproximados a los marcadores. La prueba comprueba la geometría del escenario, no que el paso exista o esté abierto en la realidad.

En Unity 6000.6.4f1 se inspeccionó el recorrido desde arriba con zoom y se ejecutó hasta la llegada: **550 m, 16 min aproximados, 100 %**. Se conservan las estimaciones anteriores del JSON de ejemplo; no se recalcularon sobre estas calles. Los datos y el cálculo de rutas C++ permanecen iguales.

Captura: [recorrido corregido y llegada](unity-recorrido-calles-corregidas.jpg).

Después del ajuste de cámara se volvió a abrir la escena y se comprobó **Museo Yuyay → Acercar este lugar**: se ven la fachada y la choza a su izquierda, con la calle libre en el frente. Captura: [museo con acceso despejado](unity-museo-acceso-despejado.jpg). La revisión del registro del proyecto no mostró errores de C#, shaders ni excepciones durante estas comprobaciones. Se dejó abierta **Ver farallones**.

Fuentes de contraste: [vía Los Panzaleos](https://www.openstreetmap.org/way/98683053), [historial del nodo](https://www.openstreetmap.org/node/1351891455/history).

## Revisión cercana del acceso a las minas

Se detectó que el conector recto final atravesaba una de las pozas modeladas, aunque no cruzaba viviendas. Se sustituyó por un acceso poligonal que entra por el costado oriental y sigue la roca seca hasta el marcador. El mismo acceso se guarda en `accesos`, se dibuja y se incorpora a las tres rutas que llegan a las minas. El punto geográfico, el empalme junto al museo y las distancias y tiempos de C++ se conservan.

La ficha **Minas de Sal → Revisar acceso** acerca las pozas y muestra la línea incluso en esa vista de detalle. **Ocultar acceso** recupera su presentación sin la línea. Con la rueda se puede alejar para revisar el cruce del río y, con la vista superior, la distribución del tramo.

`node unity/tools/verificar-acceso-minas.cjs` lee las posiciones y radios de las seis pozas del modelo y comprueba el recorrido contra elipses conservadoras que incluyen el agua y margen para el visitante. La prueba detectó el cruce en el acceso anterior y pasó tras corregirlo. El validador de recorridos también pasó con 17.815 muestras: cada posición está sobre una calle, sendero o acceso declarado y no cruza los edificios comprobados.

**Pendiente de confirmación de la usuaria:** referencias de la bajada desde el museo, lugar exacto del cruce del río y entrada real a las minas. La corrección evita el agua de la maqueta; no confirma un sendero real ni justifica desplazar el empalme cartográfico. El acceso final continúa marcado como aproximado.

Se comprobó en Unity la vista inclinada y superior con **Revisar acceso** activado y se ejecutó la llegada al 100 %. La línea entra por el costado de las pozas y el visitante termina sobre roca seca. También se inspeccionaron de cerca el empalme junto al museo y el cruce del río; su ubicación se conserva como provisional, a la espera de las referencias locales solicitadas.

Capturas de esta revisión: [acceso sobre roca seca](unity-minas-acceso-roca-seca.jpg), [vista superior](unity-minas-acceso-superior-revisado.jpg), [llegada](unity-minas-llegada-roca-seca.jpg), [empalme pendiente](unity-minas-empalme-pendiente.jpg), [cruce del río pendiente](unity-minas-cruce-rio-pendiente.jpg). No se detectaron errores de compilación ni excepciones en la revisión del registro del proyecto.

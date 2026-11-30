# Base cartográfica incorporada a Unity

> Actualización del 28 de noviembre: se corrigieron dos segmentos visuales que cruzaban viviendas, se dividieron las intersecciones para la animación y se ajustaron los modelos que invadían el paso. La copia GeoJSON se conserva intacta. El empalme propuesto sigue pendiente de confirmación local. Ver [recorridos por las calles](UNITY_RECORRIDOS_CALLES.md). El relieve añadido es artístico, sin elevaciones medidas.

27 de noviembre de 2026. Se sustituyó la distribución provisional de cuatro manzanas iguales por la cartografía aprobada en la vista superior. El origen es el marcador confirmado de la plaza (-1.404804, -79.0188418); X apunta al este y Z al norte. La conversión local emplea 0,04 unidades por metro y la corrección coseno de latitud para longitudes. El mapa es plano; no representa elevaciones reales.

## Fuentes y alcance

La base guardada de OpenStreetMap se recorta al mismo encuadre de revisión. Se incorporan 51 vías visibles, 3 cauces y 161 huellas de edificios. Las huellas que se solapan con los sectores detallados de la plaza y el museo se omiten para conservar los modelos hechos con fotos. Las alturas y los anchos de las calles y cauces son ilustrativos.

La plaza y las minas utilizan los marcadores Google Maps aportados por el usuario. La iglesia usa el nodo OSM 1351891342; Confites, el nodo OSM 1884462426. Salinas Yuyay se localizó en el resultado Google Maps https://www.google.com/maps/place/Salinas+Yuyay/data=!4m7!3m6!1s0x91d369deb4f9616b:0x2c272a051bc2ac82!8m2!3d-1.4065336!4d-79.0192235!16s%2Fg%2F11y1yxf3m6 : coordenadas -1.4065336, -79.0192235. El resultado separado Museo de salinas de Guaranda no se usó como sustituto de Salinas Yuyay.

Las fuentes cartográficas y su atribución se documentan en REFERENCIAS_GOOGLE_MAPS.md. © OpenStreetMap y colaboradores, https://www.openstreetmap.org/copyright . Los detalles arquitectónicos y las minas conservan una representación de maqueta, no una reconstrucción medida.

## Generación y uso

Desde la raíz: `node unity/tools/generar-cartografia.cjs`. El generador usa los GeoJSON locales, valida la escala plaza–minas (~343 m en línea recta), recorta vías y cauces y triangula las cubiertas. Produce Assets/Resources/cartografia-salinas.json, incluido en Unity y disponible sin conexión.

El mapa carga este recurso en Start. Las fachadas se ajustan al tamaño del nuevo plano. Las calles regulares y el puente inventado de la versión anterior dejan de generarse. Vista desde arriba permite comparar la disposición; Vista inclinada recupera la maqueta. Acercar plaza mantiene el detalle del parque.

## Recorrido

La línea animada usa trazados visuales sobre la red OSM y conectores aproximados entre los puntos turísticos y esa red. Es una referencia ilustrativa, no una validación de acceso peatonal, permisos, pasos sobre agua ni puentes actuales. Los trazados se generan durante la preparación del recurso y no reemplazan el grafo turístico ni Dijkstra en C++.

No se cambiaron los archivos de datos C++ ni el JSON de la muestra. Los 550 m y 16 min siguen siendo estimaciones de la muestra anterior; no son distancias recalculadas sobre la cartografía. La separación en línea recta no debe confundirse con un recorrido a pie.

El generador proyecta cada marcador al segmento de calle más cercano e inserta ese punto en la red antes de preparar los trazados visuales. El conector final hacia el marcador de las minas mide aproximadamente 60 m en esta referencia y todavía necesita comprobación local; no se considera un sendero confirmado. Los anchos se enfatizan para la lectura y se aplica suavizado de bordes en la presentación.

## Comprobaciones automáticas

La corrección de la iglesia reserva el espacio ocupado por las fachadas detalladas comparándolo con los límites completos de cada huella genérica, además del radio del parque. El criterio anterior miraba únicamente el centro de cada edificio y dejaba aparecer la iglesia OSM y construcciones superpuestas. Se omiten siete huellas genéricas adicionales en este sector, sin cambiar el GeoJSON de origen. Las casas modeladas se separan de la iglesia para evitar que sus aleros se crucen. Se conserva la coordenada de la iglesia.

El validador incluye una comprobación de que ninguna cubierta genérica atraviese la nave de la iglesia. Después de regenerar se comprobó que los puntos, seis rutas, calles, senderos, agua y riberas coinciden exactamente con la versión anterior.

`node unity/tools/verificar-cartografia.cjs` comprueba los dos marcadores contra el archivo de puntos confirmados, la conversión de escala, los extremos de los seis trazados visuales y la validez de vértices e índices de las mallas. La comprobación pasó después de regenerar el recurso. No se modificaron los datos C++ ni el JSON de muestra.

En la vista cercana de la plaza se oculta la línea global de animación para poder inspeccionar el pavimento y las fachadas. Al reproducir se recupera la cámara general y la línea. Se mantiene el norte hacia arriba en la cámara superior.

## Verificación en el editor

La escena compiló y se ejecutó en Unity 6000.6.4f1. Se revisaron la vista inclinada, el cambio a vista superior y el acercamiento de la plaza. El pavimento ya no queda cubierto por las calles y la línea de animación se oculta al inspeccionar el detalle. Reproducir desde el acercamiento recuperó la vista general; se observó el avance a 350 m / 9,6 min y la llegada con 550 m / 16 min / 100 %. La vista superior quedó abierta para revisión del usuario.

Capturas reales: [unity-mapa-cartografico.jpg](unity-mapa-cartografico.jpg) y [unity-plaza-georreferenciada.jpg](unity-plaza-georreferenciada.jpg). La prueba automática de cartografía pasó y la revisión del registro no mostró errores de compilación ni excepciones de referencia, índices o carga del recurso durante esta comprobación.

Tras corregir el solapamiento se volvió a ejecutar la escena y se inspeccionó la iglesia con **Acercar plaza** y con la rueda del ratón. El frontispicio y los aleros laterales se ven separados de las fachadas vecinas. Captura actualizada: [iglesia despejada](unity-plaza-iglesia-despejada.jpg).

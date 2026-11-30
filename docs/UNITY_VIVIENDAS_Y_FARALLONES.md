# Viviendas y farallones de Salinas

Interpretación visual de las cuatro fotografías aportadas por la usuaria: plaza e iglesia, fachadas con balcones, panorámica del pueblo y peñones rocosos detrás del centro.

## Viviendas

Las 161 huellas cartográficas conservan sus vértices y posiciones. Se corrigió la orientación de las paredes: las caras anteriores miraban hacia dentro y desaparecían desde el exterior, haciendo que los techos parecieran flotar.

La nueva representación incorpora siete acabados de fachada, zócalos, cornisas, puertas, ventanas con marcos y parteluces, balcones en algunas viviendas y tres tipos de cubierta: tejado rojizo, zinc gris y terraza. Se generaron 2.087 ventanas y 17 balcones. Las cubiertas inclinadas se adaptan a las huellas, incluso cuando son cóncavas.

Las plantas etiquetadas en la fuente OSM se respetan hasta tres niveles. Donde faltan datos, la altura, los materiales, el frente de entrada y los detalles se eligen de forma ilustrativa y reproducible. Las fotos guían el carácter del conjunto; no se pretende identificar el acabado real de cada vivienda individual.

La iglesia y las fachadas detalladas de la plaza, el museo y la choza, y las minas mantienen sus modelos propios. Confites conserva su representación de referencia hasta disponer de fotos específicas.

## Farallones y vegetación

Se incorporó un farallón de roca con estrías verticales, cima cubierta de vegetación, un peñón secundario con laderas y una cruz inspirada en las fotografías, y una loma occidental. Los árboles mezclan copas de distintas formas y coníferas.

El relieve se sitúa en el sector de fondo al norte de la iglesia, dejando libres las vías guardadas. Su contorno, altura y posición precisa son una composición ilustrativa; no se dispone de un modelo de elevación medido. No se han levantado las calles, el río ni los edificios sobre una topografía inventada.

La roca y el suelo utilizan un material procedural con variaciones de grano y vetas en coordenadas del mundo. No se han recortado las fotografías ni se han usado como texturas. El shader está guardado en Resources para que pueda incluirse al exportar el proyecto.

## Controles

**Ver farallones** encuadra el centro y los peñones; en ventana estrecha aparece como **Peñones**. Se conservan el zoom y el arrastre. **Vista general** recupera el mapa y **Acercar plaza** mantiene la inspección del parque. Las fichas de los lugares siguen disponibles.

## Archivos y comprobaciones

- `unity/tools/viviendas-salinas.cjs`: geometría de fachadas y tejados, usada por el generador cartográfico.
- `unity/tools/verificar-viviendas.cjs`: compara las 161 huellas con su fuente y detecta paredes o cubiertas invertidas con una vivienda de prueba.
- `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Paisaje.cs`: farallones, laderas, vegetación y vista de paisaje.

La regeneración comprobó que puntos turísticos, seis trazados, calles, senderos, agua y riberas coinciden exactamente con la versión anterior. Pasaron los validadores de cartografía y viviendas. Los edificios genéricos siguen excluidos de los sectores de la iglesia y del museo para evitar superposiciones.

## Revisión en Unity: 28 de noviembre de 2026

Se ejecutó la escena en Unity 6000.6.4f1 y se inspeccionaron el mapa general, el encuadre de los farallones y las viviendas con zoom. El botón de paisaje funciona también como **Peñones** en ventana estrecha. La vista 3D queda debajo de los controles para evitar que tapen las cimas.

La animación completó el recorrido con 550 m / 16 min aproximados / 100 % al alternar las vistas. La revisión del registro no mostró errores de C#, shader ni excepciones de referencias, índices o mallas durante esta prueba.

Capturas reales: [farallones y centro](unity-farallones-y-viviendas.jpg) y [viviendas renovadas](unity-viviendas-renovadas.jpg).

## Ampliación del relieve y bosque: 28 de noviembre de 2026

Las dos nuevas fotografías de la iglesia guían un bosque más denso, con árboles altos de copas separadas inspirados en eucaliptos. Se añadieron zonas de arbolado detrás de la iglesia, en ambos extremos de los farallones y sobre las lomas de fondo. La distribución es reproducible y descarta los candidatos cercanos a caminos y edificios.

`VistaRecorridoSalinas.Relieve.cs` incorpora laderas continuas en las zonas verdes y una cadena de lomas al norte. Las alturas disminuyen cerca de las calles, senderos, río, viviendas, lugares turísticos y trazados de la animación para conservar su espacio. El encuadre **Ver farallones** se amplió para incluir el nuevo fondo. Las mallas se dividen en lotes de hasta 60.000 vértices.

El relieve sigue siendo una interpretación de las fotografías, sin datos de elevación medidos. No se modificaron las coordenadas cartográficas ni las distancias y tiempos de la ruta.

Los scripts actualizados compilaron sin errores con el compilador C# y las referencias de la instalación Unity 6000.6.4f1, usando una salida temporal separada de las bibliotecas del editor. Esto comprueba la compilación del código, no su presentación ni su rendimiento en ejecución.

La revisión visual anterior y sus capturas corresponden a la versión previa a esta ampliación. Falta comprobar este nuevo relieve en ejecución: el control de la ventana de Unity devolvió `failed to activate captured window`. Para revisarlo, detener y volver a iniciar **Play**, pulsar **Ver farallones** y acercar la iglesia con la rueda; comprobar también **Vista general** y el recorrido completo.

### Revisión posterior completada

Tras reiniciar Play, se pudo activar Unity y revisar las laderas y el arbolado: el escenario genera 363 árboles y se inspeccionó con **Ver farallones** en la ventana ampliada. Se ven las lomas continuas del fondo, la vegetación al pie de la roca y los árboles altos detrás de la iglesia. Captura actual: [laderas y bosque revisados](unity-laderas-y-bosque-revisados.jpg). La incidencia de activación anterior quedó superada. También se corrigieron los pasos del visitante descritos en [recorridos por las calles](UNITY_RECORRIDOS_CALLES.md).

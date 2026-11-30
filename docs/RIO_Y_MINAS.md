# Río y minas de sal en el croquis

Se utiliza el folleto aportado por el usuario, con el parque marcado en morado y la iglesia en rojo. El río sigue una interpretación del borde izquierdo y de la parte inferior del pueblo. Las minas se trasladan desde la derecha de la escena a la parte inferior izquierda, al otro lado del río respecto del parque.

## Presentación

- Cauce curvo con agua azul verdosa, orillas y rocas.
- Puente ilustrativo en el cruce inferior representado en el croquis. Su material y medidas son una elección de maqueta.
- Sendero hacia las minas y terreno ampliado.
- Se conserva el modelo de terrazas y poza de las minas; su reconstrucción detallada requiere otra revisión con fotos.
- Cámara general ampliada para incluir el río y las minas. El acercamiento de la plaza mantiene su cámara anterior.

## Animación

El último tramo utiliza puntos intermedios para pasar por el puente y llegar a la nueva entrada de las minas. La línea y el visitante usan el mismo trazado. La interpolación recorre la longitud de la polilínea de forma proporcional al tiempo del tramo; las unidades de la maqueta no se interpretan como metros.

Los datos del grafo C++, la muestra JSON y sus totales (550 m y 16 min aproximados) no cambian. El trazado es visual, no una comprobación de los senderos actuales ni de sus distancias reales. Museo y Confites mantienen posiciones provisionales. «Parte inferior» se refiere al dibujo, sin asignar el norte al croquis.

## Archivos

- `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Rio.cs`: río, orillas, puente, sendero y modelo de minas.
- `unity/SalinasRecorrido/Assets/Scripts/TrazadoCroquisSalinas.cs`: entrada de minas y puntos del acceso, compartidos por la línea y el movimiento.
- `unity/SalinasRecorrido/Assets/Scripts/RecorridoSalinas.cs`: usa el nuevo trazado visual para la animación.

## Verificación en Unity

Scripts compilados correctamente en Unity 6000.6.4f1. Se revisó la vista general ampliada: cauce completo, puente y minas visibles, con etiquetas sin superposición entre Museo y Confites. Se reprodujo la muestra; se observó al visitante en la ribera de las minas después del puente y llegó a la nueva entrada con 550 m, 16 min y 100 %. No aparecieron errores de compilación ni excepciones de referencia o de índices en la comprobación del registro. Se confirmó que los archivos de datos y la muestra JSON no tienen cambios.

Captura real del editor: [unity-rio-minas.jpg](unity-rio-minas.jpg).

## Corrección: cuatro cuadras y minas alejadas de la ribera

A partir de la corrección del usuario, se sustituyó la separación demasiado corta por cuatro manzanas consecutivas entre el parque y el sector del río. Tienen calles transversales, vías laterales y volúmenes provisionales, con números 1–4 para revisar el trazado. Estos números son ayudas visuales y no pertenecen a la leyenda del folleto ni al catálogo C++.

Tras el cruce del río se dejó un tramo abierto más largo hasta las minas. Su entrada queda 6,5 unidades de maqueta más allá del eje del río en el sector del puente; no se convierte esa cifra a metros. Las minas conservan el modelo simplificado anterior. El puente y el último tramo animado se alinearon con el nuevo eje de las calles. La cámara general y el terreno se ampliaron para incluir el conjunto.

La interpretación representa la separación de cuatro cuadras indicada por el usuario, sin afirmar que el tamaño de las manzanas, las fachadas provisionales o el sendero sean un levantamiento exacto. El grafo y los 550 m / 16 min aproximados de la muestra no se modifican; deben contrastarse localmente antes de presentarlos como medidas reales.

### Verificación de la corrección

La escena compiló y se abrió en Unity 6000.6.4f1. Se comprobaron visualmente cuatro manzanas numeradas, calles transversales y laterales, puente alineado y terreno abierto entre el río y las minas. La muestra animada llegó a la nueva entrada y terminó con 550 m, 16 min y 100 %. Se revisó el registro sin errores de compilación ni excepciones de referencia, índices o argumentos en la comprobación. Los datos y el JSON de muestra permanecen sin cambios. Se escalonaron las etiquetas de Museo y Confites para que no se superpongan en el encuadre ampliado.

Captura de esta revisión: [unity-cuatro-cuadras-minas.jpg](unity-cuatro-cuadras-minas.jpg). Sustituye la distribución demasiado compacta mostrada en la captura anterior.

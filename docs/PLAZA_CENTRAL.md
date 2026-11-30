# Revisión de la plaza central

24 de noviembre de 2026. Alcance: solo la plaza central de la maqueta Unity.

## Referencias

Tres fotografías aportadas por el usuario: vista de la iglesia y el pavimento; vista de la plaza con bancas, farolas y escenario; vista de las letras SALINAS. El usuario confirmó expresamente que no existe una fuente en la plaza.

## Modelo

Se retiró la fuente y la base circular. Se incorporaron una plataforma rectangular, juntas del adoquinado y franjas diagonales rojizas, tres bancas oscuras, dos farolas curvas, un escenario con cubierta curva y letras SALINAS de colores. Las letras son una simplificación cromática: no reproducen los collages de la fotografía.

Las proporciones y la distribución son ilustrativas y requieren revisión del usuario; no se han medido sobre un plano. Se añadieron la iglesia, una interpretación del edificio parroquial con balcones y dos fachadas de colores, basadas en las fotos aportadas. La iglesia utiliza la apariencia clara de la tercera foto; la primera muestra una coloración diferente. No se conoce la fecha exacta de cada imagen. Los demás puntos del recorrido conservan sus modelos anteriores.

Con la animación detenida, **Acercar plaza** permite inspeccionar el modelo y **Ver recorrido** restaura la cámara general. Al reproducir se recupera la vista general para seguir al visitante.

## Archivos

- `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Plaza.cs`: geometría de la plaza.
- `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Fachadas.cs`: iglesia, ventanas, balcones, fachadas y acera.
- `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.cs`: llamada al modelo, cámara y botón de acercamiento.

Los datos C++, las conexiones y las estimaciones de distancia y tiempo no cambian.

## Comprobación en Unity

Se verificaron visualmente el acercamiento, el regreso con Ver recorrido y la reproducción desde la vista cercana, que recupera automáticamente la cámara general. El pavimento, las bancas, las farolas, la cubierta curva y las letras son visibles en el acercamiento. La fuente fue retirada.

Captura real del editor: [unity-plaza-central.jpg](unity-plaza-central.jpg). El editor muestra un error de conexión de Unity Connect (intercambio de token); no impidió visualizar ni reproducir esta escena. No se modificaron credenciales ni ajustes de cuenta.

### Verificación de las fachadas

Compilación de los scripts completada en Unity 6000.6.4f1. Se revisó la nueva geometría en la vista general y en Acercar plaza. Durante la revisión se bajó la cubierta de la iglesia para dejar visible el remate del frontispicio. El encuadre cercano incluye la plaza y el frente de edificios, con la iglesia y los balcones visibles. No se repitieron las pruebas del algoritmo C++ porque esta modificación solo afecta a la presentación.

Captura posterior: [unity-plaza-iglesia-fachadas.jpg](unity-plaza-iglesia-fachadas.jpg). La captura anterior conserva la plaza antes de incorporar sus fachadas. Los colores y proporciones siguen sujetos a revisión local.

## Distribución según el croquis marcado

Se usaron las marcas del usuario: parque morado e iglesia roja. El conjunto del parque gira 30 grados respecto al encuadre anterior para interpretar el eje oblicuo del croquis. Ese ángulo es una elección visual, no una medición geográfica. Con el parque en el centro de referencia, la iglesia queda detrás y hacia la derecha en la imagen; las fachadas acompañan el mismo eje. Se añadieron calles perimetrales, aceras y dos salidas esquemáticas hacia las manzanas inferiores, ampliando la base del terreno para sostenerlas.

«Arriba» se refiere al dibujo, no al norte. La numeración de la leyenda del folleto no corresponde a los identificadores del sistema C++; el número 6 del folleto identifica una panadería. Las marcas del usuario son la referencia para el parque y la iglesia.

Este paso reorganiza solamente el sector confirmado. Las posiciones del museo, Confites y Minas, y las líneas de la animación, siguen siendo ilustrativas. No se han convertido las calles dibujadas en conexiones reales del grafo ni se recalcularon los 550 m / 16 min aproximados de la muestra.

### Verificación del sector reorganizado

Se compiló y abrió la escena en Unity 6000.6.4f1. Se revisaron la vista general y el acercamiento: iglesia detrás y a la derecha del centro del parque, conjunto girado y calles apoyadas sobre el terreno ampliado. Las bancas, farolas, escenario y letras acompañan el giro del parque. Captura: [unity-plaza-croquis.jpg](unity-plaza-croquis.jpg). La animación conserva su muestra y no se ha adaptado al nuevo trazado de calles.

Actualización posterior: el río y las minas ya se incorporaron según el croquis. El último tramo de animación utiliza un puente ilustrativo; ver [RIO_Y_MINAS.md](RIO_Y_MINAS.md). Las observaciones previas sobre Minas pendiente corresponden a etapas anteriores.

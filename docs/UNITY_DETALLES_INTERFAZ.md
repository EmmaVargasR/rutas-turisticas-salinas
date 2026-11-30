# Ajustes de interfaz de Unity

> Estado actual de los controles: se retiró **Vista 3D** por petición de la usuaria. **Desde arriba** ocupa todo el espacio de ese control y conserva el resaltado cuando está activo. **Vista inicial** vuelve al encuadre general en 3D. Las secciones siguientes también documentan etapas anteriores.

28 de noviembre de 2026.

- El encabezado conserva **SALINAS DE GUARANDA** y elimina «Caminos por descubrir».
- Se separan **Desde arriba** y **Vista 3D**, con un estilo oscuro para la vista activa. Se mantienen la zona explorada y el tamaño visible al cambiar de orientación. También están disponibles al inspeccionar la plaza.
- **Vista inicial** recupera la cámara 3D y el encuadre general. El texto corto evita el recorte observado con «Restablecer vista» en la ventana estrecha.
- Se simplifican los subtítulos para explicar lo que se puede explorar; las referencias cartográficas permanecen al pie. Se conservan las indicaciones de representación aproximada.
- La barra inferior usa los nombres cortos de los lugares y un mensaje de llegada más breve, para evitar que los nombres completos de la ruta queden recortados.
- La vista del mapa aprovecha más altura en ventanas estrechas y mantiene espacio para la barra de progreso.

Estos cambios afectan a la presentación y al control de la cámara; no modifican los modelos, la cartografía, los puntos turísticos ni los datos y cálculos de C++.

## Comprobación en Unity

Se compiló y abrió la escena en Unity 6000.6.4f1. Se revisó una ventana de 878 × 886 píxeles: el encabezado no incluye la frase retirada, los controles se leen completos y la vista del mapa tiene más altura. Se probaron la vista superior, el regreso a 3D desde el acercamiento de la plaza y el restablecimiento con **Vista inicial**.

La reproducción mostró nombres cortos como «Plaza central → Museo Yuyay» y completó el recorrido con «Llegaste a Minas de Sal.» y 100 %. El registro revisado no mostró errores de C#, shaders ni excepciones de referencias, argumentos o índices. Captura: [controles renovados](unity-interfaz-controles-renovados.jpg).

## Contorno del terreno

Se corrigió la repisa escalonada de los extremos: la base tenía un margen lateral de media unidad y no se prolongaba con el relieve hacia el norte. Ahora ambas superficies usan los límites de `LimitesTerreno`, incluida la extensión norte de seis unidades. El relieve se cierra verticalmente hasta la superficie de la base, sin superponerse con sus caras laterales. Se conserva la distribución y altura de montañas, caminos, edificios y pozas.

Se comprobó en Unity la vista 3D y superior: el contorno lateral es continuo y desaparece el escalón señalado. La escena compiló y la revisión del registro no mostró errores de C#, shaders ni las excepciones de referencias, argumentos o índices comprobadas. Captura: [borde continuo del terreno](unity-borde-terreno-continuo.jpg).

## Mapa más grande

La cámara utiliza el área disponible entre la fila de botones y las instrucciones de exploración, con márgenes pequeños a los lados. En ventanas horizontales reserva el espacio del panel de lugares. El encuadre inicial 3D se acerca de 9,8 a 8,5 unidades de semialtura y la referencia superior de 14,2 a 12,8; los encuadres de detalle conservan sus tamaños propios. La combinación amplía el pueblo en pantalla y reduce el espacio vacío. La rueda y **Vista inicial** siguen disponibles para explorar o recuperar el encuadre.

El centro de referencia de la cámara se desplaza ligeramente hacia el norte para incluir los farallones. Los cambios de orientación, el arrastre y los acercamientos a lugares usan el mismo centro, evitando desplazar las fichas o sus enfoques. No cambian las coordenadas de los lugares ni la geometría del mapa.

Se revisó en ventanas de 878 × 886 y 1494 × 886 píxeles, incluidos el panel lateral, el acercamiento al museo y **Vista inicial**. Los cuatro lugares permanecen visibles en la vista general, con los controles y la barra de progreso fuera del mapa. La revisión del registro no mostró errores de C#, shaders ni excepciones de referencias, argumentos o índices. Capturas: [mapa ampliado](unity-mapa-ampliado.jpg) y [ventana horizontal](unity-mapa-ampliado-horizontal.jpg).

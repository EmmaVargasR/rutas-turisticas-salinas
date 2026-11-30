# Minas de sal: interpretación de las fotografías

Se usaron como referencia las cuatro fotos aportadas por la usuaria: vista general de las pozas y la costra mineral, poza principal frente al pueblo, detalle del agua amarilla y plataforma rocosa con pozas pequeñas.

## Cambios

- Superficie baja e irregular, con variaciones de relieve y manchas ocres, grises y beige.
- Una poza principal y varias pequeñas con contornos distintos, bordes minerales y agua de tonos amarillos, oliva y marrón.
- Vetas oscuras entre las pozas y pajonal seco disperso en el perímetro.
- Sustitución de los escalones rectangulares y los montículos blancos de la maqueta anterior.

Las fotos se usaron para modelar formas y colores mediante mallas de Unity; no se recortaron ni se importaron como texturas. La composición de las seis pozas, las dimensiones y el relieve son ilustrativos: no constituyen un levantamiento del lugar ni una correspondencia medida de cada poza. Se conserva el marcador confirmado de las minas y no se inventan senderos o escaleras.

La cartografía, el río, la plaza y los datos del planificador C++ se mantienen. El detalle está en `unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Minas.cs`.

## Cómo revisar

Entrar en Play, pulsar **Minas de Sal** y luego **Acercar este lugar**. Usar la rueda para ver las orillas y arrastrar para recorrer la superficie. La vista superior permite revisar la distribución de las pozas.

En el acercamiento de las minas se ocultan la etiqueta central y la línea global del recorrido para dejar las pozas visibles. **Vista general** recupera la línea y el encuadre del mapa.

## Verificación en Unity

La escena se compiló y ejecutó en Unity 6000.6.4f1. Se comprobó la selección de las minas, el acercamiento, el cambio entre vista superior e inclinada y la recuperación de la vista general. El nuevo detalle queda separado del cauce y la llegada del visitante se sitúa en roca entre las pozas.

La animación completó la llegada con 550 m / 16 min aproximados / 100 %. La revisión del registro no mostró errores de compilación ni excepciones de mallas, índices o referencias durante esta prueba.

Capturas reales: [vista superior](unity-minas-pozas-superior.jpg) y [vista cercana inclinada](unity-minas-pozas-fotografias.jpg).

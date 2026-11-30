# Montañas y árboles alrededor de las minas

Ampliación del 28 de noviembre de 2026 a partir de las fotografías aportadas por la usuaria. Se incorporan un peñón al oeste, laderas al norte, una loma oriental y ondulaciones bajas al sur, junto con grupos dispersos de árboles altos y coníferas. En la cara sur del peñón se resaltan zonas de roca expuesta.

Las montañas forman parte de la malla continua del paisaje. Sus alturas disminuyen cerca de calles, senderos, río, edificios y trazados de la animación. Se conserva la reserva plana de las minas para no cubrir las pozas ni su entrada. Los árboles se colocan sobre la misma superficie del terreno y se descartan cerca de las áreas protegidas.

La distribución y las alturas son una interpretación visual, sin un levantamiento topográfico. El empalme, el cruce del río y el acceso real siguen pendientes de la confirmación local descrita en [recorridos por las calles](UNITY_RECORRIDOS_CALLES.md). Las coordenadas de los lugares, el trazado y los tiempos y distancias de C++ permanecen iguales.

Código del entorno: `VistaRecorridoSalinas.EntornoMinas.cs`, incorporado al generador de paisaje en ejecución. Reutiliza los materiales y el arbolado del resto de la escena y mantiene el límite de 60.000 vértices por malla.

Para inspeccionar el paisaje: seleccionar **Minas de Sal → Acercar este lugar**, elegir **Vista inclinada** si está activada la vista superior y alejar con la rueda. **Revisar acceso** permite mostrar la línea de llegada.

Las comprobaciones `verificar-recorridos.cjs` y `verificar-acceso-minas.cjs` pasaron después de la ampliación del código: las seis rutas no cruzan los edificios comprobados y las tres rutas hacia las minas evitan las seis pozas. Estas pruebas comprueban los trazados; la presentación del terreno se revisa en el editor.

## Revisión en Unity

Se ejecutó el paisaje en Unity 6000.6.4f1 y se inspeccionó la vista cercana de las pozas y el encuadre más amplio de las laderas. Se añadieron 195 árboles en el sector, para un total de 558 en la escena. Las pozas permanecen abiertas y el río y el acceso se distinguen entre las pendientes. Captura: [montañas y árboles de las minas](unity-minas-montanas-y-arboles.jpg).

La animación completó la llegada con 550 m / 16 min aproximados / 100 %. El registro del proyecto no mostró errores de compilación de C#, shaders ni las excepciones de referencias, argumentos o índices comprobadas en esta ejecución. Se dejó la cámara encuadrando las minas y sus laderas.

# Exportación de Salinas para navegador

## Generar

Con Unity 6000.6.4f1 y su módulo **Web Build Support**, detener Play y usar **Salinas → Exportar para navegador**. La primera vez cambia la plataforma a Web y continúa después de recompilar. La escena incluida es `Assets/Scenes/RecorridoSalinas.unity`.

El resultado se guarda en `build/unity-web`, fuera de las fuentes de la página y dentro del directorio ignorado por Git. El resultado de la compilación, tamaño y duración quedan en `build/unity-web-informe.json`. No publicar una carpeta de compilación incompleta: comprobar que el informe indique `Succeeded`.

También se puede ejecutar `./unity/tools/solicitar-exportacion.ps1` desde la raíz. Deja una solicitud local en `build/unity-web.solicitud` que el editor consume una sola vez cuando termina de actualizar scripts y está fuera de Play. Mantener el editor abierto y visible para que procese la actualización; el informe debe cambiar de fecha al terminar.

## Probar localmente

Desde la raíz del proyecto, con Node instalado:

```powershell
node unity/tools/servir-exportacion.cjs
```

Abrir **http://127.0.0.1:8081/**. El servidor escucha únicamente en este equipo. Para otro puerto, por ejemplo 8082, ejecutar `node unity/tools/servir-exportacion.cjs 8082`. Detenerlo con Ctrl+C.

El archivo HTML debe servirse por HTTP; no basta con abrirlo mediante doble clic. Para mover la exportación, copiar la carpeta completa `unity-web`, conservando sus subcarpetas y archivos.

## Configuración

- `Assets/link.xml` conserva los componentes que `GameObject.CreatePrimitive` añade al generar el paisaje: MeshFilter, MeshRenderer, BoxCollider, SphereCollider, CapsuleCollider y MeshCollider. Sin estas referencias, la eliminación de código no utilizado podía retirar los tipos de colisión y producir errores al cargar en navegador, aunque las figuras se vieran. La vista continúa retirando los colliders después de crear las figuras porque la exploración utiliza selección por pantalla.

Comprobación del 30 de noviembre de 2026: exportación `Succeeded` a las 22:06:01 UTC, sin errores ni avisos de compilación; archivos Web verificados y ZIP actualizado. En una pestaña nueva del navegador, Parque → Minas recibió el recorrido de C++, terminó en 550 m, 16 min aproximados y 100 %, y no se registraron errores de consola durante la carga ni al llegar. La descarga verificada fue de 6,78 MiB.

- Plantilla propia **Salinas**, con canvas que ocupa la ventana, indicador de carga y mensaje de reintento.
- Compresión Gzip y descompresión de respaldo, para poder probar archivos `.unityweb` sin configurar cabeceras de compresión en el servidor C++.
- Memoria inicial de 128 MB y máximo de 512 MB, con crecimiento de memoria del proyecto.
- Materiales de referencia en Resources para incluir los shaders Standard y Sprites/Default, utilizados por los objetos creados en ejecución. El material procedural del paisaje también está en Resources.
- Construcción de publicación, sin activar Development Build ni abrir automáticamente una ventana externa.
- `Run In Background` activado para mantener la animación cuando el foco está en los controles de la página. La recepción de una ruta devuelve el foco al canvas sin desplazar la página.

La [documentación oficial de despliegue de Unity](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/deploying) describe el respaldo de descompresión y el uso de `.unityweb`. La carga nativa puede optimizarse más adelante con las cabeceras apropiadas del alojamiento definitivo.

## Alcance de esta primera versión

Al abrirse de forma independiente, la exportación conserva el ejemplo Plaza central → Museo Yuyay → Confites → Minas (550 m y 16 min aproximados). En la página integrada recibe la ruta calculada por C++ y comienza su animación. Ver [conexión y revisión pendiente](UNITY_RUTAS_CPP.md). Los accesos y el empalme pendientes de confirmación mantienen su indicación de aproximados.

Comprobar en navegador la carga, los colores y materiales, la cámara superior, Vista inicial, las fichas y la reproducción, pausa, reinicio y llegada. Revisar también el tamaño de la ventana. La confirmación de funcionamiento en móvil requiere una prueba independiente en dispositivo real.

## Resultado de la revisión del 28 de noviembre de 2026

- Exportación final: `Succeeded`, Unity 6000.6.4f1, cero errores y cero avisos. El informe tiene fecha UTC `2026-11-29T04:53:50.9744505Z`.
- Cuatro archivos principales verificados: 7.081.129 bytes (6,75 MiB). Se comprobaron Gzip, cabecera WebAssembly, formato de datos Unity y sintaxis de los scripts.
- En Edge de Windows se observó la carga real del paisaje, materiales, árboles y edificios, cambio a vista superior y vuelta a Vista inicial, selección de Minas y acercamiento a su acceso. El recorrido llegó a 550 m y 16 min aproximados.
- La revisión visual del último ajuste quedó pendiente inicialmente por un fallo del control de ventanas. Se completó el 29 de noviembre: texto completo en ventanas de 1494 y 748 píxeles; pausa estable en 275 m, 7,0 min y 44 %; Reiniciar devuelve 0 m, 0,0 min y 0 % sin reproducir automáticamente. En la ventana estrecha se pausó de nuevo en 493 m y 89 % y se reanudó desde ese punto hasta llegar a 550 m, 16,0 min y 100 %. No se probó en un teléfono real.
- Vista previa local: `http://127.0.0.1:8081/`. El servidor debe mantenerse en ejecución.
- Copia transportable: `build/salinas-unity-web.zip`. Extraer la carpeta completa y servirla por HTTP. No contiene el proyecto Unity ni sus cachés; los archivos generados siguen excluidos de Git y deben regenerarse después de descargar las fuentes.

Para repetir la verificación de archivos: `node unity/tools/verificar-exportacion.cjs`.

## Integración en la página local

El servidor C++ sirve la exportación opcional desde `/visor-salinas/`. Ejecutar `./iniciar.ps1` y abrir `http://127.0.0.1:8080/#explorar-salinas`. Si el ejecutable era anterior, el iniciador recompila. No es necesario mantener el servidor Node del puerto 8081 para esta integración.

La sección **Explorar Salinas** carga el visor al pulsar **Cargar mapa interactivo** o al encontrar una ruta. Ofrece apertura en otra pestaña para ampliar el mapa y **Cerrar mapa**, que retira el iframe para detener la animación y liberar recursos. Si falta la exportación, muestra un mensaje y mantiene disponibles el catálogo y el planificador. Después de descargar el repositorio hay que regenerar la exportación en Unity o extraer el ZIP en `build/unity-web`.

La conexión nueva envía las rutas del planificador al visor. Sus pruebas automatizadas y la comprobación visual completada se documentan en [UNITY_RUTAS_CPP.md](UNITY_RUTAS_CPP.md).

Revisión de integración del 29 de noviembre: se observó en Edge la carga dentro de la página y el cierre con retorno a la portada. La ampliación se ofrece mediante otra pestaña; el cambio dinámico a pantalla completa se retiró tras detectar un lienzo vacío en Edge. Captura del visor integrado: [unity-web-integrado.jpg](unity-web-integrado.jpg).

Compilación C++ correcta y comprobación HTTP de los cuatro archivos exportados (comparación SHA-256 con los originales, tipos MIME, redirección al acceso con barra final y 404 para archivo ausente). Pasaron `node tests/api.mjs` y las cinco pruebas de `node tests/diagrama.mjs` sin modificar el mapa real del usuario.

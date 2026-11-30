# Entrega y exposición del proyecto

Salinas · Caminos por descubrir. Guía actualizada el 30 de noviembre de 2026.

## Abrir la aplicación

1. Para demostrarla en esta computadora, abre PowerShell en la carpeta Proyecto Avanzada y ejecuta `./iniciar.ps1`.
2. Espera el mensaje que indica `http://127.0.0.1:8080` y abre esa dirección. Mantén el servidor abierto durante la exposición. No abras `frontend/index.html` mediante doble clic.
3. El iniciador compila C++ si hace falta, recupera `data/mapa.txt` y crea una copia de `data/mapa-inicial.txt` solamente si no existe un mapa de trabajo.
4. Unity debe estar exportado en `build/unity-web`. Esta exportación ya existe en el equipo, pero está excluida de Git. Al descargar las fuentes en otra computadora, genera la exportación siguiendo [UNITY_EXPORTACION_WEB.md](UNITY_EXPORTACION_WEB.md), o copia la carpeta exportada completa a esa ubicación.
5. Para transportar el proyecto, guarda una copia de las fuentes, `data/mapa.txt`, `third_party` y `build/unity-web` con el servidor detenido. El archivo `build/salinas-unity-web.zip` también contiene la exportación del mapa.

Se necesita un compilador C++17 si falta el ejecutable. Las fotos, las tipografías, el cálculo y la exportación de Unity funcionan localmente; no requieren consultar Google Maps durante la demostración. Prueba el arranque en la computadora de entrega antes de presentar.

## Demostración de 5–7 minutos

1. **Propósito:** ayudar a conocer los atractivos de Salinas de Guaranda y planificar caminatas entre los sitios del circuito central.
2. **Conoce Salinas:** muestra la portada y las fotos del pueblo, los farallones y El Salinerito. Pulsa una imagen y ciérrala con la ×.
3. **Lugares:** enseña las seis tarjetas y busca «Museo». Es un catálogo para visitantes, sin registro, edición ni eliminación. Borra la búsqueda al terminar.
4. **Recorridos:** elige Parque central de Salinas como origen y Minas de Sal / Vertientes de Agua Sal como destino. Elige Menor distancia y pulsa Buscar recorrido.
5. **Explorar Salinas:** espera la carga y observa la animación. Debe llegar a las minas con 550 m, 16 min aproximados y 100 %. Prueba Desde arriba y Vista inicial; puedes pausar o reiniciar la animación.
6. **Resultado:** vuelve a Recorridos. Muestra la secuencia Parque → Museo → Confites → Minas y el detalle de los tres tramos.
7. **Esquema:** pulsa Ver recorrido en el esquema para explicar los puntos, las conexiones y la ruta resaltada. No representa la geografía ni una escala real.
8. Si comparas Menor tiempo con Menor distancia en este circuito, ambos resultados coinciden porque no existen caminos alternativos registrados entre esos extremos. Las pruebas automatizadas usan grafos ficticios para comprobar que los criterios sí eligen rutas distintas cuando corresponde.

## Qué explicar del funcionamiento

- HTML y CSS presentan la web. JavaScript comunica la interfaz con el servidor y con Unity.
- C++ conserva los lugares y caminos y calcula las rutas con Dijkstra. La web y Unity no sustituyen ese cálculo.
- Un arreglo dinámico propio almacena los vértices; cada vértice tiene una lista enlazada propia de conexiones.
- Los caminos identifican sus extremos mediante IDs estables. Una conexión bidireccional tiene dos arcos con el mismo ID.
- El esquema representa el grafo. Unity ofrece una vista ilustrativa del pueblo y anima el resultado recibido de C++.
- Las medidas y algunos accesos del escenario son aproximados; los tiempos no incluyen las visitas.
- El servidor guarda los datos en un archivo local y valida el contenido antes de cargarlo. La API conserva operaciones de administración que no se exponen en el menú para visitantes.

## Alcance que debes dejar claro

- El catálogo tiene seis atractivos, pero las rutas a pie disponibles conectan parque, museo, Confites y minas.
- La laguna y el Mirador El Gavilán no tienen caminos registrados. El mirador queda para una futura ampliación con desplazamientos en vehículo. No se han inventado medidas ni accesos.
- Unity representa los cuatro lugares del circuito central. No es navegación GPS ni ofrece información de visitas en tiempo real.
- El enlace 127.0.0.1 funciona en la computadora donde se ejecuta el servidor. GitHub conserva las fuentes; no equivale a alojar públicamente la aplicación.

## Preparación final

- Pruebas C++: `./probar.ps1`.
- Pruebas web: `node tests/paginas.mjs`, `node tests/diagrama.mjs`, `node tests/ruta-unity.mjs`, `node tests/unity-template.mjs` y `node tests/api.mjs`.
- Verificación de los archivos exportados: `node unity/tools/verificar-exportacion.cjs`.
- Consulta el estado de las comprobaciones en [REVISION_FINAL.md](REVISION_FINAL.md).
- Guarda una copia completa antes de mover el proyecto y comprueba el arranque en el equipo de presentación.

# Referencias de Google Maps para corregir la distribución

Revisadas el 27 de noviembre de 2026 en el navegador, tanto en mapa como en imagen satelital. Los enlaces cortos no se pudieron leer con el lector web; sí abrieron correctamente en Google Maps.

## Fuentes aportadas por el usuario

- Salinas: https://maps.app.goo.gl/saaoQsEcjXkbkLMNA
- Minas de Sal de Salinas: https://maps.app.goo.gl/ff4sP8AtEPk4MpFw7

El primer enlace selecciona la localidad Salinas, no un punto identificado expresamente como plaza central. Su marcador de localidad tiene latitud -1.4055343 y longitud -79.0191233; NO se debe usar como coordenada confirmada del parque.

El segundo selecciona Minas de Sal de Salinas. Las coordenadas del marcador de lugar en el enlace resuelto son latitud -1.407602 y longitud -79.0201337. Las coordenadas después de @ en una URL pueden ser el centro de la cámara y no el lugar seleccionado; se registró el punto indicado por los campos !3d y !4d del lugar.

## Observaciones para la revisión del diseño

El mapa y la vista satelital muestran calles y manzanas irregulares; las cuatro manzanas iguales de la maqueta son una simplificación y no una reconstrucción cartográfica. En la vista del sector de las minas se reconoce el terreno descubierto del lugar al sur del núcleo del pueblo. No se deducen cotas, medidas de edificios, distancias peatonales ni un cauce preciso a partir de estas observaciones.

La búsqueda por Parque central Salinas Guaranda devolvió resultados de otras localidades; se descartaron. Falta confirmar un marcador exacto de la plaza o de la iglesia para orientar el nuevo plano. No se modificó la geometría Unity durante esta revisión ni se recalcularon los datos C++.

## Paso siguiente

Con el punto de la plaza confirmado, elaborar primero una vista superior del trazado para revisión del usuario. Distinguir marcadores confirmados de calles aproximadas y lugares aún pendientes. Evitar volver a colocar negocios o río por estimación libre. Conservar las fotos previas como referencias de las fachadas.

## Plaza confirmada y vista superior de revisión

El 27 de noviembre de 2026 el usuario aportó el marcador exacto de la plaza: https://maps.app.goo.gl/oVBsPqv7yW81YPQo7?g_st=ic . Se abrió en Google Maps y se verificaron las coordenadas del punto seleccionado: latitud -1.404804, longitud -79.0188418. Queda resuelta la solicitud anterior del marcador de la plaza.

Se preparó una vista superior de revisión, sin modificar Unity. Los puntos proceden de los enlaces Google Maps aportados por el usuario; las calles, edificios y cauces se obtuvieron de la API pública de OpenStreetMap: https://api.openstreetmap.org/api/0.6/map?bbox=-79.025,-1.4105,-79.0145,-1.4005 . Consulta del 27 de noviembre de 2026; atribución © OpenStreetMap y colaboradores, https://www.openstreetmap.org/copyright . No se extrajo cartografía de Google para usarla como base.

Archivos de referencia: referencia-cartografica/puntos-confirmados.geojson y referencia-cartografica/salinas-osm.geojson. La base contiene 66 vías, 193 contornos de edificios y 3 vías de agua. Algunas vías completas exceden el área consultada y se recortan visualmente al encuadre. La vista usa proyección Mercator, norte arriba y escala gráfica de 100 m. La separación geodésica entre los dos puntos es aproximadamente 343 m EN LÍNEA RECTA; no es una distancia a pie ni reemplaza los 550 m / 16 min de la muestra C++.

El camino naranja discontinuo corresponde a las vías OSM denominadas Camino a la Mina de sal, incluyendo sendero/escaleras. No es una ruta calculada ni una confirmación del acceso actual, de puentes o del punto de entrada. Los cauces cartografiados requieren contraste local antes de reconstruir el río en Unity. No se fuerzan cuatro manzanas regulares sobre esta base.

Se comprobó en el navegador que la base geográfica y los dos marcadores son visibles, que la selección de Minas actualiza sus datos y que la página no registra errores de ejecución. La vista se entrega para revisar la distribución antes de autorizar cambios de geometría Unity.

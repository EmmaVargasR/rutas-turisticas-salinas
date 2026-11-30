# Recorrido cartográfico de Salinas en Unity

Proyecto Unity: `SalinasRecorrido`. Versión detectada: Unity 6000.6.4f1.

La versión para navegador ya se generó y se probó en Edge, incluidos texto, pausa, reanudación y reinicio. Está incorporada en la sección **Explorar Salinas** de la página local. Usar **Salinas → Exportar para navegador** para regenerarla y consultar [exportación Web](../docs/UNITY_EXPORTACION_WEB.md) para abrirla localmente. La integración ya envía las rutas calculadas a Unity; ver [conexión con C++](../docs/UNITY_RUTAS_CPP.md) para el alcance y los resultados de la revisión.

Los controles de cámara ofrecen **Desde arriba**, resaltado cuando está activo, y **Vista inicial**, que recupera el encuadre general en 3D. Se eliminó el botón adicional **Vista 3D**. El cambio a vista superior conserva la zona explorada y el acercamiento. El encabezado muestra únicamente **SALINAS DE GUARANDA**; los créditos cartográficos permanecen al pie. La barra de progreso usa nombres cortos para mejorar la lectura. La vista del mapa aprovecha más altura en ventanas estrechas.

> Actualización del 27 de noviembre: la escena usa la base cartográfica aprobada (calles, cauces y huellas OSM) y los puntos confirmados en Google Maps. Las cuatro manzanas regulares y el río manual de etapas anteriores se sustituyeron. Ver [UNITY_CARTOGRAFIA.md](../docs/UNITY_CARTOGRAFIA.md). Las secciones históricas siguientes describen también etapas anteriores.

## Estado real

Las 161 edificaciones cartográficas tienen fachadas orientadas hacia fuera, ventanas, puertas y cubiertas variadas. Se añadieron los farallones rocosos y vegetación detrás del centro, inspirados en las fotos. El botón **Ver farallones** (o **Peñones** en ventana estrecha) abre la vista del paisaje. Ver [viviendas y farallones](../docs/UNITY_VIVIENDAS_Y_FARALLONES.md).

La última ampliación añade laderas continuas, lomas de fondo y 363 árboles alrededor de los farallones; se revisó en ejecución el 28 de noviembre. También se corrigió el recorrido para seguir la red de calles sin cruzar viviendas, museo, choza o fachadas. Un empalme y los accesos a los lugares siguen siendo ilustrativos y requieren revisión local. Ver [corrección de recorridos](../docs/UNITY_RECORRIDOS_CALLES.md).

En **Minas de Sal → Revisar acceso** se puede inspeccionar la línea de llegada de cerca. El último tramo rodea las pozas por roca seca y tiene una comprobación específica para evitar el agua. El empalme junto al museo, el cruce del río y la entrada real siguen pendientes de confirmación local.

El entorno de las minas incorpora cuatro sectores de laderas con 195 árboles nuevos (558 en total en la escena), respetando el espacio de las pozas, río y llegada. Ver [montañas y árboles de las minas](../docs/UNITY_ENTORNO_MINAS.md).

El Museo Salinas Yuyay incorpora su fachada de dos plantas, tejado rojo y galerías a partir de las fotos, junto con la choza de elaboración de sal a su izquierda (lado confirmado por la usuaria). Ver [Museo y choza](../docs/UNITY_MUSEO_Y_CHOZA.md).

Las minas cuentan con una superficie rocosa irregular y varias pozas modeladas a partir de las cuatro fotografías facilitadas por la usuaria. Se sustituyeron los escalones y montículos blancos de la versión anterior. Ver [referencias y alcance del modelado](../docs/UNITY_MINAS_FOTOGRAFIAS.md).

La cámara permite explorar con arrastre del botón izquierdo y zoom con la rueda. Pulsa una etiqueta del mapa o un nombre en la lista para abrir la ficha de Plaza central, Museo Yuyay, Confites o Minas de Sal. **Acercar este lugar** centra la cámara y **Vista general** recupera el encuadre inicial. La ficha muestra el contexto del lugar y la estimación del tramo de llegada de la ruta de ejemplo; no representa horarios ni tarifas. Ver [controles de exploración](../docs/UNITY_EXPLORACION.md).

Escena inicial abierta y probada desde Unity Hub con la licencia Personal del usuario. El 24 de noviembre de 2026 se renovó su presentación: edificios diferenciados, plaza con pavimento geométrico, terrazas de sal, vegetación, farallones, visitante, etiquetas legibles y panel de progreso. Usa la copia JSON de la ruta de C++: Parque → Museo → Confites → Minas, 550 m y 16 min aproximados. Ya se exportó a Web. En la página integrada recibe la ruta vigente del planificador; la muestra se conserva al abrir la exportación de forma independiente.

Al abrir el editor o la exportación independiente se usa la muestra JSON local. Dentro de la página, Unity recibe el resultado vigente del planificador C++ sin modificar los lugares ni caminos guardados.

## Paso 1: activar Unity

1. Abrir Unity Hub e iniciar sesión.
2. Revisar Settings (engranaje) → Licenses. En algunas versiones, Licenses aparece directamente en la barra lateral.
3. Si no hay una licencia activa, usar Add license y la opción de Unity Personal que corresponda. Leer y aceptar personalmente los términos si se desea continuar.
4. Referencia: https://docs.unity.com/en-us/hub/manage-license

## Paso 2: preparar y probar la escena

Con el editor cerrado, desde la carpeta principal del proyecto:

```powershell
.\preparar-unity.ps1
```

El script debe confirmar que creó la escena y validó la muestra. Guarda los detalles en `build/unity-preparacion.log`.

En Unity Hub, ir a Projects → Add/Open → Add project from disk y seleccionar la carpeta `unity/SalinasRecorrido`. Abrir con 6000.6.4f1. Esperar la importación.

Abrir `Assets/Scenes/RecorridoSalinas.unity`. Si aún no se preparó la escena, utilizar el menú **Salinas → Preparar escena inicial**. No hace falta crear otro proyecto ni copiar los scripts manualmente.

Pulsar Play (triángulo superior) y seleccionar la pestaña Game. El escenario se construye al entrar en Play; es normal que la escena inicial solo contenga el objeto controlador antes de reproducir.

Comprobar:

- Plaza sin fuente, con bancas, farolas, escenario cubierto y letras SALINAS; museo con tejado, local de Confites, terrazas de sal y un visitante con mochila.
- Reproducir mueve el marcador en el orden devuelto por C++.
- Pausar detiene marcador y contadores; Reproducir continúa.
- Reiniciar vuelve al parque y deja ambos contadores en cero.
- La llegada muestra 550 m y 16 min aproximados.
- Se usan 1,5 segundos de animación por cada minuto del recorrido: el circuito dura unos 24 segundos de animación. La velocidad en pantalla es ilustrativa, no una simulación física.

Las distancias de las líneas y posiciones son esquemáticas. El movimiento utiliza el tiempo de cada tramo para avanzar sus contadores; Unity no calcula Dijkstra.

## Archivos principales

- `SalinasRecorrido/Assets/Scripts/RecorridoSalinas.cs`: escenario, lectura del JSON, movimiento y controles.
- `SalinasRecorrido/Assets/Resources/ruta-ejemplo.json`: respuesta copiada de `/api/ruta?origen=2&destino=6&criterio=distancia`.
- `SalinasRecorrido/Assets/Editor/PrepararRecorrido.cs`: menú de creación de escena y validación de la muestra.

## Etapas siguientes

1. Escena compilada y comprobada en el editor; ver evidencia en ../docs/UNITY_ACABADO.md.
2. Exportar una versión Web y probarla con el servidor local.
3. Conexión implementada con `RecorridoSalinas.CargarYReproducir` y limpieza al cambiar la selección. Completar la revisión visual descrita en `docs/UNITY_RUTAS_CPP.md`.
4. Revisar errores, tamaño de pantalla y comportamiento cuando no haya ruta o la escena no represente un lugar.

No se incorporará una vista Unity incompleta a la interfaz principal. El circuito inicial solo representa los cuatro lugares con conexiones aceptadas.

## Corrección del arranque (24 de noviembre)

El script de preparación espera únicamente la salida del editor y no la de sus servicios auxiliares. Se comprobó la sintaxis de PowerShell y que el fallo de licencia termina con un mensaje claro, sin quedarse esperando. La prueba por lotes no reconocía la licencia, pero la apertura manual desde Unity Hub sí permitió compilar y ejecutar el proyecto; no interpretar aquel resultado como ausencia de una licencia Personal.

## Presentación renovada

La lógica de lectura del JSON y de movimiento sigue en RecorridoSalinas.cs. La geometría, materiales, cámara y controles se presentan en VistaRecorridoSalinas.cs. No se han incorporado assets de pago ni dependencias adicionales. Los edificios y el paisaje son ilustrativos y no reproducen fielmente entradas o coordenadas de los atractivos.

En la pestaña Game, hacer doble clic en el título Game permite ampliar la vista y repetirlo restaura la distribución del editor. Los controles mantienen la reproducción acelerada original: unos 24 segundos para el circuito de 16 minutos aproximados.

## Plaza central basada en fotografías

La plaza se corrigió con las tres referencias aportadas por el usuario: no tiene fuente. Incorpora pavimento geométrico rojizo y gris, bancas negras, farolas curvas, escenario cubierto y letras de colores. Es una maqueta ilustrativa, sin medidas reales. Con la animación detenida, Acercar plaza permite inspeccionarla; Ver recorrido recupera la vista general. Al reproducir se vuelve a la vista general automáticamente. Ver ../docs/PLAZA_CENTRAL.md.

## Iglesia y fachadas

Se incorporó una interpretación de la iglesia de las fotografías: remate curvo escalonado, cruz, nicho, ventana circular, puerta en arco y escalinata. El edificio parroquial tiene dos plantas, ventanas de madera, balcones y cubierta rojiza. Dos fachadas de colores completan el frente posterior de la plaza. La cámara cercana se amplió para incluir las fachadas. La distribución es esquemática; no representa un levantamiento arquitectónico ni todas las construcciones del perímetro.

## Orientación del sector central

El parque y sus fachadas se orientaron según las marcas morada y roja del croquis aportado por el usuario. El conjunto tiene un eje oblicuo y la iglesia queda detrás del parque, hacia la derecha del dibujo. Las calles perimetrales y sus salidas son aproximaciones visuales. Los otros atractivos siguen pendientes de ubicación en el croquis y la animación todavía emplea conexiones esquemáticas. Ver ../docs/PLAZA_CENTRAL.md.

## Río y minas según el croquis

El río bordea la izquierda y la parte baja del pueblo. Las minas se ubican abajo a la izquierda, al otro lado del río. La animación llega a esa nueva ubicación por un puente ilustrativo y un sendero; mantiene los totales aproximados de la muestra. Museo y Confites siguen pendientes de ubicación. La cámara general incluye el sector añadido. Ver ../docs/RIO_Y_MINAS.md.

## Cuatro cuadras entre el parque y el sector de minas

La distribución inicial se corrigió con la indicación del usuario: cuatro manzanas numeradas 1–4 y separadas por calles, siguiendo el eje diagonal del parque. Las minas se alejaron de la ribera y se prolongó el acceso tras el puente. Los volúmenes de estas manzanas son provisionales y no identifican negocios reales. Terreno, cámara, río, puente y trazado visual de la animación se ajustaron en conjunto. Ver ../docs/RIO_Y_MINAS.md.

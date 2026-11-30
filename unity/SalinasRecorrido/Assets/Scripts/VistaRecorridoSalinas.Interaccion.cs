using UnityEngine;

// Los eventos de IMGUI funcionan tanto con el sistema de entrada clásico como con el nuevo.
public sealed partial class VistaRecorridoSalinas
{
    Vector3 desplazamientoCamara, puntoArrastre;
    Vector2 inicioArrastre;
    float zoomCamara=1;
    bool arrastrando, movido;
    bool mostrarAccesoMinas;
    int lugarSeleccionado;
    bool DetalleMinas { get { return lugarSeleccionado==6 && zoomCamara<.4f; } }
    bool DetalleMuseo { get { return lugarSeleccionado==4 && zoomCamara<.4f; } }
    int ultimaFicha;
    Vector2 scrollFicha;
    readonly int[] lugaresExplorables={2,4,5,6};

    void RestablecerCamara()
    {
        desplazamientoCamara=Vector3.zero; zoomCamara=1; arrastrando=false;
    }

    void CambiarVista(bool superior)
    {
        // Mantiene la zona explorada y el acercamiento al cambiar de orientación.
        var rayo=camara.ViewportPointToRay(new Vector3(.5f,.5f,0));
        float distancia;
        Vector3 foco=camara.transform.position;
        if(new Plane(Vector3.up,Vector3.zero).Raycast(rayo,out distancia))foco=rayo.GetPoint(distancia);
        float tamano=camara.orthographicSize;
        vistaPaisaje=false; detallePlaza=false; vistaSuperior=superior;
        desplazamientoCamara=foco-CentroMapa();
        desplazamientoCamara.y=0; arrastrando=false;
        zoomCamara=1; AjustarCamara();
        zoomCamara=Mathf.Clamp(tamano/camara.orthographicSize,.06f,2.2f);
        LimitarDesplazamiento(); AjustarCamara();
    }

    Rect AreaFicha()
    {
        // En vertical la ficha ocupa una esquina y deja el resto del mapa libre.
        return compacto ? new Rect(ancho-300,180,276,Mathf.Min(390,alto-320))
            : new Rect(ancho-330,142,304,alto-281);
    }

    bool EnMapa(Vector2 pixel)
    {
        Vector2 gui=pixel/escala;
        var vista=camara.pixelRect;
        var area=new Rect(vista.x,Screen.height-vista.yMax,vista.width,vista.height);
        return area.Contains(pixel) && gui.y>=180 && gui.y<alto-149 &&
            (lugarSeleccionado==0 || !AreaFicha().Contains(gui));
    }

    bool EtiquetaVisible(Rect r)
    {
        return EnMapa(new Vector2(r.xMin,r.yMin)*escala) &&
            EnMapa(new Vector2(r.xMax,r.yMax)*escala);
    }

    bool PuntoSuelo(Vector2 pixel,out Vector3 punto)
    {
        var rayo=camara.ScreenPointToRay(new Vector3(pixel.x,Screen.height-pixel.y,0));
        float distancia;
        if(new Plane(Vector3.up,Vector3.zero).Raycast(rayo,out distancia)) {
            punto=rayo.GetPoint(distancia); return true;
        }
        punto=Vector3.zero; return false;
    }

    void LimitarDesplazamiento()
    {
        var datos=MapaCartograficoSalinas.Instancia.datos;
        Vector3 centro=vistaPaisaje?posiciones[2]+new Vector3(-1.15f,1.35f,3.20f):detallePlaza?posiciones[2]+new Vector3(.05f,.28f,.5f):
            CentroMapa();
        var destino=centro+desplazamientoCamara;
        destino.x=Mathf.Clamp(destino.x,datos.minimo.x,datos.maximo.x);
        destino.z=Mathf.Clamp(destino.z,datos.minimo.z,datos.maximo.z+(vistaPaisaje?6:0));
        desplazamientoCamara=new Vector3(destino.x-centro.x,0,destino.z-centro.z);
    }

    void ManejarExploracion()
    {
        var evento=Event.current;
        if(evento==null)return;
        var mouse=evento.mousePosition; // Píxeles: GUI.matrix ya está restaurada.
        Vector3 suelo;
        if(evento.type==EventType.ScrollWheel && EnMapa(mouse)) {
            bool anclado=PuntoSuelo(mouse,out suelo);
            zoomCamara=Mathf.Clamp(zoomCamara*Mathf.Exp(evento.delta.y*.08f),detallePlaza?.22f:.06f,2.2f);
            AjustarCamara();
            Vector3 despues;
            if(anclado && PuntoSuelo(mouse,out despues))desplazamientoCamara+=suelo-despues;
            LimitarDesplazamiento(); AjustarCamara(); evento.Use();
        }
        else if(evento.type==EventType.MouseDown && evento.button==0 && EnMapa(mouse)) {
            if(PuntoSuelo(mouse,out puntoArrastre)) {
                arrastrando=true; movido=false; inicioArrastre=mouse; evento.Use();
            }
        }
        else if(evento.type==EventType.MouseDrag && arrastrando) {
            if(Vector2.Distance(inicioArrastre,mouse)>5)movido=true;
            if(movido && PuntoSuelo(mouse,out suelo)) {
                desplazamientoCamara+=puntoArrastre-suelo;
                LimitarDesplazamiento(); AjustarCamara();
            }
            evento.Use();
        }
        else if(evento.type==EventType.MouseUp && evento.button==0 && arrastrando) {
            arrastrando=false;
            if(!movido && EnMapa(mouse)) {
                float cercano=30*escala;
                foreach(int id in lugaresExplorables) {
                    var p=camara.WorldToScreenPoint(posiciones[id]+Vector3.up*.12f);
                    float distancia=Vector2.Distance(mouse,new Vector2(p.x,Screen.height-p.y));
                    if(distancia<cercano) { cercano=distancia; lugarSeleccionado=id; }
                }
            }
            evento.Use();
        }
        else if(evento.type==EventType.Ignore || evento.type==EventType.MouseLeaveWindow)arrastrando=false;
    }

    void EnfocarLugar(int id)
    {
        vistaPaisaje=false;
        detallePlaza=id==2;
        RestablecerCamara(); AjustarCamara();
        if(!detallePlaza) {
            desplazamientoCamara=posiciones[id]-CentroMapa();
            if(id==4)desplazamientoCamara+=new Vector3(0,0,-.24f);
            desplazamientoCamara.y=0;
            zoomCamara=(id==4?1.35f:id==6?1.4f:1.9f)/camara.orthographicSize;
        }
        AjustarCamara();
    }

    static string CategoriaLugar(int id)
    {
        switch(id) {
            case 2:return "ENCUENTRO Y VIDA LOCAL";
            case 4:return "CULTURA Y MEMORIA";
            case 5:return "PRODUCCIÓN COMUNITARIA";
            default:return "HISTORIA DE LA SAL";
        }
    }

    static string DescripcionLugar(int id)
    {
        switch(id) {
            case 2:return "Punto de encuentro del pueblo y referencia para iniciar la visita. Junto a la plaza se encuentran la iglesia y las fachadas del centro de Salinas.";
            case 4:return "Espacio dedicado a la memoria de Salinas y su desarrollo comunitario. A su izquierda está la choza de elaboración de sal.";
            case 5:return "La Fábrica de Confites El Salinerito forma parte de los emprendimientos locales dedicados a elaborar chocolates y otros confites.";
            default:return "Las Minas de Sal y sus vertientes de agua salada están vinculadas a la historia del pueblo y a la producción tradicional de sal. El acceso mostrado es aproximado; su entrada real está pendiente de confirmar.";
        }
    }

    void DibujarFicha(RecorridoSalinas.Ruta ruta)
    {
        Rect r=AreaFicha(); Panel(r);
        float x=r.x+18,y=r.y+16,w=r.width-36;
        GUI.Label(new Rect(x,y,w-40,24),"DESCUBRE SALINAS",pequeno);
        if(GUI.Button(new Rect(r.xMax-47,y-4,32,30),"×",secundario))lugarSeleccionado=0;
        // Mantiene el contenido de este evento estable al cerrar la ficha.
        if(lugarSeleccionado==0)return;
        GUI.Label(new Rect(x,y+36,w,45),NombreCorto(lugarSeleccionado),compacto?nombre:cifra);
        GUI.Label(new Rect(x,y+(compacto?70:87),w,38),CategoriaLugar(lugarSeleccionado),pequeno);
        Rectangulo(new Rect(x,y+(compacto?102:124),w,2),oro);
        string llegada="Inicio del recorrido de ejemplo.";
        if(ruta!=null)foreach(var tramo in ruta.tramos)
            if(tramo.destino==lugarSeleccionado)llegada=string.Format("Desde {0}: {1:0} m · {2:0} min aprox.",NombreCorto(tramo.origen),tramo.distancia,tramo.tiempo);
        if(ultimaFicha!=lugarSeleccionado) { ultimaFicha=lugarSeleccionado; scrollFicha=Vector2.zero; }
        float inicioTexto=y+(compacto?113:139);
        float alturaTexto=Mathf.Max(45,r.yMax-118-inicioTexto-(lugarSeleccionado==6?34:0));
        GUIStyle estiloDescripcion=compacto?pequeno:informacion;
        float alturaDescripcion=estiloDescripcion.CalcHeight(new GUIContent(DescripcionLugar(lugarSeleccionado)),w-18);
        float alturaLlegada=pequeno.CalcHeight(new GUIContent(llegada),w-18);
        scrollFicha=GUI.BeginScrollView(new Rect(x,inicioTexto,w,alturaTexto),scrollFicha,
            new Rect(0,0,w-18,alturaDescripcion+16+alturaLlegada));
        GUI.Label(new Rect(0,0,w-18,alturaDescripcion),DescripcionLugar(lugarSeleccionado),estiloDescripcion);
        GUI.Label(new Rect(0,alturaDescripcion+16,w-18,alturaLlegada),llegada,pequeno);
        GUI.EndScrollView();
        if(lugarSeleccionado==6&&GUI.Button(new Rect(x,r.yMax-140,w,28),mostrarAccesoMinas?"Ocultar acceso":"Revisar acceso",secundario)) {
            mostrarAccesoMinas=!mostrarAccesoMinas;
            if(mostrarAccesoMinas)EnfocarLugar(6);
        }
        if(GUI.Button(new Rect(x,r.yMax-106,w,36),"Acercar este lugar",boton))EnfocarLugar(lugarSeleccionado);
        for(int i=0;i<lugaresExplorables.Length;i++) {
            int id=lugaresExplorables[i];
            var botonLugar=new Rect(x+(i%2)*(w+8)/2,r.yMax-60+(i/2)*25,(w-8)/2,23);
            if(id==lugarSeleccionado)Rectangulo(botonLugar,new Color(.95f,.78f,.43f));
            if(GUI.Button(botonLugar,NombreCorto(id),etiqueta))lugarSeleccionado=id;
        }
    }
}

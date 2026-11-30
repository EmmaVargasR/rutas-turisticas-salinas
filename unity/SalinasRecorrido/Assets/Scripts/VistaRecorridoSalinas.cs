using System;
using System.Collections.Generic;
using UnityEngine;

// Base cartográfica local; los edificios detallados y sus alturas son ilustrativos.
public sealed partial class VistaRecorridoSalinas
{
    public Transform Marcador { get; private set; }
    public LineRenderer Linea { get; private set; }
    readonly Transform raiz;
    readonly Dictionary<int, Vector3> posiciones;
    readonly Dictionary<Color, Material> materiales = new Dictionary<Color, Material>();
    readonly List<UnityEngine.Object> recursos = new List<UnityEngine.Object>();
    readonly Color bosque = new Color(0.12f, 0.25f, 0.20f);
    readonly Color papel = new Color(0.96f, 0.96f, 0.92f);
    readonly Color oro = new Color(0.91f, 0.62f, 0.22f);
    readonly Color tintaSuave = new Color(0.35f, 0.43f, 0.36f);
    Camera camara;
    GUIStyle titulo, subtitulo, texto, informacion, pequeno, cifra, nombre, etiqueta, boton, secundario;
    GUIStyle vistaOpcion, vistaElegida, estadoRecorrido;
    float escala, ancho, alto;
    bool compacto;

    public VistaRecorridoSalinas(Transform padre, Dictionary<int, Vector3> ubicaciones)
    {
        raiz = padre; posiciones = ubicaciones;
        CrearMundo(); AjustarCamara();
    }

    Material MaterialDe(Color color)
    {
        Material resultado;
        if (materiales.TryGetValue(color, out resultado)) return resultado;
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        resultado = new Material(shader) { color = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color };
        if (resultado.HasProperty("_Glossiness")) resultado.SetFloat("_Glossiness", 0.08f);
        materiales.Add(color, resultado); recursos.Add(resultado); return resultado;
    }

    GameObject Figura(string nombreObjeto, PrimitiveType tipo, Vector3 p, Vector3 tamano, Color color)
    {
        var objeto = GameObject.CreatePrimitive(tipo); objeto.name = nombreObjeto;
        objeto.transform.SetParent(raiz); objeto.transform.position = p; objeto.transform.localScale = tamano;
        objeto.GetComponent<Renderer>().sharedMaterial = MaterialDe(color);
        var colision = objeto.GetComponent<Collider>(); if (colision != null) UnityEngine.Object.Destroy(colision);
        return objeto;
    }

    GameObject Malla(string nombreObjeto, Vector3 p, Vector3[] vertices, int[] triangulos, Color color)
    {
        var mesh = new Mesh { name = nombreObjeto, vertices = vertices, triangles = triangulos };
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); recursos.Add(mesh);
        var objeto = new GameObject(nombreObjeto); objeto.transform.SetParent(raiz); objeto.transform.position = p;
        objeto.AddComponent<MeshFilter>().sharedMesh = mesh;
        objeto.AddComponent<MeshRenderer>().sharedMaterial = MaterialDe(color); return objeto;
    }

    void Tejado(Vector3 p, float anchoTecho, float fondo, Color color)
    {
        float x = anchoTecho / 2, z = fondo / 2;
        Malla("Tejado de dos aguas", p, new[] {
            new Vector3(-x,0,-z), new Vector3(x,0,-z), new Vector3(x,0,z),
            new Vector3(-x,0,z), new Vector3(0,0.65f,-z), new Vector3(0,0.65f,z)
        }, new[] {0,4,1, 3,2,5, 0,3,5, 0,5,4, 1,4,5, 1,5,2}, color);
    }

    void Farallon(Vector3 p, float radio, float altura, Color color)
    {
        const int lados = 7;
        var vertices = new Vector3[lados * 2 + 1];
        var triangulos = new List<int>();
        for (int i = 0; i < lados; i++) {
            float a = i * Mathf.PI * 2 / lados;
            float r = radio * (i % 2 == 0 ? 1 : 0.88f);
            vertices[i] = new Vector3(Mathf.Cos(a)*r, 0, Mathf.Sin(a)*r);
            vertices[i+lados] = new Vector3(Mathf.Cos(a)*r*0.72f, altura*(i%2==0?1:0.94f), Mathf.Sin(a)*r*0.72f);
            int j = (i+1)%lados;
            triangulos.AddRange(new[] {i,j+lados,j, i,i+lados,j+lados, i+lados,lados*2,j+lados});
        }
        vertices[lados*2] = Vector3.up*altura;
        var caras = new Vector3[triangulos.Count];
        var indices = new int[caras.Length];
        for(int i=0;i<caras.Length;i++) { caras[i]=vertices[triangulos[i]]; indices[i]=i; }
        Malla("Farallón ilustrativo", p, caras, indices, color);
        var cima = new Vector3[lados+1];
        var superficie = new List<int>();
        for(int i=0;i<lados;i++) {
            cima[i]=vertices[i+lados]+Vector3.up*.025f;
            superficie.AddRange(new[] {i,lados,(i+1)%lados});
        }
        cima[lados]=vertices[lados*2]+Vector3.up*.025f;
        Malla("Vegetación del farallón",p,cima,superficie.ToArray(),new Color(.30f,.43f,.23f));
    }

    void Arbol(Vector3 p, float altura)
    {
        Figura("Tronco", PrimitiveType.Cylinder, p+Vector3.up*altura*0.28f, new Vector3(.16f,altura*.28f,.16f), new Color(.38f,.29f,.19f));
        Figura("Copa", PrimitiveType.Sphere, p+Vector3.up*altura*.73f, new Vector3(altura*.7f,altura*.92f,altura*.7f), new Color(.20f,.38f,.25f));
    }

    void Edificio(Vector3 p, bool confites)
    {
        var crema = new Color(.88f,.80f,.64f);
        Figura(confites?"Local de Confites":"Museo ilustrativo", PrimitiveType.Cube, p+Vector3.up*.65f, new Vector3(2.2f,1.3f,1.6f), crema);
        Tejado(p+Vector3.up*1.3f,2.55f,1.95f,confites?new Color(.39f,.23f,.16f):new Color(.61f,.28f,.19f));
        Figura("Puerta", PrimitiveType.Cube, p+new Vector3(0,.45f,-.82f), new Vector3(.42f,.9f,.07f), bosque);
        foreach (float x in new[] {-.72f,.72f})
            Figura("Ventana",PrimitiveType.Cube,p+new Vector3(x,.8f,-.83f),new Vector3(.44f,.43f,.08f),new Color(.37f,.61f,.64f));
        if (confites) {
            Figura("Marquesina",PrimitiveType.Cube,p+new Vector3(0,1.12f,-1f),new Vector3(1.7f,.14f,.55f),oro);
            Figura("Chimenea",PrimitiveType.Cube,p+new Vector3(.65f,1.75f,.35f),new Vector3(.28f,.9f,.3f),crema);
        } else {
            for(int i=0;i<3;i++) Figura("Escalón del museo",PrimitiveType.Cube,p+new Vector3(0,.04f*i,-1.15f+.12f*i),new Vector3(1,.08f,.65f-.12f*i),new Color(.68f,.68f,.58f));
        }
    }

    void CrearMundo()
    {
        QualitySettings.antiAliasing=4;
        var fondo = new GameObject("Fondo").AddComponent<Camera>(); fondo.transform.SetParent(raiz);
        fondo.depth = -10; fondo.cullingMask = 0; fondo.clearFlags = CameraClearFlags.SolidColor; fondo.backgroundColor = papel;
        camara = new GameObject("Camara del recorrido").AddComponent<Camera>(); camara.transform.SetParent(raiz);
        camara.transform.position = new Vector3(0,14,-18); camara.transform.LookAt(new Vector3(0,.5f,.5f));
        camara.orthographic = true; camara.backgroundColor = papel; camara.clearFlags = CameraClearFlags.SolidColor;
        var luz = new GameObject("Luz suave").AddComponent<Light>(); luz.transform.SetParent(raiz);
        luz.type = LightType.Directional; luz.intensity = .80f; luz.transform.rotation = Quaternion.Euler(45,-30,0);
        luz.shadows = LightShadows.Soft;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.40f,.44f,.38f);
        CrearBaseCartografica();
        CrearPaisajeSalinas();
        CrearPlazaCentral(posiciones[2]);
        CrearEdificioReferenciado(posiciones[4],false); CrearEdificioReferenciado(posiciones[5],true);
        CrearMinas();
        Linea = new GameObject("Ruta de C++").AddComponent<LineRenderer>(); Linea.transform.SetParent(raiz);
        var matLinea = new Material(Shader.Find("Sprites/Default")); recursos.Add(matLinea);
        Linea.sharedMaterial = matLinea; Linea.widthMultiplier = .045f; Linea.numCapVertices = 6;
        Linea.startColor = Linea.endColor = oro; Linea.positionCount = 0;
        var persona = new GameObject("Visitante"); persona.transform.SetParent(raiz); Marcador = persona.transform;
        foreach(var pieza in new[] {
            Figura("Cuerpo",PrimitiveType.Capsule,new Vector3(0,-.25f,0),new Vector3(.32f,.33f,.3f),bosque),
            Figura("Cabeza",PrimitiveType.Sphere,new Vector3(0,.28f,0),Vector3.one*.36f,new Color(.80f,.61f,.43f)),
            Figura("Mochila",PrimitiveType.Cube,new Vector3(0,-.14f,.22f),new Vector3(.30f,.36f,.2f),oro),
            Figura("Pie izquierdo",PrimitiveType.Cube,new Vector3(-.12f,-.77f,-.02f),new Vector3(.16f,.25f,.28f),bosque),
            Figura("Pie derecho",PrimitiveType.Cube,new Vector3(.12f,-.77f,-.02f),new Vector3(.16f,.25f,.28f),bosque)
        }) pieza.transform.SetParent(Marcador,false);
        var halo=Figura("Indicador del visitante",PrimitiveType.Cylinder,new Vector3(0,-.90f,0),new Vector3(3.4f,.02f,3.4f),oro);
        halo.transform.SetParent(Marcador,false);
        Marcador.localScale=Vector3.one*.10f;
        // Las piezas se crearon en coordenadas locales alrededor del origen.
    }

    public void AjustarCamara()
    {
        if(Linea!=null)Linea.enabled=!detallePlaza && (!DetalleMinas||mostrarAccesoMinas) && !DetalleMuseo;
        compacto = Screen.width < Screen.height * 1.25f;
        escala = Mathf.Max(.5f,Mathf.Min(Screen.width/(compacto?700f:1280f),Screen.height/720f));
        ancho = Screen.width/escala; alto = Screen.height/escala;
        // Aprovecha el espacio real entre la fila de botones y la barra inferior.
        // En horizontal deja libre el panel de información de los lugares.
        float izquierda=compacto?16:24;
        float derecha=compacto?ancho-16:ancho-350;
        float superior=174,inferior=Mathf.Max(204,alto-151);
        camara.rect=new Rect(izquierda/ancho,(alto-inferior)/alto,
            Mathf.Max(40,derecha-izquierda)/ancho,(inferior-superior)/alto);
        float aspecto = Screen.width*camara.rect.width/(Screen.height*camara.rect.height);
        if(vistaPaisaje) {
            var centro=posiciones[2]+new Vector3(-1.15f,1.35f,3.20f);
            camara.transform.position=centro+new Vector3(0,10,-18);
            camara.transform.LookAt(centro);
            camara.orthographicSize=Mathf.Max(4.60f,8.5f/aspecto);
        } else if(detallePlaza) {
            var centro=posiciones[2]+new Vector3(.05f,.28f,.5f);
            camara.transform.position=centro+new Vector3(0,7,-9);
            camara.transform.LookAt(centro);
            camara.orthographicSize=Mathf.Max(1.35f,2.7f/aspecto);
        } else {
            var centro=CentroMapa();
            if(vistaSuperior) {
                camara.transform.position=centro+Vector3.up*35;
                camara.transform.rotation=Quaternion.Euler(90,0,0);
                camara.orthographicSize=Mathf.Max(12.8f,14.5f/aspecto);
            } else {
                camara.transform.position=centro+(DetalleMuseo?new Vector3(0,12,26):new Vector3(0,18,-23));
                camara.transform.LookAt(centro);
                camara.orthographicSize=Mathf.Max(8.5f,14.5f/aspecto);
            }
        }
        camara.transform.position += desplazamientoCamara;
        camara.orthographicSize *= zoomCamara;
    }

    Texture2D Fondo(Color color)
    {
        var textura = new Texture2D(1,1); textura.SetPixel(0,0,color); textura.Apply(); recursos.Add(textura); return textura;
    }

    GUIStyle Estilo(int tamano, Color color, bool negrita = false)
    {
        var estilo = new GUIStyle(GUI.skin.label) {fontSize=tamano,fontStyle=negrita?FontStyle.Bold:FontStyle.Normal,wordWrap=true};
        estilo.normal.textColor=estilo.hover.textColor=estilo.active.textColor=estilo.focused.textColor=color;
        return estilo;
    }

    void PrepararEstilos()
    {
        if(titulo!=null)return;
        titulo=Estilo(34,bosque,true); subtitulo=Estilo(15,tintaSuave); texto=Estilo(18,bosque);
        informacion=Estilo(16,bosque);
        pequeno=Estilo(14,tintaSuave); cifra=Estilo(30,bosque,true); nombre=Estilo(17,bosque,true);
        etiqueta=Estilo(14,bosque,true); etiqueta.alignment=TextAnchor.MiddleCenter;
        etiqueta.hover.textColor=etiqueta.active.textColor=bosque;
        nombre.hover.textColor=nombre.active.textColor=bosque;
        boton=new GUIStyle(GUI.skin.button){fontSize=18,fontStyle=FontStyle.Bold,border=new RectOffset(),padding=new RectOffset(12,12,8,8),alignment=TextAnchor.MiddleCenter,wordWrap=false,contentOffset=Vector2.zero,fixedWidth=0,fixedHeight=0};
        boton.normal.background=Fondo(bosque); boton.hover.background=Fondo(new Color(.23f,.38f,.27f));
        boton.active.background=Fondo(new Color(.10f,.20f,.16f));
        boton.normal.textColor=boton.hover.textColor=boton.active.textColor=Color.white;
        secundario=new GUIStyle(boton); secundario.normal.background=Fondo(new Color(.88f,.91f,.83f));
        secundario.normal.textColor=bosque;
        vistaOpcion=new GUIStyle(secundario);
        vistaElegida=new GUIStyle(boton);
        estadoRecorrido=new GUIStyle(texto){wordWrap=false,clipping=TextClipping.Clip};
    }

    void Rectangulo(Rect rect, Color color)
    {
        Color anterior=GUI.color; GUI.color=color; GUI.DrawTexture(rect,Texture2D.whiteTexture); GUI.color=anterior;
    }
    void Panel(Rect rect)
    {
        Rectangulo(new Rect(rect.x+2,rect.y+3,rect.width,rect.height),new Color(.12f,.25f,.20f,.07f));
        Rectangulo(rect,new Color(.82f,.86f,.78f)); Rectangulo(new Rect(rect.x+1,rect.y+1,rect.width-2,rect.height-2),Color.white);
    }

    public void VerRecorrido()
    {
        detallePlaza=false;vistaPaisaje=false;lugarSeleccionado=0;
        // Recupera el encuadre general para que se vea la nueva línea completa.
        RestablecerCamara();AjustarCamara();
    }

    public void Dibujar(RecorridoSalinas.Ruta ruta,int tramoActual,float metros,float minutos,bool reproduciendo,string estado,string error,Action reproducir,Action reiniciar)
    {
        PrepararEstilos();
        GUI.matrix=Matrix4x4.Scale(new Vector3(escala,escala,1));
        GUI.Label(new Rect(28,18,ancho-56,24),"SALINAS DE GUARANDA",subtitulo);
        GUI.Label(new Rect(26,47,ancho-52,48),vistaPaisaje?"Salinas, entre peñones.":detallePlaza?"La plaza central de Salinas.":DetalleMinas?"Las vertientes de sal.":DetalleMuseo?"Museo Salinas Yuyay.":"Tu recorrido, paso a paso.",titulo);
        GUI.Label(new Rect(28,99,ancho-56,25),vistaPaisaje?"Farallones y naturaleza de Salinas · relieve aproximado":detallePlaza?"La iglesia, el parque y las fachadas del centro":DetalleMinas?"Pozas y tradición de la sal · representación aproximada":DetalleMuseo?"Memoria del pueblo y elaboración tradicional de sal":vistaSuperior?"Vista superior · norte arriba · recorrido aproximado":"Explora los lugares y sigue el recorrido · trazado aproximado",pequeno);
        GUI.enabled=!reproduciendo;
        if(GUI.Button(new Rect(28,130,180,36),detallePlaza?"Ver recorrido":"Acercar plaza",secundario)) {
            vistaPaisaje=false; detallePlaza=!detallePlaza; RestablecerCamara(); AjustarCamara();
        }
        GUI.enabled=true;
        bool superiorActiva=vistaSuperior&&!detallePlaza&&!vistaPaisaje;
        if(GUI.Button(new Rect(220,130,180,36),new GUIContent("Desde arriba","Ver el mapa desde arriba; Vista inicial recupera el encuadre general"),superiorActiva?vistaElegida:vistaOpcion)&&!superiorActiva)CambiarVista(true);
        if(GUI.Button(new Rect(412,130,164,36),"Vista inicial",secundario)) {
            vistaPaisaje=false; vistaSuperior=false; detallePlaza=false; lugarSeleccionado=0; RestablecerCamara(); AjustarCamara();
        }
        if(GUI.Button(new Rect(588,130,compacto?110:180,36),compacto?"Peñones":"Ver farallones",secundario)) {
            vistaPaisaje=true; vistaSuperior=false; detallePlaza=false; lugarSeleccionado=0; RestablecerCamara(); AjustarCamara();
        }
        if (ruta!=null) {
            foreach(var par in posiciones) {
                if(par.Key==6 && DetalleMinas)continue;
                if(par.Key==4 && DetalleMuseo)continue;
                var punto=camara.WorldToScreenPoint(par.Value+Vector3.up*.12f);
                float dx=par.Key==4?14:par.Key==5?-126:-56;
                float dy=par.Key==4?6:par.Key==6?-32:-20;
                var rect=new Rect(punto.x/escala+dx,(Screen.height-punto.y)/escala+dy,112,28);
                if(!EtiquetaVisible(rect))continue;
                Rectangulo(rect,par.Key==lugarSeleccionado?new Color(.95f,.78f,.43f):new Color(.98f,.98f,.94f,.95f));
                if(GUI.Button(rect,NombreCorto(par.Key),etiqueta)) lugarSeleccionado=par.Key;
            }
        }
        float x=compacto?24:ancho-330, y=compacto?alto*.70f:142;
        float w=compacto?ancho-48:304;
        if(lugarSeleccionado!=0) DibujarFicha(ruta);
        else if(!compacto) {
            Panel(new Rect(x,y,w,alto-y-139));
            GUI.Label(new Rect(x+20,y+18,w-40,24),"TU RECORRIDO",subtitulo);
            if(ruta!=null) {
                GUI.Label(new Rect(x+20,y+51,130,42),ruta.distanciaTotal.ToString("0")+" m",cifra);
                GUI.Label(new Rect(x+161,y+51,125,42),ruta.tiempoTotal.ToString("0")+" min",cifra);
                GUI.Label(new Rect(x+20,y+94,w-40,23),"Distancia y tiempo aproximados",pequeno);
                Rectangulo(new Rect(x+20,y+132,w-40,1),new Color(.86f,.89f,.82f));
                for(int i=0;i<ruta.lugares.Length;i++) {
                    float fila=y+151+i*48;
                    Rectangulo(new Rect(x+20,fila,28,28),i<=tramoActual?new Color(.84f,.91f,.70f):new Color(.93f,.94f,.90f));
                    GUI.Label(new Rect(x+20,fila,28,28),(i+1).ToString(),etiqueta);
                    if(GUI.Button(new Rect(x+60,fila+3,w-76,40),NombreCorto(ruta.lugares[i].id)+"  ›",nombre)) lugarSeleccionado=ruta.lugares[i].id;
                }
            }
        }
        GUI.Label(new Rect(28,alto-145,compacto?ancho-56:ancho-380,24),"Arrastra para explorar · Rueda para acercar · Pulsa un lugar",pequeno);
        float barraY=alto-116;
        Panel(new Rect(24,barraY,ancho-48,90));
        GUI.enabled=ruta!=null&&ruta.tramos.Length>0;
        if(GUI.Button(new Rect(40,barraY+17,168,42),reproduciendo?"Pausar":"Reproducir",boton)) {
            if(!reproduciendo && detallePlaza) { detallePlaza=false; RestablecerCamara(); AjustarCamara(); }
            reproducir();
        }
        if(GUI.Button(new Rect(220,barraY+17,125,42),"Reiniciar",secundario)) reiniciar();
        GUI.enabled=true;
        float inicio=compacto?370:380;
        if(ancho>650) {
            string estadoCorto=estado;
            if(ruta!=null&&minutos>0) {
                estadoCorto=tramoActual<ruta.tramos.Length?NombreCorto(ruta.tramos[tramoActual].origen)+" a "+NombreCorto(ruta.tramos[tramoActual].destino):"Llegaste a "+NombreCorto(ruta.lugares[ruta.lugares.Length-1].id)+".";
            }
            GUI.Label(new Rect(inicio,barraY+12,ancho-inicio-48,26),new GUIContent(string.IsNullOrEmpty(error)?estadoCorto:error,estado),estadoRecorrido);
            float progreso=ruta!=null?(ruta.tramos.Length==0?1:Mathf.Clamp01(minutos/ruta.tiempoTotal)):0;
            float largo=Mathf.Max(20,ancho-inicio-72);
            Rectangulo(new Rect(inicio,barraY+48,largo,7),new Color(.88f,.91f,.84f));
            Rectangulo(new Rect(inicio,barraY+48,largo*progreso,7),oro);
            GUI.Label(new Rect(inicio,barraY+62,largo,22),string.Format("{0:0} m · {1:0.0} min aprox. · {2:0}%",metros,minutos,progreso*100),pequeno);
        }
        GUI.Label(new Rect(28,alto-22,ancho-56,22),"© OpenStreetMap y colaboradores · Google Maps · Alturas, accesos y empalme ilustrativos",pequeno);
        GUI.matrix=Matrix4x4.identity;
        ManejarExploracion();
    }

    static string NombreCorto(int id)
    {
        switch(id) {case 2:return "Plaza central";case 4:return "Museo Yuyay";case 5:return "Confites";case 6:return "Minas de Sal";default:return "Lugar "+id;}
    }

    public void Liberar()
    {
        foreach(var recurso in recursos) if(recurso!=null) UnityEngine.Object.Destroy(recurso);
    }
}

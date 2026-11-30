using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    // Interpretación de las fotos del usuario, sin medidas ni plano catastral.
    readonly Color paredIglesia = new Color(.90f,.87f,.77f);
    readonly Color maderaFachada = new Color(.36f,.19f,.14f);

    void BloqueFachada(string nombrePieza,Vector3 p,Vector3 escalaPieza,Color color)
    {
        PiezaPlaza(nombrePieza,PrimitiveType.Cube,p,escalaPieza,color);
    }

    void ArcoFachada(string nombrePieza,Vector3 p,float anchoArco,float altura,Color color)
    {
        float radio=anchoArco*.5f;
        BloqueFachada(nombrePieza,p+Vector3.up*(altura-radio)*.5f,new Vector3(anchoArco,altura-radio,.045f),color);
        PiezaPlaza(nombrePieza+" remate",PrimitiveType.Sphere,p+Vector3.up*(altura-radio),new Vector3(anchoArco,anchoArco,.04f),color);
    }

    void VentanaFachada(Vector3 p,float anchura,float altura)
    {
        BloqueFachada("Marco de madera",p,new Vector3(anchura,altura,.055f),maderaFachada);
        BloqueFachada("Vidrio azul oscuro",p+new Vector3(0,0,-.035f),new Vector3(anchura-.07f,altura-.07f,.015f),new Color(.27f,.40f,.42f));
        BloqueFachada("Parteluz",p+new Vector3(0,0,-.05f),new Vector3(.025f,altura,.025f),maderaFachada);
    }

    void BalconFachada(Vector3 p,float anchura)
    {
        BloqueFachada("Suelo del balcón",p,new Vector3(anchura,.065f,.30f),maderaFachada);
        BloqueFachada("Pasamanos del balcón",p+new Vector3(0,.30f,-.14f),new Vector3(anchura,.035f,.035f),maderaFachada);
        int barrotes=Mathf.CeilToInt(anchura/.12f);
        for(int i=0;i<=barrotes;i++)
            BloqueFachada("Barrote del balcón",p+new Vector3(-anchura*.5f+i*anchura/barrotes,.16f,-.14f),new Vector3(.025f,.29f,.025f),maderaFachada);
    }

    void IglesiaPlaza(Vector3 p)
    {
        BloqueFachada("Nave de la iglesia",p+new Vector3(0,.68f,.57f),new Vector3(1.65f,1.36f,1.2f),paredIglesia);
        var cubierta=PiezaPlaza("Cubierta baja de iglesia",PrimitiveType.Cube,p+new Vector3(0,1.42f,.65f),new Vector3(1.82f,.10f,1.26f),new Color(.53f,.29f,.20f));
        cubierta.transform.rotation=Quaternion.Euler(-6,0,0);
        // Perfil escalonado con remate curvo, visible en la fotografía de las letras.
        var perfil=new[] {new Vector2(-.91f,1.40f),new Vector2(-.84f,1.54f),new Vector2(-.70f,1.55f),new Vector2(-.62f,1.72f),new Vector2(-.43f,1.76f),new Vector2(-.30f,1.93f),new Vector2(-.28f,2.25f),new Vector2(-.16f,2.40f),new Vector2(0,2.46f),new Vector2(.16f,2.40f),new Vector2(.28f,2.25f),new Vector2(.30f,1.93f),new Vector2(.43f,1.76f),new Vector2(.62f,1.72f),new Vector2(.70f,1.55f),new Vector2(.84f,1.54f),new Vector2(.91f,1.40f)};
        var vertices=new List<Vector3>(); var indices=new List<int>();
        for(int i=0;i<perfil.Length;i++) {
            vertices.Add(new Vector3(perfil[i].x,.17f,-.09f));
            vertices.Add(new Vector3(perfil[i].x,perfil[i].y,-.09f));
            if(i>0){int j=(i-1)*2;indices.AddRange(new[]{j,j+1,j+2,j+1,j+3,j+2});}
            if(i>0)SegmentoPlaza("Moldura del frontispicio",p+new Vector3(perfil[i-1].x,perfil[i-1].y,-.12f),p+new Vector3(perfil[i].x,perfil[i].y,-.12f),.035f,new Color(.66f,.57f,.49f));
        }
        MallaPlaza("Frontispicio de la iglesia",p,vertices.ToArray(),indices.ToArray(),paredIglesia);
        BloqueFachada("Zócalo de iglesia",p+new Vector3(0,.25f,-.13f),new Vector3(1.82f,.20f,.07f),new Color(.52f,.43f,.50f));
        ArcoFachada("Marco de entrada",p+new Vector3(0,.18f,-.16f),.54f,.98f,new Color(.71f,.63f,.48f));
        ArcoFachada("Puerta de iglesia",p+new Vector3(0,.18f,-.20f),.40f,.86f,maderaFachada);
        ArcoFachada("Nicho superior",p+new Vector3(0,1.94f,-.16f),.23f,.37f,maderaFachada);
        var ojo=PiezaPlaza("Ventana circular",PrimitiveType.Cylinder,p+new Vector3(0,1.39f,-.16f),new Vector3(.27f,.025f,.27f),maderaFachada);
        ojo.transform.rotation=Quaternion.Euler(90,0,0);
        foreach(float x in new[]{-.64f,.64f}) {
            BloqueFachada("Pilastra clara",p+new Vector3(x,.83f,-.14f),new Vector3(.065f,1.05f,.07f),new Color(.76f,.73f,.65f));
            ArcoFachada("Ventana lateral de iglesia",p+new Vector3(x*.76f,.95f,-.18f),.12f,.31f,maderaFachada);
        }
        BloqueFachada("Cruz vertical",p+new Vector3(0,2.61f,-.10f),new Vector3(.04f,.30f,.04f),maderaFachada);
        BloqueFachada("Cruz horizontal",p+new Vector3(0,2.65f,-.10f),new Vector3(.19f,.035f,.04f),maderaFachada);
        for(int i=0;i<4;i++)
            BloqueFachada("Escalinata de iglesia",p+new Vector3(0,.025f+i*.04f,-.50f+i*.10f),new Vector3(1.02f,.05f,.58f-i*.09f),new Color(.66f,.65f,.59f));
    }

    void CasaPlaza(Vector3 p,float anchura,Color pared,bool municipal)
    {
        BloqueFachada(municipal?"Edificio parroquial ilustrativo":"Fachada de la plaza",p+new Vector3(0,.86f,.40f),new Vector3(anchura,1.72f,.85f),pared);
        BloqueFachada("Zócalo rojizo",p+new Vector3(0,.14f,-.05f),new Vector3(anchura,.27f,.08f),ladrilloPlaza);
        BloqueFachada("Franja entre plantas",p+new Vector3(0,.87f,-.06f),new Vector3(anchura,.07f,.08f),new Color(.71f,.43f,.26f));
        // Cubierta baja de teja, sin la altura del tejado genérico del museo.
        var cubierta=PiezaPlaza("Cubierta de teja",PrimitiveType.Cube,p+new Vector3(0,1.80f,.40f),new Vector3(anchura+.18f,.11f,1.05f),new Color(.57f,.27f,.19f));
        cubierta.transform.rotation=Quaternion.Euler(-6,0,0);
        int modulos=municipal?3:2;
        for(int i=0;i<modulos;i++) {
            float x=-anchura*.5f+(i+.5f)*anchura/modulos;
            VentanaFachada(p+new Vector3(x,1.29f,-.075f),municipal?.43f:.31f,.49f);
            VentanaFachada(p+new Vector3(x,.43f,-.075f),.30f,.48f);
            BalconFachada(p+new Vector3(x,.99f,-.15f),municipal?.67f:.48f);
        }
        if(municipal) {
            BloqueFachada("Rótulo parroquial",p+new Vector3(0,.80f,-.11f),new Vector3(anchura*.85f,.14f,.04f),new Color(.69f,.56f,.28f));
            var rotulo=new GameObject("Gobierno parroquial Salinas").AddComponent<TextMesh>();
            rotulo.transform.SetParent(grupoPlaza);rotulo.transform.position=p+new Vector3(0,.80f,-.14f);
            rotulo.text="GOBIERNO PARROQUIAL SALINAS";rotulo.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            rotulo.fontSize=48;rotulo.characterSize=.011f;rotulo.anchor=TextAnchor.MiddleCenter;rotulo.color=paredIglesia;
            rotulo.GetComponent<Renderer>().sharedMaterial=rotulo.font.material;
        }
    }

    void FachadasPlaza(Vector3 p)
    {
        var iglesia=(MapaCartograficoSalinas.Instancia.datos.iglesia.Vector-p)/.4f;
        iglesia.y=.10f;
        IglesiaPlaza(p+iglesia);
        // Separaciones entre paredes que también dejan libres los aleros.
        float derecha=iglesia.x+.91f+.25f+2.65f*.5f;
        float izquierda=iglesia.x-.91f-.25f-1.28f*.5f;
        float extremoIzquierdo=izquierda-1.28f*.5f-.18f-.92f*.5f;
        CasaPlaza(p+new Vector3(derecha,.10f,iglesia.z),2.65f,new Color(.88f,.78f,.54f),true);
        CasaPlaza(p+new Vector3(izquierda,.10f,iglesia.z),1.28f,new Color(.83f,.66f,.37f),false);
        CasaPlaza(p+new Vector3(extremoIzquierdo,.10f,iglesia.z),.92f,new Color(.73f,.38f,.25f),false);
    }

    void CalleCroquis(Vector3 p,Vector3 inicio,Vector3 fin,float anchura)
    {
        var direccion=fin-inicio;
        var calle=PiezaPlaza("Calle del entorno del parque",PrimitiveType.Cube,
            p+(inicio+fin)*.5f+Vector3.up*.022f,new Vector3(anchura,.025f,direccion.magnitude),new Color(.45f,.46f,.43f));
        calle.transform.rotation=Quaternion.LookRotation(direccion,Vector3.up);
    }

    void CallesDelCroquis(Vector3 p)
    {
        // Solo el entorno confirmado; el resto del pueblo se completará por sectores.
        CalleCroquis(p,new Vector3(-3.6f,0,-2.24f),new Vector3(3.35f,0,-2.24f),.65f);
        CalleCroquis(p,new Vector3(-2.72f,0,-2.55f),new Vector3(-2.72f,0,2.17f),.63f);
        CalleCroquis(p,new Vector3(2.72f,0,-2.55f),new Vector3(2.72f,0,2.17f),.63f);
        CalleCroquis(p,new Vector3(-2.72f,0,-2.24f),new Vector3(-2.95f,0,-2.95f),.63f);
        CalleCroquis(p,new Vector3(2.72f,0,-2.24f),new Vector3(3.10f,0,-3.25f),.63f);
        foreach(float x in new[]{-2.40f,2.40f})
            BloqueFachada("Acera lateral del parque",p+new Vector3(x,.039f,0),new Vector3(.18f,.055f,3.65f),new Color(.72f,.70f,.63f));
        BloqueFachada("Acera frontal del parque",p+new Vector3(0,.039f,-1.93f),new Vector3(4.96f,.055f,.20f),new Color(.72f,.70f,.63f));
    }
}

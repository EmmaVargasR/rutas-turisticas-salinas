using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    Transform grupoMuseo;
    readonly Color muroMuseo=new Color(.73f,.75f,.72f);
    readonly Color maderaMuseo=new Color(.31f,.20f,.14f);
    readonly Color cubiertaMuseo=new Color(.57f,.23f,.22f);

    GameObject PiezaMuseo(string pieza,PrimitiveType tipo,Vector3 p,Vector3 tamano,Color color)
    {
        var objeto=Figura(pieza,tipo,p,tamano,color);
        objeto.transform.SetParent(grupoMuseo,false); return objeto;
    }

    void TriMuseo(List<Vector3> v,Vector3 a,Vector3 b,Vector3 c,Vector3 normal)
    {
        v.Add(a);
        if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)>=0) { v.Add(b); v.Add(c); }
        else { v.Add(c); v.Add(b); }
    }

    void MallaMuseo(string pieza,List<Vector3> v,Color color)
    {
        if(v.Count==0)return;
        var indices=new int[v.Count]; for(int i=0;i<indices.Length;i++)indices[i]=i;
        var objeto=Malla(pieza,Vector3.zero,v.ToArray(),indices,color);
        objeto.transform.SetParent(grupoMuseo,false);
    }

    void RotuloMuseo(string contenido,Vector3 p,float tamano,Color color)
    {
        var rotulo=new GameObject(contenido).AddComponent<TextMesh>();
        rotulo.transform.SetParent(grupoMuseo,false); rotulo.transform.localPosition=p;
        rotulo.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        rotulo.fontSize=64; rotulo.characterSize=tamano;
        rotulo.anchor=TextAnchor.MiddleCenter; rotulo.alignment=TextAlignment.Center;
        rotulo.color=color; rotulo.text=contenido;
        rotulo.GetComponent<Renderer>().sharedMaterial=rotulo.font.material;
    }

    void VentanaMuseo(float x)
    {
        PiezaMuseo("Ventana alta · marco de madera",PrimitiveType.Cube,new Vector3(x,.445f,.193f),new Vector3(.30f,.19f,.022f),maderaMuseo);
        PiezaMuseo("Ventana alta · vidrio oscuro",PrimitiveType.Cube,new Vector3(x,.445f,.178f),new Vector3(.27f,.16f,.008f),new Color(.22f,.29f,.27f));
        for(int i=-1;i<=1;i++)PiezaMuseo("Parteluz de ventana",PrimitiveType.Cube,new Vector3(x+i*.068f,.445f,.171f),new Vector3(.009f,.17f,.012f),maderaMuseo);
        PiezaMuseo("Travesaño de ventana",PrimitiveType.Cube,new Vector3(x,.445f,.167f),new Vector3(.28f,.009f,.014f),maderaMuseo);
    }

    void TechoMuseo()
    {
        var a=new Vector3(-.79f,.59f,.105f); var b=new Vector3(.79f,.59f,.105f);
        var c=new Vector3(.79f,.59f,1.13f); var d=new Vector3(-.79f,.59f,1.13f);
        var e=new Vector3(-.28f,.85f,.62f); var f=new Vector3(.28f,.85f,.62f);
        var frontal=new List<Vector3>(); TriMuseo(frontal,a,b,f,Vector3.up); TriMuseo(frontal,a,f,e,Vector3.up);
        MallaMuseo("Cubierta roja · faldón frontal",frontal,cubiertaMuseo);
        var trasero=new List<Vector3>(); TriMuseo(trasero,d,c,f,Vector3.up); TriMuseo(trasero,d,f,e,Vector3.up);
        MallaMuseo("Cubierta roja · faldón posterior",trasero,new Color(.50f,.21f,.20f));
        var lados=new List<Vector3>(); TriMuseo(lados,a,d,e,Vector3.up); TriMuseo(lados,b,c,f,Vector3.up);
        MallaMuseo("Cubierta roja · laterales",lados,new Color(.61f,.27f,.25f));
        foreach(float z in new[]{.105f,1.13f})PiezaMuseo("Borde claro del tejado",PrimitiveType.Cube,new Vector3(0,.58f,z),new Vector3(1.60f,.025f,.025f),muroMuseo);
        // Claraboyas apoyadas sobre el faldón frontal, como en la vista general.
        foreach(float x in new[]{-.29f,.28f}) {
            var marco=PiezaMuseo("Claraboya · marco",PrimitiveType.Cube,new Vector3(x,.745f,.40f),new Vector3(.18f,.012f,.25f),new Color(.76f,.77f,.72f));
            marco.transform.localRotation=Quaternion.Euler(-27,0,0);
            var cristal=PiezaMuseo("Claraboya · cristal",PrimitiveType.Cube,new Vector3(x,.754f,.396f),new Vector3(.145f,.006f,.215f),new Color(.52f,.63f,.64f));
            cristal.transform.localRotation=marco.transform.localRotation;
        }
        PiezaMuseo("Conducto oscuro del tejado",PrimitiveType.Cylinder,new Vector3(-.48f,.89f,.70f),new Vector3(.025f,.17f,.025f),new Color(.13f,.14f,.13f));
        PiezaMuseo("Remate del conducto",PrimitiveType.Cylinder,new Vector3(-.48f,1.064f,.70f),new Vector3(.037f,.008f,.037f),new Color(.13f,.14f,.13f));
    }

    void GaleriasMuseo()
    {
        // Ala izquierda elevada y planta baja abierta que aparecen en la primera foto.
        PiezaMuseo("Ala izquierda · cerramiento",PrimitiveType.Cube,new Vector3(-.925f,.43f,.62f),new Vector3(.45f,.26f,.80f),new Color(.72f,.65f,.45f));
        PiezaMuseo("Ala izquierda · cubierta",PrimitiveType.Cube,new Vector3(-.925f,.575f,.62f),new Vector3(.52f,.025f,.91f),new Color(.77f,.76f,.66f));
        foreach(float x in new[]{-1.10f,-.75f})foreach(float z in new[]{.25f,.98f})
            PiezaMuseo("Pilar de planta baja",PrimitiveType.Cube,new Vector3(x,.15f,z),new Vector3(.035f,.30f,.035f),muroMuseo);
        for(int i=0;i<5;i++)PiezaMuseo("Paneles del ala izquierda",PrimitiveType.Cube,new Vector3(-1.157f,.43f,.28f+i*.17f),new Vector3(.012f,.23f,.008f),new Color(.57f,.49f,.32f));
        // Galería cubierta a la derecha, con baranda y soportes claros.
        PiezaMuseo("Galería · forjado",PrimitiveType.Cube,new Vector3(.97f,.30f,.63f),new Vector3(.53f,.04f,.86f),muroMuseo);
        foreach(float x in new[]{.74f,1.20f})foreach(float z in new[]{.23f,1.04f}) {
            PiezaMuseo("Galería · soporte inferior",PrimitiveType.Cube,new Vector3(x,.14f,z),new Vector3(.025f,.28f,.025f),muroMuseo);
            PiezaMuseo("Galería · poste superior",PrimitiveType.Cube,new Vector3(x,.445f,z),new Vector3(.024f,.27f,.024f),muroMuseo);
        }
        var techo=PiezaMuseo("Galería · cubierta roja",PrimitiveType.Cube,new Vector3(.98f,.61f,.64f),new Vector3(.63f,.025f,1.04f),cubiertaMuseo);
        techo.transform.localRotation=Quaternion.Euler(-6,0,0);
        PiezaMuseo("Galería · pasamanos frontal",PrimitiveType.Cube,new Vector3(.97f,.425f,.20f),new Vector3(.53f,.018f,.018f),maderaMuseo);
        for(int i=0;i<9;i++)PiezaMuseo("Galería · balaustre frontal",PrimitiveType.Cube,new Vector3(.74f+i*.058f,.365f,.20f),new Vector3(.010f,.12f,.01f),muroMuseo);
        PiezaMuseo("Galería · pasamanos lateral",PrimitiveType.Cube,new Vector3(1.22f,.425f,.63f),new Vector3(.018f,.018f,.86f),maderaMuseo);
        for(int i=0;i<13;i++)PiezaMuseo("Galería · balaustre lateral",PrimitiveType.Cube,new Vector3(1.22f,.365f,.24f+i*.065f),new Vector3(.01f,.12f,.01f),muroMuseo);
    }

    void BancoChoza(Vector3 p,float largo)
    {
        PiezaMuseo("Banca de la choza · asiento",PrimitiveType.Cube,p+Vector3.up*.09f,new Vector3(largo,.025f,.12f),new Color(.43f,.34f,.23f));
        foreach(float x in new[]{-.35f*largo,.35f*largo})PiezaMuseo("Banca de la choza · pata",PrimitiveType.Cube,p+new Vector3(x,.04f,0),new Vector3(.035f,.08f,.09f),maderaMuseo);
        PiezaMuseo("Banca de la choza · tabla central",PrimitiveType.Cube,p+new Vector3(0,.04f,0),new Vector3(largo,.025f,.025f),maderaMuseo);
    }

    void ChozaDeSal()
    {
        // Izquierda mirando de frente a la entrada: posición confirmada por la usuaria.
        var centro=new Vector3(-1.82f,0,.48f);
        var choza=new GameObject("Choza de elaboración de sal · izquierda del museo").transform;
        choza.SetParent(grupoMuseo,false); choza.localPosition=centro;
        int primerHijo=grupoMuseo.childCount;
        var muros=new List<Vector3>(); var juntas=new List<Vector3>();
        const int segmentos=96;
        for(int i=0;i<segmentos;i++) {
            float a=i*2*Mathf.PI/segmentos,b=(i+1)*2*Mathf.PI/segmentos;
            if(Mathf.Abs(Mathf.DeltaAngle((a+b)*.5f*Mathf.Rad2Deg,270))<24)continue;
            var n=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)); var n2=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            var p=centro+n*.33f; var q=centro+n2*.33f;
            TriMuseo(muros,p,q,q+Vector3.up*.32f,n); TriMuseo(muros,p,q+Vector3.up*.32f,p+Vector3.up*.32f,n);
            for(int j=1;j<=3;j++) {
                var h=Vector3.up*(j*.075f);
                var jp=p+h+n*.001f; var jq=q+h+n2*.001f;
                TriMuseo(juntas,jp,jq,jq+Vector3.up*.003f,n);
                TriMuseo(juntas,jp,jq+Vector3.up*.003f,jp+Vector3.up*.003f,n);
            }
        }
        MallaMuseo("Choza · muros de tierra oscuros",muros,new Color(.31f,.29f,.24f));
        MallaMuseo("Choza · juntas de los muros",juntas,new Color(.24f,.23f,.20f));
        PiezaMuseo("Choza · interior en sombra",PrimitiveType.Cylinder,centro+Vector3.up*.012f,new Vector3(.64f,.012f,.64f),new Color(.18f,.17f,.14f));
        var perfil=new[]{new Vector2(.025f,.78f),new Vector2(.13f,.76f),new Vector2(.26f,.67f),new Vector2(.36f,.53f),new Vector2(.43f,.38f),new Vector2(.46f,.30f)};
        var tonos=new[]{new Color(.55f,.51f,.40f),new Color(.61f,.56f,.44f),new Color(.58f,.54f,.43f),new Color(.65f,.60f,.47f)};
        var paja=new List<Vector3>[tonos.Length]; for(int i=0;i<paja.Length;i++)paja[i]=new List<Vector3>();
        for(int i=0;i<segmentos;i++) {
            float a=i*2*Mathf.PI/segmentos,b=(i+1)*2*Mathf.PI/segmentos;
            var n=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)); var n2=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            int tono=(i*7+i/5)%tonos.Length;
            TriMuseo(paja[tono],centro+Vector3.up*.79f,
                centro+n*perfil[0].x+Vector3.up*perfil[0].y,
                centro+n2*perfil[0].x+Vector3.up*perfil[0].y,Vector3.up);
            for(int j=1;j<perfil.Length;j++) {
                var p=centro+n*perfil[j-1].x+Vector3.up*perfil[j-1].y;
                var q=centro+n2*perfil[j-1].x+Vector3.up*perfil[j-1].y;
                var r=centro+n2*perfil[j].x+Vector3.up*perfil[j].y;
                var s=centro+n*perfil[j].x+Vector3.up*perfil[j].y;
                TriMuseo(paja[tono],p,q,r,n+Vector3.up); TriMuseo(paja[tono],p,r,s,n+Vector3.up);
            }
            // Flecos de paja con longitudes distintas; evita un borde cortado a regla.
            var ea=centro+n*.46f+Vector3.up*.30f; var eb=centro+n2*.46f+Vector3.up*.30f;
            var fa=ea-Vector3.up*(.035f+.018f*Mathf.Sin(i*2.7f));
            var fb=eb-Vector3.up*(.035f+.018f*Mathf.Sin((i+1)*2.7f));
            TriMuseo(paja[tono],ea,eb,fb,n); TriMuseo(paja[tono],ea,fb,fa,n);
        }
        for(int i=0;i<tonos.Length;i++)MallaMuseo("Choza · hebras del techo de paja "+i,paja[i],tonos[i]);
        PiezaMuseo("Choza · rótulo claro",PrimitiveType.Cube,centro+new Vector3(0,.31f,-.45f),new Vector3(.40f,.085f,.01f),new Color(.86f,.83f,.73f));
        RotuloMuseo("ELABORACIÓN DE SAL",centro+new Vector3(0,.31f,-.458f),.0055f,new Color(.25f,.23f,.19f));
        BancoChoza(new Vector3(-2.17f,0,.02f),.42f); BancoChoza(new Vector3(-1.43f,0,.02f),.38f);
        while(grupoMuseo.childCount>primerHijo)grupoMuseo.GetChild(primerHijo).SetParent(choza,true);
        choza.localScale=new Vector3(1,.82f,1);
    }

    void PatioMuseo()
    {
        PiezaMuseo("Patio del museo y la choza",PrimitiveType.Cube,new Vector3(-.60f,.008f,-.10f),new Vector3(3.70f,.016f,.70f),new Color(.54f,.55f,.50f));
        var adoquines=new List<Vector3>();
        for(int fila=0;fila<5;fila++)for(int col=0;col<27;col++) {
            var centro=new Vector3(-2.34f+col*.13f+(fila%2)*.065f,.018f,-.36f+fila*.12f);
            for(int i=0;i<6;i++) {
                float a=i*2*Mathf.PI/6,b=(i+1)*2*Mathf.PI/6;
                TriMuseo(adoquines,centro,centro+new Vector3(Mathf.Cos(a)*.071f,0,Mathf.Sin(a)*.071f),centro+new Vector3(Mathf.Cos(b)*.071f,0,Mathf.Sin(b)*.071f),Vector3.up);
            }
        }
        MallaMuseo("Adoquines del patio",adoquines,new Color(.66f,.65f,.58f));
        foreach(float x in new[]{-.55f,.52f}) {
            PiezaMuseo("Jardinera junto a la fachada",PrimitiveType.Cube,new Vector3(x,.035f,-.14f),new Vector3(.22f,.07f,.18f),new Color(.47f,.37f,.24f));
            PiezaMuseo("Arbusto de la entrada",PrimitiveType.Sphere,new Vector3(x,.105f,-.14f),new Vector3(.23f,.16f,.19f),new Color(.29f,.45f,.20f));
            for(int i=0;i<4;i++)PiezaMuseo("Flor de la jardinera",PrimitiveType.Sphere,new Vector3(x-.07f+i*.046f,.17f,-.18f),Vector3.one*.025f,new Color(.66f,.24f,.16f));
        }
    }

    void CrearMuseoFotografico(Vector3 p)
    {
        grupoMuseo=new GameObject("Salinas Yuyay · museo y choza según fotografías").transform;
        grupoMuseo.SetParent(raiz,false); grupoMuseo.position=p+Vector3.left*.35f;
        PiezaMuseo("Museo · edificio de dos plantas",PrimitiveType.Cube,new Vector3(0,.28f,.62f),new Vector3(1.38f,.56f,.82f),muroMuseo);
        PiezaMuseo("Museo · zócalo",PrimitiveType.Cube,new Vector3(0,.03f,.199f),new Vector3(1.38f,.06f,.025f),new Color(.38f,.34f,.28f));
        PiezaMuseo("Museo · puerta principal",PrimitiveType.Cube,new Vector3(0,.135f,.187f),new Vector3(.18f,.27f,.025f),new Color(.22f,.18f,.13f));
        PiezaMuseo("Museo · ventilación baja",PrimitiveType.Cube,new Vector3(-.43f,.17f,.189f),new Vector3(.15f,.055f,.025f),new Color(.22f,.27f,.24f));
        foreach(float x in new[]{-.43f,0,.43f})VentanaMuseo(x);
        RotuloMuseo("Salinas Yuyay",new Vector3(0,.31f,.175f),.018f,new Color(.38f,.22f,.18f));
        RotuloMuseo("ENTRADA",new Vector3(0,.275f,.169f),.006f,new Color(.23f,.25f,.20f));
        TechoMuseo(); GaleriasMuseo(); PatioMuseo(); ChozaDeSal();
        grupoMuseo.localScale=new Vector3(.48f,.80f,.48f);
        // La calle está al norte del marcador: la entrada mira hacia ella,
        // con el volumen del museo detrás y la choza a la izquierda del frente.
        grupoMuseo.localRotation=Quaternion.Euler(0,180,0);
    }
}

using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    // Referencias del usuario: plaza pavimentada, bancas, farolas y escenario.
    // Las dimensiones y la distribución son una interpretación a escala de maqueta.
    bool detallePlaza;
    Transform grupoPlaza;
    readonly Color metalPlaza = new Color(.15f,.19f,.18f);
    readonly Color ladrilloPlaza = new Color(.62f,.37f,.31f);

    GameObject PiezaPlaza(string nombrePieza, PrimitiveType tipo, Vector3 p, Vector3 tamano, Color color)
    {
        var objeto=Figura(nombrePieza,tipo,p,tamano,color);
        objeto.transform.SetParent(grupoPlaza,true); return objeto;
    }

    GameObject MallaPlaza(string nombrePieza, Vector3 p, Vector3[] vertices, int[] triangulos, Color color)
    {
        var objeto=Malla(nombrePieza,p,vertices,triangulos,color);
        objeto.transform.SetParent(grupoPlaza,true); return objeto;
    }

    void SegmentoPlaza(string nombrePieza, Vector3 inicio, Vector3 fin, float radio, Color color)
    {
        var direccion=fin-inicio;
        var pieza=PiezaPlaza(nombrePieza,PrimitiveType.Cylinder,(inicio+fin)*.5f,
            new Vector3(radio,direccion.magnitude*.5f,radio),color);
        pieza.transform.rotation=Quaternion.FromToRotation(Vector3.up,direccion);
    }

    void BandaPavimento(Vector3 centro, Vector3 inicio, Vector3 fin)
    {
        var direccion=fin-inicio;
        var banda=PiezaPlaza("Franja diagonal de ladrillo",PrimitiveType.Cube,
            centro+(inicio+fin)*.5f+Vector3.up*.052f,new Vector3(.20f,.008f,direccion.magnitude),ladrilloPlaza);
        banda.transform.rotation=Quaternion.LookRotation(direccion,Vector3.up);
    }

    void JuntasPavimento(Vector3 centro)
    {
        var vertices=new List<Vector3>(); var triangulos=new List<int>();
        for(float x=-2.1f;x<2.2f;x+=.23f)
            CuadroJunta(vertices,triangulos,x,-1.64f,x+.009f,1.64f);
        for(float z=-1.64f;z<1.65f;z+=.23f)
            CuadroJunta(vertices,triangulos,-2.1f,z,2.1f,z+.009f);
        MallaPlaza("Juntas del adoquinado",centro,vertices.ToArray(),triangulos.ToArray(),new Color(.57f,.55f,.51f));
    }

    static void CuadroJunta(List<Vector3> v,List<int> t,float x1,float z1,float x2,float z2)
    {
        int i=v.Count;
        v.AddRange(new[] {new Vector3(x1,.047f,z1),new Vector3(x2,.047f,z1),new Vector3(x2,.047f,z2),new Vector3(x1,.047f,z2)});
        t.AddRange(new[] {i,i+2,i+1,i,i+3,i+2});
    }

    void BancaPlaza(Vector3 centro,float giro)
    {
        var grupo=new GameObject("Banca de la plaza"); grupo.transform.SetParent(grupoPlaza);
        grupo.transform.position=centro; grupo.transform.rotation=Quaternion.Euler(0,giro,0);
        for(int i=0;i<4;i++) {
            var tabla=PiezaPlaza("Listón del asiento",PrimitiveType.Cube,Vector3.zero,new Vector3(.95f,.045f,.07f),metalPlaza);
            tabla.transform.SetParent(grupo.transform,false); tabla.transform.localPosition=new Vector3(0,.29f,-.10f+i*.075f);
        }
        for(int i=0;i<3;i++) {
            var tabla=PiezaPlaza("Listón del respaldo",PrimitiveType.Cube,Vector3.zero,new Vector3(.95f,.06f,.04f),metalPlaza);
            tabla.transform.SetParent(grupo.transform,false); tabla.transform.localPosition=new Vector3(0,.43f+i*.085f,-.14f);
        }
        foreach(float x in new[] {-.34f,.34f}) {
            var pata=PiezaPlaza("Soporte de banca",PrimitiveType.Cube,Vector3.zero,new Vector3(.045f,.30f,.24f),metalPlaza);
            pata.transform.SetParent(grupo.transform,false); pata.transform.localPosition=new Vector3(x,.16f,0);
        }
    }

    void FarolaPlaza(Vector3 p)
    {
        PiezaPlaza("Base de farola",PrimitiveType.Cylinder,p+Vector3.up*.08f,new Vector3(.17f,.08f,.17f),metalPlaza);
        SegmentoPlaza("Poste de farola",p+Vector3.up*.08f,p+Vector3.up*1.48f,.045f,metalPlaza);
        var arco=new[] {new Vector3(0,1.45f,0),new Vector3(.04f,1.64f,0),new Vector3(.22f,1.72f,0),new Vector3(.40f,1.61f,0),new Vector3(.42f,1.40f,0)};
        for(int i=1;i<arco.Length;i++) SegmentoPlaza("Brazo curvo de farola",p+arco[i-1],p+arco[i],.035f,metalPlaza);
        PiezaPlaza("Pantalla de farola",PrimitiveType.Sphere,p+new Vector3(.42f,1.35f,0),new Vector3(.30f,.11f,.30f),new Color(.23f,.40f,.41f));
        PiezaPlaza("Lámpara",PrimitiveType.Sphere,p+new Vector3(.42f,1.28f,0),Vector3.one*.10f,new Color(.92f,.88f,.68f));
    }

    void EscenarioPlaza(Vector3 p)
    {
        var crema=new Color(.84f,.76f,.56f);
        PiezaPlaza("Plataforma del escenario",PrimitiveType.Cube,p+Vector3.up*.10f,new Vector3(1.7f,.18f,1.10f),ladrilloPlaza);
        PiezaPlaza("Pared posterior del escenario",PrimitiveType.Cube,p+new Vector3(0,.64f,.49f),new Vector3(1.6f,1.05f,.12f),crema);
        foreach(float x in new[] {-.74f,.74f})
            PiezaPlaza("Pilar del escenario",PrimitiveType.Cube,p+new Vector3(x,.63f,-.46f),new Vector3(.12f,1.05f,.14f),crema);
        var vertices=new List<Vector3>(); var triangulos=new List<int>();
        const int pasos=10;
        for(int i=0;i<=pasos;i++) {
            float a=Mathf.PI*i/pasos;
            float x=-Mathf.Cos(a)*.91f, y=1.12f+Mathf.Sin(a)*.34f;
            vertices.Add(new Vector3(x,y,-.65f)); vertices.Add(new Vector3(x,y,.65f));
            if(i>0) {int j=(i-1)*2;triangulos.AddRange(new[] {j,j+1,j+2,j+1,j+3,j+2});}
            if(i>0) SegmentoPlaza("Borde rojo de cubierta",p+vertices[(i-1)*2],p+vertices[i*2],.05f,ladrilloPlaza);
        }
        MallaPlaza("Cubierta curva del escenario",p,vertices.ToArray(),triangulos.ToArray(),new Color(.37f,.31f,.27f));
        for(int i=0;i<2;i++)
            PiezaPlaza("Escalón del escenario",PrimitiveType.Cube,p+new Vector3(0,.045f+i*.05f,-.76f+i*.10f),new Vector3(.8f,.07f,.3f),new Color(.65f,.63f,.57f));
    }

    void LetrasSalinas(Vector3 centro)
    {
        var fuente=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Color[] colores={new Color(.92f,.72f,.16f),new Color(.29f,.54f,.28f),new Color(.23f,.46f,.67f),new Color(.80f,.36f,.24f),new Color(.39f,.60f,.35f),new Color(.24f,.54f,.65f),new Color(.76f,.58f,.24f)};
        PiezaPlaza("Base del letrero SALINAS",PrimitiveType.Cube,centro+Vector3.up*.08f,new Vector3(2.15f,.10f,.26f),metalPlaza);
        for(int i=0;i<7;i++) {
            var letra=new GameObject("Letra "+"SALINAS"[i]).AddComponent<TextMesh>();
            letra.transform.SetParent(grupoPlaza); letra.transform.position=centro+new Vector3(-.90f+i*.30f,.43f,-.02f);
            letra.text="SALINAS"[i].ToString(); letra.font=fuente; letra.fontSize=64; letra.characterSize=.063f;
            letra.fontStyle=FontStyle.Bold; letra.anchor=TextAnchor.MiddleCenter; letra.color=colores[i];
            letra.GetComponent<Renderer>().sharedMaterial=fuente.material;
        }
    }

    void CrearPlazaCentral(Vector3 p)
    {
        grupoPlaza=new GameObject("Plaza central — referencia fotográfica").transform;
        grupoPlaza.SetParent(raiz); grupoPlaza.position=p;
        PiezaPlaza("Base rectangular de la plaza",PrimitiveType.Cube,p+new Vector3(0,-.06f,0),new Vector3(4.7f,.12f,3.7f),new Color(.62f,.61f,.55f));
        PiezaPlaza("Pavimento gris y cálido",PrimitiveType.Cube,p+Vector3.up*.017f,new Vector3(4.5f,.05f,3.5f),new Color(.74f,.69f,.61f));
        JuntasPavimento(p);
        BandaPavimento(p,new Vector3(-2.08f,0,-1.60f),new Vector3(2.08f,0,1.60f));
        BandaPavimento(p,new Vector3(-2.08f,0,1.60f),new Vector3(2.08f,0,-1.60f));
        foreach(float z in new[] {-1.73f,1.73f}) PiezaPlaza("Borde de ladrillo",PrimitiveType.Cube,p+new Vector3(0,.035f,z),new Vector3(4.50f,.05f,.12f),ladrilloPlaza);
        foreach(float x in new[] {-2.23f,2.23f}) PiezaPlaza("Borde de ladrillo",PrimitiveType.Cube,p+new Vector3(x,.035f,0),new Vector3(.12f,.05f,3.5f),ladrilloPlaza);
        BancaPlaza(p+new Vector3(-1.25f,.05f,-1.17f),0);
        BancaPlaza(p+new Vector3(1.24f,.05f,-1.17f),0);
        BancaPlaza(p+new Vector3(1.95f,.05f,.05f),-90);
        FarolaPlaza(p+new Vector3(-2.02f,.05f,-1.34f));
        FarolaPlaza(p+new Vector3(.10f,.05f,1.48f));
        EscenarioPlaza(p+new Vector3(1.05f,.05f,.97f));
        LetrasSalinas(p+new Vector3(0,.02f,-1.63f));
        FachadasPlaza(p);
        // El marcador del usuario es el origen del mapa. Norte = +Z.
        grupoPlaza.localScale=new Vector3(.4f,.22f,.4f);
        grupoPlaza.position=p+Vector3.up*.025f;
    }
}

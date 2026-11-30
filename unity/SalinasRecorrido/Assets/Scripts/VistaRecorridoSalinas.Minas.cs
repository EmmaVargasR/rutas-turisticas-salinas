using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    // Interpretación de las cuatro fotografías: sin escala ni orientación medidas.
    // Se conserva el punto geográfico y se modela el detalle alrededor de él.
    Transform grupoMinas;
    struct PozaMinas
    {
        public Vector2 centro, radios;
        public float fase;
        public Color agua;
        public PozaMinas(float x,float z,float rx,float rz,float variacion,Color color)
        { centro=new Vector2(x,z); radios=new Vector2(rx,rz); fase=variacion; agua=color; }
    }

    float AlturaRocaMinas(float x,float z)
    {
        return .025f+.012f*Mathf.PerlinNoise(x*3.1f+12,z*3.1f+8)+.006f*Mathf.Sin(x*2+z*2);
    }

    Vector2 BordePozaMinas(PozaMinas poza,float angulo)
    {
        float r=1+.10f*Mathf.Sin(3*angulo+poza.fase)+.055f*Mathf.Cos(5*angulo-poza.fase);
        // Entrante suave: evita que todas las pozas parezcan círculos perfectos.
        float entrante=Mathf.DeltaAngle(angulo*Mathf.Rad2Deg,320+poza.fase*12)/35;
        r-=.19f*Mathf.Exp(-entrante*entrante);
        return new Vector2(Mathf.Cos(angulo)*poza.radios.x*r,Mathf.Sin(angulo)*poza.radios.y*r);
    }

    void TrianguloMinas(List<Vector3> v,Vector3 a,Vector3 b,Vector3 c)
    {
        v.Add(a);
        if(Vector3.Cross(b-a,c-a).y>=0) { v.Add(b); v.Add(c); }
        else { v.Add(c); v.Add(b); }
    }

    void MallaMinas(string nombreObjeto,List<Vector3> vertices,Color color)
    {
        if(vertices.Count==0)return;
        var indices=new int[vertices.Count];
        for(int i=0;i<indices.Length;i++)indices[i]=i;
        var pieza=Malla(nombreObjeto,Vector3.zero,vertices.ToArray(),indices,color);
        pieza.transform.SetParent(grupoMinas,false);
    }

    void SuperficieMinas()
    {
        // Mosaico de roca de relieve muy bajo. El borde se funde con el terreno.
        var colores=new[] {
            new Color(.60f,.47f,.29f),new Color(.68f,.53f,.29f),
            new Color(.74f,.60f,.36f),new Color(.61f,.59f,.51f),
            new Color(.69f,.66f,.55f),new Color(.77f,.69f,.48f)
        };
        var lotes=new List<Vector3>[colores.Length];
        for(int i=0;i<lotes.Length;i++)lotes[i]=new List<Vector3>();
        const int segmentos=128,anillos=24;
        var puntos=new Vector3[anillos+1,segmentos];
        for(int j=0;j<=anillos;j++)for(int i=0;i<segmentos;i++) {
            float a=i*Mathf.PI*2/segmentos,t=j/(float)anillos;
            a+=.22f*Mathf.Sin(i*2.61f+j*1.73f)*Mathf.PI*2/segmentos;
            if(j>0&&j<anillos)t+=.20f*Mathf.Sin(i*1.41f+j*2.27f)/anillos;
            float borde=1+.065f*Mathf.Sin(a*3)+.045f*Mathf.Cos(a*7+.3f);
            float x=Mathf.Cos(a)*1.40f*t*borde,z=Mathf.Sin(a)*1.02f*t*borde-.08f;
            float h=AlturaRocaMinas(x,z);
            if(j==anillos)h=.006f;
            puntos[j,i]=new Vector3(x,h,z);
        }
        for(int j=0;j<anillos;j++)for(int i=0;i<segmentos;i++) {
            int n=(i+1)%segmentos;
            Vector3 a=puntos[j,i],b=puntos[j+1,i],c=puntos[j+1,n],d=puntos[j,n];
            var centro=(a+b+c+d)*.25f;
            float ruido=Mathf.PerlinNoise(centro.x*2.3f+19,centro.z*2.3f+31);
            int color=ruido<.34f?0:ruido<.43f?1:ruido<.51f?2:ruido<.58f?3:ruido<.66f?4:5;
            TrianguloMinas(lotes[color],a,b,c);
            if(j>0)TrianguloMinas(lotes[color],a,c,d);
        }
        for(int i=0;i<colores.Length;i++)MallaMinas("Costra mineral · tono "+i,lotes[i],colores[i]);
    }

    void CrearPozaMinas(PozaMinas poza,int numero)
    {
        const int segmentos=72;
        var agua=new List<Vector3>(); var orilla=new List<Vector3>();
        var costra=new List<Vector3>(); var transicion=new List<Vector3>();
        Vector3 centro=new Vector3(poza.centro.x,.043f,poza.centro.y);
        for(int i=0;i<segmentos;i++) {
            var a=BordePozaMinas(poza,i*Mathf.PI*2/segmentos);
            var b=BordePozaMinas(poza,(i+1)*Mathf.PI*2/segmentos);
            Vector3 ai=centro+new Vector3(a.x*.91f,0,a.y*.91f);
            Vector3 bi=centro+new Vector3(b.x*.91f,0,b.y*.91f);
            Vector3 am=centro+new Vector3(a.x,.020f,a.y);
            Vector3 bm=centro+new Vector3(b.x,.020f,b.y);
            Vector3 ae=centro+new Vector3(a.x*1.045f,.016f,a.y*1.045f);
            Vector3 be=centro+new Vector3(b.x*1.045f,.016f,b.y*1.045f);
            Vector3 ao=centro+new Vector3(a.x*1.12f,0,a.y*1.12f);
            Vector3 bo=centro+new Vector3(b.x*1.12f,0,b.y*1.12f);
            ao.y=AlturaRocaMinas(ao.x,ao.z)+.002f;
            bo.y=AlturaRocaMinas(bo.x,bo.z)+.002f;
            TrianguloMinas(agua,centro,ai,bi);
            TrianguloMinas(orilla,ai,am,bm); TrianguloMinas(orilla,ai,bm,bi);
            TrianguloMinas(costra,am,ae,be); TrianguloMinas(costra,am,be,bm);
            TrianguloMinas(transicion,ae,ao,bo); TrianguloMinas(transicion,ae,bo,be);
        }
        MallaMinas("Poza "+numero+" · agua salada",agua,poza.agua);
        MallaMinas("Poza "+numero+" · borde ocre",orilla,new Color(.67f,.49f,.23f));
        MallaMinas("Poza "+numero+" · depósito claro",costra,new Color(.83f,.75f,.53f));
        MallaMinas("Poza "+numero+" · roca gris",transicion,new Color(.47f,.46f,.39f));
        var materialAgua=MaterialDe(poza.agua);
        if(materialAgua.HasProperty("_Glossiness"))materialAgua.SetFloat("_Glossiness",.38f);
    }

    void VetaMinas(Vector2[] puntos,float anchura)
    {
        var vertices=new List<Vector3>();
        for(int i=1;i<puntos.Length;i++) {
            var a=puntos[i-1]; var b=puntos[i]; var normal=new Vector2(-(b-a).y,(b-a).x).normalized*anchura*.5f;
            Vector2[] esquinas={a+normal,b+normal,b-normal,a-normal};
            var v=new Vector3[4];
            for(int j=0;j<4;j++)v[j]=new Vector3(esquinas[j].x,AlturaRocaMinas(esquinas[j].x,esquinas[j].y)+.003f,esquinas[j].y);
            TrianguloMinas(vertices,v[0],v[1],v[2]); TrianguloMinas(vertices,v[0],v[2],v[3]);
        }
        MallaMinas("Veta de roca entre pozas",vertices,new Color(.48f,.47f,.39f));
    }

    void VegetacionBordeMinas()
    {
        var hierba=new List<Vector3>();
        // Pajonal disperso en el perímetro, sin inventar senderos ni escaleras.
        for(int i=0;i<18;i++) {
            float a=i*2*Mathf.PI/18;
            var p=new Vector3(Mathf.Cos(a)*1.41f,.012f,Mathf.Sin(a)*1.03f-.08f);
            for(int j=0;j<4;j++) {
                float giro=j*2.4f+i;
                var lado=new Vector3(Mathf.Cos(giro),0,Mathf.Sin(giro))*.012f;
                var punta=p+new Vector3(Mathf.Sin(giro)*.025f,.045f+.015f*Mathf.Sin(i+j),Mathf.Cos(giro)*.025f);
                // Ambas caras para que las briznas sean visibles desde arriba e inclinadas.
                hierba.AddRange(new[]{p-lado,punta,p+lado,p+lado,punta,p-lado});
            }
        }
        MallaMinas("Pajonal seco del borde",hierba,new Color(.62f,.58f,.34f));
    }

    void CrearMinasFotograficas(Vector3 p)
    {
        grupoMinas=new GameObject("Minas · roca y pozas según fotografías").transform;
        grupoMinas.SetParent(raiz,false); grupoMinas.position=p;
        SuperficieMinas();
        var pozas=new[] {
            new PozaMinas(-.48f,.36f,.68f,.34f,.3f,new Color(.87f,.79f,.44f)),
            new PozaMinas(.66f,.31f,.29f,.20f,1.7f,new Color(.67f,.64f,.44f)),
            new PozaMinas(.53f,-.54f,.40f,.24f,2.6f,new Color(.68f,.53f,.25f)),
            new PozaMinas(-.58f,-.61f,.30f,.18f,3.4f,new Color(.74f,.62f,.32f)),
            new PozaMinas(.03f,-.77f,.16f,.09f,1.1f,new Color(.56f,.53f,.43f)),
            new PozaMinas(.35f,.73f,.17f,.10f,4.2f,new Color(.74f,.71f,.52f))
        };
        for(int i=0;i<pozas.Length;i++)CrearPozaMinas(pozas[i],i+1);
        VetaMinas(new[]{new Vector2(-1.22f,-.12f),new Vector2(-.88f,-.20f),new Vector2(-.48f,-.16f),new Vector2(-.16f,-.28f),new Vector2(.02f,-.45f)},.018f);
        VetaMinas(new[]{new Vector2(.05f,.52f),new Vector2(.20f,.28f),new Vector2(.22f,-.02f),new Vector2(.55f,-.13f),new Vector2(.92f,-.23f),new Vector2(1.19f,-.18f)},.025f);
        VegetacionBordeMinas();
    }
}

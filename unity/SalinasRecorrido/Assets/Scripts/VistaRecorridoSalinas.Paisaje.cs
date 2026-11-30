using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    bool vistaPaisaje;
    sealed class LotePaisaje
    {
        public Color color;
        public List<Vector3> vertices=new List<Vector3>();
    }
    readonly Dictionary<string,LotePaisaje> paisaje=new Dictionary<string,LotePaisaje>();

    void TriPaisaje(string nombreLote,Color color,Vector3 a,Vector3 b,Vector3 c,Vector3 normal)
    {
        LotePaisaje lote;
        string baseNombre=nombreLote; int parte=0;
        while(paisaje.TryGetValue(nombreLote,out lote)&&lote.vertices.Count>=60000)nombreLote=baseNombre+" · parte "+(++parte);
        if(!paisaje.TryGetValue(nombreLote,out lote)) { lote=new LotePaisaje{color=color}; paisaje.Add(nombreLote,lote); }
        lote.vertices.Add(a);
        if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)>=0){lote.vertices.Add(b);lote.vertices.Add(c);}
        else {lote.vertices.Add(c);lote.vertices.Add(b);}
    }

    float CimaFarallon(float x,float z) {
        float extremo=Mathf.Pow(Mathf.Abs((x+4.25f)/3.15f),4);
        return 2.72f-.65f*extremo+.17f*Mathf.Sin(x*2.3f)+.11f*Mathf.Cos(z*4.2f+x);
    }

    Material MaterialPaisaje(Color color,bool roca)
    {
        var shader=Shader.Find("Salinas/PaisajeNatural");
        if(shader==null)return MaterialDe(color);
        var material=new Material(shader){color=QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color};
        material.SetFloat("_Roca",roca?1:0); recursos.Add(material); return material;
    }

    void FarallonFotografico()
    {
        // Volumen ilustrativo al norte de la iglesia. No es un modelo de elevación.
        // Su base deja libres las vías guardadas y el sendero del Mirador Don Bosco.
        const int columnas=144,niveles=7;
        var puntos=new Vector3[niveles+1,columnas];
        var roca=new[]{new Color(.40f,.40f,.35f),new Color(.42f,.41f,.35f),new Color(.37f,.39f,.35f),new Color(.43f,.42f,.36f),new Color(.36f,.38f,.34f)};
        for(int j=0;j<=niveles;j++)for(int i=0;i<columnas;i++) {
            float a=i*2*Mathf.PI/columnas,t=j/(float)niveles;
            float estria=.96f+.028f*Mathf.Sin(a*23)+.018f*Mathf.Cos(a*47);
            float radio=estria*(1-.13f*t)+.018f*Mathf.Sin(j*2.1f+a*9);
            float x=-4.25f+Mathf.Cos(a)*3.15f*radio,z=5.45f+Mathf.Sin(a)*1.10f*radio;
            puntos[j,i]=new Vector3(x,t*CimaFarallon(x,z),z);
        }
        for(int i=0;i<columnas;i++)for(int j=0;j<niveles;j++) {
            int n=(i+1)%columnas,tono=(i*7+i/4)%roca.Length;
            var normal=new Vector3(Mathf.Cos(i*2*Mathf.PI/columnas),0,Mathf.Sin(i*2*Mathf.PI/columnas));
            TriPaisaje("Farallón · estrías de roca "+tono,roca[tono],puntos[j,i],puntos[j,n],puntos[j+1,n],normal);
            TriPaisaje("Farallón · estrías de roca "+tono,roca[tono],puntos[j,i],puntos[j+1,n],puntos[j+1,i],normal);
        }
        var centro=new Vector3(-4.25f,CimaFarallon(-4.25f,5.45f),5.45f);
        for(int i=0;i<columnas;i++) {
            int tono=i%3;
            var color=tono==0?new Color(.37f,.45f,.25f):new Color(.40f,.47f,.28f);
            TriPaisaje("Vegetación de la cima "+tono,color,centro,puntos[niveles,i]+Vector3.up*.005f,puntos[niveles,(i+1)%columnas]+Vector3.up*.005f,Vector3.up);
        }
    }

    float AlturaColina(Vector3 centro,Vector2 radios,float altura,float x,float z)
    {
        float r=Mathf.Sqrt(Mathf.Pow((x-centro.x)/radios.x,2)+Mathf.Pow((z-centro.z)/radios.y,2));
        return Mathf.Pow(Mathf.Max(0,1-r*r),1.15f)*altura*(1+.12f*Mathf.Sin((x-centro.x)*4+(z-centro.z)*3));
    }

    void ColinaPaisaje(string nombreColina,Vector3 centro,Vector2 radios,float altura)
    {
        const int lados=64,anillos=16;
        var puntos=new Vector3[anillos+1,lados];
        for(int j=0;j<=anillos;j++)for(int i=0;i<lados;i++) {
            float a=i*2*Mathf.PI/lados,r=j/(float)anillos;
            float x=centro.x+Mathf.Cos(a)*radios.x*r,z=centro.z+Mathf.Sin(a)*radios.y*r;
            puntos[j,i]=new Vector3(x,AlturaColina(centro,radios,altura,x,z)+.004f,z);
        }
        var colores=new[]{new Color(.51f,.61f,.39f),new Color(.53f,.62f,.40f),new Color(.55f,.63f,.42f),new Color(.50f,.60f,.38f)};
        for(int j=0;j<anillos;j++)for(int i=0;i<lados;i++) {
            int n=(i+1)%lados;
            var p=(puntos[j,i]+puntos[j+1,n])*.5f;
            int tono=Mathf.Clamp(Mathf.FloorToInt(Mathf.PerlinNoise(p.x*2+20,p.z*2+8)*colores.Length),0,colores.Length-1);
            bool roca=nombreColina=="Peñón secundario"&&j<11&&Mathf.Sin(i*2*Mathf.PI/lados)<-.2f;
            string lote=nombreColina+(roca?" · roca ":" · ladera ")+tono;
            Color color=roca?new Color(.43f+tono*.015f,.42f+tono*.01f,.34f):colores[tono];
            TriPaisaje(lote,color,puntos[j,i],puntos[j+1,i],puntos[j+1,n],Vector3.up);
            if(j>0)TriPaisaje(lote,color,puntos[j,i],puntos[j+1,n],puntos[j,n],Vector3.up);
        }
    }

    void TroncoPaisaje(Vector3 p,float altura,float radio)
    {
        var color=new Color(.33f,.28f,.20f);
        for(int i=0;i<7;i++) {
            float a=i*2*Mathf.PI/7,b=(i+1)*2*Mathf.PI/7;
            var na=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)); var nb=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            var aa=p+na*radio; var ab=p+nb*radio;
            var ba=p+na*radio*.55f+Vector3.up*altura; var bb=p+nb*radio*.55f+Vector3.up*altura;
            TriPaisaje("Troncos del paisaje",color,aa,ab,bb,na); TriPaisaje("Troncos del paisaje",color,aa,bb,ba,na);
        }
    }

    void ArbolPaisaje(Vector3 p,float altura,int semilla)
    {
        arbolesPaisaje++;
        TroncoPaisaje(p,altura*.73f,altura*.035f);
        var colores=new[]{new Color(.19f,.32f,.21f),new Color(.25f,.37f,.23f),new Color(.29f,.40f,.25f)};
        int tono=semilla%colores.Length; var color=colores[tono];
        if(semilla%3==0) {
            for(int capa=0;capa<3;capa++)for(int i=0;i<9;i++) {
                float a=i*2*Mathf.PI/9,b=(i+1)*2*Mathf.PI/9,radio=altura*(.27f-capa*.05f);
                var centro=p+Vector3.up*(altura*(.30f+capa*.20f));
                TriPaisaje("Coníferas "+tono,color,centro+new Vector3(Mathf.Cos(a)*radio,0,Mathf.Sin(a)*radio),centro+Vector3.up*altura*.43f,centro+new Vector3(Mathf.Cos(b)*radio,0,Mathf.Sin(b)*radio),new Vector3(Mathf.Cos(a),.5f,Mathf.Sin(a)));
            }
        } else {
            var centro=p+Vector3.up*altura*.72f;
            for(int j=0;j<6;j++)for(int i=0;i<10;i++) {
                var v=new Vector3[4];
                for(int k=0;k<4;k++) {
                    float a=(i+(k==1||k==2?1:0))*2*Mathf.PI/10,b=(j+(k>=2?1:0))*Mathf.PI/6;
                    v[k]=centro+new Vector3(Mathf.Cos(a)*Mathf.Sin(b)*altura*.25f,Mathf.Cos(b)*altura*.39f,Mathf.Sin(a)*Mathf.Sin(b)*altura*.23f);
                }
                TriPaisaje("Copas del paisaje "+tono,color,v[0],v[1],v[2],(v[0]+v[1]+v[2])/3-centro);
                TriPaisaje("Copas del paisaje "+tono,color,v[0],v[2],v[3],(v[0]+v[2]+v[3])/3-centro);
            }
        }
    }

    void CrearPaisajeSalinas()
    {
        PrepararRelieveContinuo();
        CrearLaderasContinuas();
        CrearRocasEntornoMinas();
        FarallonFotografico();
        var pieFarallon=new Vector3(-4.25f,0,5.45f);var radiosPie=new Vector2(3.30f,1.30f);
        ColinaPaisaje("Ladera al pie del farallón",pieFarallon,radiosPie,.38f);
        var derecha=new Vector3(4.35f,0,5.75f); var radios=new Vector2(1.10f,.85f);
        ColinaPaisaje("Peñón secundario",derecha,radios,2.40f);
        ColinaPaisaje("Loma occidental",new Vector3(-8.2f,0,5.3f),new Vector2(1.9f,1.3f),.95f);
        for(int i=0;i<52;i++) {
            float x=-7.30f+i*.12f+.09f*Mathf.Sin(i*7.31f),z=4.15f+.25f*Mathf.Sin(i*4.71f)*Mathf.Sin(i*4.71f);
            ArbolPaisaje(new Vector3(x,Mathf.Max(AlturaColina(pieFarallon,radiosPie,.38f,x,z),AlturaRelieve(x,z)),z),.30f+.42f*Mathf.Abs(Mathf.Sin(i*1.7f)),i*7+i/4);
        }
        for(int i=0;i<25;i++) {
            float a=i*2.4f,r=.12f+.60f*Mathf.Sqrt(i/25f);
            float x=-4.25f+Mathf.Cos(a)*3.15f*r,z=5.45f+Mathf.Sin(a)*1.1f*r;
            ArbolPaisaje(new Vector3(x,CimaFarallon(x,z),z),.20f+.30f*Mathf.Abs(Mathf.Sin(i*7.1f)),i+30);
        }
        for(int i=0;i<15;i++) {
            float a=i*2.4f,r=.15f+.65f*Mathf.Abs(Mathf.Sin(i*4.3f));
            float x=derecha.x+Mathf.Cos(a)*radios.x*r,z=derecha.z+Mathf.Sin(a)*radios.y*r;
            ArbolPaisaje(new Vector3(x,Mathf.Max(AlturaColina(derecha,radios,2.4f,x,z),AlturaRelieve(x,z)),z),.28f+.15f*Mathf.Abs(Mathf.Sin(i)),i+50);
        }
        CrearBosquesSalinas();
        CrearArboladoMinas();
        foreach(var par in paisaje) {
            var v=par.Value.vertices;var indices=new int[v.Count];for(int i=0;i<indices.Length;i++)indices[i]=i;
            var objeto=Malla(par.Key,Vector3.zero,v.ToArray(),indices,par.Value.color);
            objeto.GetComponent<Renderer>().sharedMaterial=MaterialPaisaje(par.Value.color,par.Key.Contains("roca")||par.Key.Contains("Troncos"));
        }
        paisaje.Clear();
        Debug.Log("Paisaje de Salinas: "+arbolesPaisaje+" árboles y laderas continuas; caminos y edificios protegidos.");
        var cruz=derecha+Vector3.up*2.56f;
        Figura("Cruz del peñón · referencia fotográfica",PrimitiveType.Cube,cruz,new Vector3(.025f,.30f,.025f),new Color(.33f,.28f,.21f));
        Figura("Travesaño de la cruz",PrimitiveType.Cube,cruz+Vector3.up*.045f,new Vector3(.16f,.022f,.025f),new Color(.33f,.28f,.21f));
    }
}

using System.Collections.Generic;
using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    struct PasoRelieve { public Vector2 a,b; public float radio; }
    readonly List<PasoRelieve> pasosRelieve=new List<PasoRelieve>();
    readonly List<Rect> reservasRelieve=new List<Rect>();
    readonly Dictionary<float,float> bordeNorteRelieve=new Dictionary<float,float>();
    int arbolesPaisaje;

    void LimitesTerreno(out Vector3 minimo,out Vector3 maximo)
    {
        var d=MapaCartograficoSalinas.Instancia.datos;
        minimo=d.minimo.Vector;
        maximo=d.maximo.Vector+Vector3.forward*6;
    }

    void PrepararRelieveContinuo()
    {
        var datos=MapaCartograficoSalinas.Instancia.datos;
        foreach(var m in datos.mallas) {
            if(m.nombre!="calles"&&m.nombre!="senderos"&&m.nombre!="agua")continue;
            // Las cintas cartográficas tienen dos triángulos por segmento.
            for(int i=0;i+5<m.vertices.Length;i+=6) {
                var p=m.vertices;
                var a=new Vector2((p[i].x+p[i+2].x)*.5f,(p[i].z+p[i+2].z)*.5f);
                var b=new Vector2((p[i+1].x+p[i+5].x)*.5f,(p[i+1].z+p[i+5].z)*.5f);
                float radio=Vector2.Distance(new Vector2(p[i].x,p[i].z),new Vector2(p[i+2].x,p[i+2].z))*.5f;
                pasosRelieve.Add(new PasoRelieve{a=a,b=b,radio=radio});
            }
        }
        foreach(var ruta in datos.rutas)for(int i=1;i<ruta.puntos.Length;i++) {
            var a=ruta.puntos[i-1];var b=ruta.puntos[i];
            pasosRelieve.Add(new PasoRelieve{a=new Vector2(a.x,a.z),b=new Vector2(b.x,b.z),radio=.08f});
        }
        if(datos.viviendas!=null)foreach(var casa in datos.viviendas) {
            if(casa.huella==null||casa.huella.Length==0)continue;
            float x0=float.MaxValue,x1=float.MinValue,z0=float.MaxValue,z1=float.MinValue;
            foreach(var p in casa.huella){x0=Mathf.Min(x0,p.x);x1=Mathf.Max(x1,p.x);z0=Mathf.Min(z0,p.z);z1=Mathf.Max(z1,p.z);}
            reservasRelieve.Add(Rect.MinMaxRect(x0-.06f,z0-.06f,x1+.06f,z1+.06f));
        }
        AgregarReservaRelieve(posiciones[2],-1.65f,-.90f,1.72f,2.05f);
        AgregarReservaRelieve(posiciones[4],-1.05f,-.65f,.85f,.35f);
        AgregarReservaRelieve(posiciones[5],-.90f,-.85f,.30f,.25f);
        AgregarReservaRelieve(posiciones[6],-1.62f,-1.22f,1.62f,1.16f);
    }

    void AgregarReservaRelieve(Vector3 p,float x0,float z0,float x1,float z1)
    { reservasRelieve.Add(Rect.MinMaxRect(p.x+x0,p.z+z0,p.x+x1,p.z+z1)); }

    float DespejeRelieve(float x,float z)
    {
        float distancia=50;
        foreach(var r in reservasRelieve) {
            float dx=Mathf.Max(Mathf.Max(r.xMin-x,0),x-r.xMax),dz=Mathf.Max(Mathf.Max(r.yMin-z,0),z-r.yMax);
            if(dx==0&&dz==0)return 0;
            distancia=Mathf.Min(distancia,Mathf.Sqrt(dx*dx+dz*dz));
        }
        var p=new Vector2(x,z);
        foreach(var s in pasosRelieve) {
            var d=s.b-s.a;float t=Mathf.Clamp01(Vector2.Dot(p-s.a,d)/Mathf.Max(.00001f,d.sqrMagnitude));
            distancia=Mathf.Min(distancia,Mathf.Max(0,Vector2.Distance(p,s.a+d*t)-s.radio));
            if(distancia<=0)return 0;
        }
        return distancia;
    }

    float LomaSuave(float x,float z,float cx,float cz,float rx,float rz,float altura)
    {
        float r=Mathf.Pow((x-cx)/rx,2)+Mathf.Pow((z-cz)/rz,2);
        return altura*Mathf.Pow(Mathf.Max(0,1-r),1.4f);
    }

    float RelieveDentroMapa(float x,float z)
    {
        float altura=Mathf.Max(LomaSuave(x,z,-8,4,6,4.8f,1.30f),LomaSuave(x,z,5.7f,4,5.8f,4.2f,1.35f));
        altura=Mathf.Max(altura,LomaSuave(x,z,-1,5,8,3.7f,.85f));
        altura=Mathf.Max(altura,LomaSuave(x,z,-10,-3,4.5f,6,.55f));
        altura=Mathf.Max(altura,LomaSuave(x,z,7,-4,4.5f,5,.60f));
        altura=Mathf.Max(altura,PerfilMontanasMinas(x,z));
        // Franja llana en torno a los caminos, el río y los edificios existentes.
        // El relieve nace gradualmente fuera de ella, sin enterrar el mapa.
        return Mathf.Min(altura,Mathf.Max(0,DespejeRelieve(x,z)-.30f)*.55f);
    }

    float AlturaRelieve(float x,float z)
    {
        float norte=MapaCartograficoSalinas.Instancia.datos.maximo.z;
        if(z<=norte)return RelieveDentroMapa(x,z);
        float pico=1.50f+.65f*Mathf.Pow(Mathf.Sin(x*.29f),2)+.45f*Mathf.Pow(Mathf.Cos(x*.53f),2);
        float borde;
        if(!bordeNorteRelieve.TryGetValue(x,out borde)){borde=RelieveDentroMapa(x,norte);bordeNorteRelieve.Add(x,borde);}
        float t=(z-norte)/2.70f;
        if(t<=1)return Mathf.Lerp(borde,pico,Mathf.SmoothStep(0,1,t));
        return Mathf.Lerp(pico,.65f,Mathf.SmoothStep(0,1,(z-norte-2.70f)/3.3f));
    }

    void CrearLaderasContinuas()
    {
        Vector3 minimo,maximo; LimitesTerreno(out minimo,out maximo);
        const float paso=.20f;
        int nx=Mathf.CeilToInt((maximo.x-minimo.x)/paso),nz=Mathf.CeilToInt((maximo.z-minimo.z)/paso);
        var puntos=new Vector3[nx+1,nz+1];
        for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++) {
            float x=Mathf.Lerp(minimo.x,maximo.x,i/(float)nx),z=Mathf.Lerp(minimo.z,maximo.z,j/(float)nz);
            puntos[i,j]=new Vector3(x,AlturaRelieve(x,z)+.003f,z);
        }
        var color=new Color(.55f,.65f,.44f);
        for(int i=0;i<nx;i++)for(int j=0;j<nz;j++) {
            TriPaisaje("Laderas continuas",color,puntos[i,j],puntos[i+1,j],puntos[i+1,j+1],Vector3.up);
            TriPaisaje("Laderas continuas",color,puntos[i,j],puntos[i+1,j+1],puntos[i,j+1],Vector3.up);
        }
        // El cierre sigue los mismos vértices hasta la superficie de la base.
        // No se superpone con sus laterales: evita huecos, repisas y parpadeos.
        for(int i=0;i<nx;i++) {
            CerrarBordeTerreno(puntos[i,0],puntos[i+1,0],Vector3.back,color);
            CerrarBordeTerreno(puntos[i,nz],puntos[i+1,nz],Vector3.forward,color);
        }
        for(int j=0;j<nz;j++) {
            CerrarBordeTerreno(puntos[0,j],puntos[0,j+1],Vector3.left,color);
            CerrarBordeTerreno(puntos[nx,j],puntos[nx,j+1],Vector3.right,color);
        }
    }

    void CerrarBordeTerreno(Vector3 a,Vector3 b,Vector3 normal,Color color)
    {
        var bajoA=new Vector3(a.x,-.01f,a.z);
        var bajoB=new Vector3(b.x,-.01f,b.z);
        TriPaisaje("Borde continuo del terreno",color,a,b,bajoB,normal);
        TriPaisaje("Borde continuo del terreno",color,a,bajoB,bajoA,normal);
    }

    void CopaEucalipto(Vector3 centro,Vector3 radios,int tono)
    {
        var colores=new[]{new Color(.27f,.39f,.29f),new Color(.31f,.43f,.31f),new Color(.23f,.36f,.27f)};
        for(int j=0;j<4;j++)for(int i=0;i<8;i++) {
            var v=new Vector3[4];
            for(int k=0;k<4;k++) {
                float a=(i+(k==1||k==2?1:0))*2*Mathf.PI/8,b=(j+(k>=2?1:0))*Mathf.PI/4;
                v[k]=centro+new Vector3(Mathf.Cos(a)*Mathf.Sin(b)*radios.x,Mathf.Cos(b)*radios.y,Mathf.Sin(a)*Mathf.Sin(b)*radios.z);
            }
            TriPaisaje("Eucaliptos · copas "+tono,colores[tono],v[0],v[1],v[2],(v[0]+v[1]+v[2])/3-centro);
            TriPaisaje("Eucaliptos · copas "+tono,colores[tono],v[0],v[2],v[3],(v[0]+v[2]+v[3])/3-centro);
        }
    }

    void EucaliptoPaisaje(Vector3 p,float altura,int semilla)
    {
        arbolesPaisaje++;
        TroncoPaisaje(p,altura*.89f,altura*.019f);
        for(int i=0;i<3;i++) {
            float a=semilla+i*2.4f;
            var centro=p+new Vector3(Mathf.Cos(a)*altura*.09f,altura*(.76f+i*.08f),Mathf.Sin(a)*altura*.09f);
            CopaEucalipto(centro,new Vector3(altura*.14f,altura*.18f,altura*.13f),(semilla+i)%3);
        }
    }

    float SemillaBosque(int i,float fase) { return Mathf.Abs(Mathf.Sin(i*12.9898f+fase)*437.585f)%1; }

    void BosqueSalinas(Rect zona,int candidatos,int semilla,float alturaMin,float alturaMax)
    {
        for(int i=0;i<candidatos;i++) {
            float x=Mathf.Lerp(zona.xMin,zona.xMax,SemillaBosque(i+semilla,1.7f));
            float z=Mathf.Lerp(zona.yMin,zona.yMax,SemillaBosque(i+semilla,8.3f));
            if(z<=MapaCartograficoSalinas.Instancia.datos.maximo.z&&DespejeRelieve(x,z)<.18f)continue;
            float altura=Mathf.Lerp(alturaMin,alturaMax,SemillaBosque(i+semilla,3.1f));
            float y=AlturaRelieve(x,z);
            if(x>3.15f&&x<5.55f&&z>4.8f&&z<6.7f)y=Mathf.Max(y,AlturaColina(new Vector3(4.35f,0,5.75f),new Vector2(1.10f,.85f),2.4f,x,z));
            var p=new Vector3(x,y,z);
            if((i+semilla)%4!=0)EucaliptoPaisaje(p,altura,i+semilla);
            else ArbolPaisaje(p,altura,i+semilla);
        }
    }

    void CrearBosquesSalinas()
    {
        // Bosque de fondo inmediato, dejando libre la fachada de la iglesia.
        BosqueSalinas(Rect.MinMaxRect(-1.15f,2.18f,3.0f,4.25f),150,101,.55f,1.18f);
        BosqueSalinas(Rect.MinMaxRect(-10.5f,1.5f,-7.0f,6.3f),45,301,.45f,.95f);
        BosqueSalinas(Rect.MinMaxRect(3.25f,4.8f,6.2f,7.0f),45,501,.45f,.95f);
        BosqueSalinas(Rect.MinMaxRect(-11.5f,7.2f,8.8f,10.2f),115,701,.50f,1.0f);
    }
}

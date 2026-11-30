using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    // Interpretación del paisaje de las fotografías; no son elevaciones medidas.
    float PerfilMontanasMinas(float x,float z)
    {
        var p=posiciones[6]; x-=p.x; z-=p.z;
        float h=LomaSuave(x,z,-5,1.2f,2.5f,3.2f,2.65f);
        h=Mathf.Max(h,LomaSuave(x,z,-1.9f,3.8f,3.2f,2.3f,2.15f));
        h=Mathf.Max(h,LomaSuave(x,z,5.7f,-2.2f,2.7f,2.5f,1.75f));
        h=Mathf.Max(h,LomaSuave(x,z,-1,-4.8f,4.4f,1.8f,1.10f));
        return h;
    }

    void CrearRocasEntornoMinas()
    {
        var c=posiciones[6]+new Vector3(-5,0,1.2f);
        const int nx=28,nz=35;
        var v=new Vector3[nx+1,nz+1];
        for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++) {
            float x=c.x-2.5f+i*5f/nx,z=c.z-3.2f+j*6.4f/nz;
            v[i,j]=new Vector3(x,AlturaRelieve(x,z)+.009f,z);
        }
        for(int i=0;i<nx;i++)for(int j=0;j<nz;j++) {
            var a=v[i,j];var b=v[i+1,j];var d=v[i,j+1];var e=v[i+1,j+1];
            float pendiente=Mathf.Max(Mathf.Abs(b.y-a.y)/(5f/nx),Mathf.Abs(d.y-a.y)/(6.4f/nz));
            if(a.y<.95f||pendiente<.62f||a.z>c.z+.40f)continue;
            float tono=Mathf.PerlinNoise(a.x*3+20,a.z*3+30)*.06f;
            var color=new Color(.40f+tono,.41f+tono,.34f+tono);
            TriPaisaje("Minas · roca expuesta",color,a,b,e,Vector3.up);
            TriPaisaje("Minas · roca expuesta",color,a,e,d,Vector3.up);
        }
    }

    void CrearArboladoMinas()
    {
        var p=posiciones[6];
        int antes=arbolesPaisaje;
        // Grupos irregulares, con claros alrededor de las vertientes y del acceso.
        BosqueSalinas(Rect.MinMaxRect(p.x-7,p.z-1.5f,p.x-3.1f,p.z+4.5f),70,901,.35f,.78f);
        BosqueSalinas(Rect.MinMaxRect(p.x-3.7f,p.z+2.1f,p.x+1.7f,p.z+5.8f),65,1101,.40f,.90f);
        BosqueSalinas(Rect.MinMaxRect(p.x+3.5f,p.z-4.1f,p.x+7.1f,p.z+.3f),45,1301,.30f,.70f);
        BosqueSalinas(Rect.MinMaxRect(p.x-4.7f,p.z-5.6f,p.x+2,p.z-3.5f),35,1501,.25f,.60f);
        Debug.Log("Entorno de las minas: "+(arbolesPaisaje-antes)+" árboles nuevos; pozas, río y accesos despejados.");
    }
}

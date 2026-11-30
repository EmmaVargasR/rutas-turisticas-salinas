using UnityEngine;

public sealed partial class VistaRecorridoSalinas
{
    bool vistaSuperior;
    Vector3 CentroMapa()
    {
        var d=MapaCartograficoSalinas.Instancia.datos;
        // Incluye las cimas al acercar la vista general, sin perder las minas.
        return (d.minimo.Vector+d.maximo.Vector)*.5f+Vector3.forward*1.5f;
    }
    void CrearBaseCartografica()
    {
        var datos=MapaCartograficoSalinas.Instancia.datos;
        Vector3 minimo,maximo; LimitesTerreno(out minimo,out maximo);
        var centro=(minimo+maximo)*.5f;
        var tamano=maximo-minimo;
        var suelo=Figura("Base cartográfica de Salinas",PrimitiveType.Cube,centro+Vector3.down*.16f,new Vector3(tamano.x,.30f,tamano.z),new Color(.55f,.65f,.44f));
        suelo.GetComponent<Renderer>().sharedMaterial=MaterialPaisaje(new Color(.55f,.65f,.44f),false);
        foreach(var m in datos.mallas) {
            var v=new Vector3[m.vertices.Length];for(int i=0;i<v.Length;i++)v[i]=m.vertices[i].Vector;
            Color color;
            string tipo=m.nombre.Split(new[]{"__"},System.StringSplitOptions.None)[0];
            switch(tipo) {
                case "calles":color=new Color(.78f,.78f,.70f);break;
                case "senderos":color=new Color(.73f,.66f,.50f);break;
                case "accesos_aproximados":color=new Color(.70f,.59f,.40f);break;
                case "agua":color=new Color(.18f,.48f,.61f);break;
                case "ribera":color=new Color(.67f,.64f,.48f);break;
                case "paredes":color=new Color(.80f,.77f,.64f);break;
                default:color=ColorVivienda(tipo);break;
            }
            Malla("OSM · "+m.nombre,Vector3.zero,v,m.triangulos,color);
        }
    }

    Color ColorVivienda(string tipo)
    {
        var fachadas=new[]{new Color(.84f,.82f,.72f),new Color(.78f,.69f,.48f),new Color(.68f,.69f,.65f),new Color(.73f,.57f,.46f),new Color(.80f,.76f,.62f),new Color(.66f,.72f,.64f),new Color(.78f,.66f,.61f)};
        if(tipo.StartsWith("paredes_")) {
            int indice;
            if(int.TryParse(tipo.Substring(8),out indice))return fachadas[Mathf.Abs(indice)%fachadas.Length];
        }
        switch(tipo) {
            case "cubiertas_teja":return new Color(.54f,.29f,.23f);
            case "cubiertas_zinc":return new Color(.57f,.61f,.59f);
            case "cubiertas_terraza":return new Color(.67f,.66f,.60f);
            case "marcos_0":return new Color(.34f,.23f,.17f);
            case "marcos_1":return new Color(.86f,.85f,.76f);
            case "vidrios":return new Color(.23f,.34f,.35f);
            case "puertas":return new Color(.32f,.25f,.19f);
            case "herrajes":return new Color(.68f,.63f,.40f);
            case "cornisas":return new Color(.77f,.75f,.66f);
            case "zocalos":return new Color(.49f,.46f,.39f);
            case "balcones_suelo":return new Color(.43f,.32f,.23f);
            case "barandas":return new Color(.29f,.24f,.19f);
            default:return new Color(.62f,.40f,.29f);
        }
    }

    void CrearEdificioReferenciado(Vector3 p,bool confites)
    {
        if(!confites) { CrearMuseoFotografico(p); return; }
        // Confites ya tiene una huella cartográfica con fachadas y tejado.
        // Otro bloque inventado en el marcador invadía las calles de la esquina.
    }

    void CrearMinas()
    {
        CrearMinasFotograficas(posiciones[6]);
    }
}

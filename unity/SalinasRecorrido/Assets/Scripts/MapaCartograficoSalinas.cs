using System;
using System.Collections.Generic;
using UnityEngine;

// Datos locales generados de la referencia cartográfica aprobada. Sin consultas en vivo.
public sealed class MapaCartograficoSalinas
{
    [Serializable] public class Punto { public float x,y,z; public Vector3 Vector { get { return new Vector3(x,y,z); } } }
    [Serializable] public class Lugar { public int id; public string nombre,fuente; public Punto punto; }
    [Serializable] public class RutaVisual { public int origen,destino; public Punto[] puntos; }
    [Serializable] public class MallaMapa { public string nombre; public Punto[] vertices; public int[] triangulos; }
    [Serializable] public class Vivienda { public string id; public Punto[] huella; }
    [Serializable] public class Datos { public float origenLat,origenLon,unidadesPorMetro; public Punto minimo,maximo,iglesia; public Lugar[] lugares; public RutaVisual[] rutas; public MallaMapa[] mallas; public Vivienda[] viviendas; public string atribucion; }
    static MapaCartograficoSalinas instancia;
    public static MapaCartograficoSalinas Instancia { get { return instancia??(instancia=new MapaCartograficoSalinas()); } }
    public readonly Datos datos;
    MapaCartograficoSalinas()
    {
        var recurso=Resources.Load<TextAsset>("cartografia-salinas");
        if(recurso==null)throw new InvalidOperationException("Falta la referencia cartográfica local de Salinas.");
        datos=JsonUtility.FromJson<Datos>(recurso.text);
        if(datos==null||datos.mallas==null||datos.lugares==null||datos.rutas==null)
            throw new InvalidOperationException("La referencia cartográfica no es válida.");
    }
    public Dictionary<int,Vector3> Ubicaciones()
    {
        var resultado=new Dictionary<int,Vector3>();
        foreach(var l in datos.lugares)resultado.Add(l.id,l.punto.Vector);
        return resultado;
    }
    public Vector3[] Camino(int origen,int destino)
    {
        if(origen==destino){var p=Ubicaciones()[origen];return new[]{p,p};}
        foreach(var r in datos.rutas) {
            bool invertir=r.origen==destino&&r.destino==origen;
            if(!invertir&&(r.origen!=origen||r.destino!=destino))continue;
            var puntos=new Vector3[r.puntos.Length];
            for(int i=0;i<puntos.Length;i++)puntos[i]=r.puntos[invertir?puntos.Length-1-i:i].Vector;
            return puntos;
        }
        throw new ArgumentException("El mapa no contiene un trazado visual para este tramo.");
    }
}

using System.Collections.Generic;
using UnityEngine;

// Interpolación del trazado visual; el cálculo de rutas turísticas sigue en C++.
public static class TrazadoCroquisSalinas
{
    public static Vector3[] PuntosEntre(int origen,int destino,Dictionary<int,Vector3> posiciones)
    {
        return MapaCartograficoSalinas.Instancia.Camino(origen,destino);
    }

    public static Vector3 Posicion(Vector3[] puntos,float fraccion)
    {
        float longitud=0;
        for(int i=1;i<puntos.Length;i++) longitud+=Vector3.Distance(puntos[i-1],puntos[i]);
        float restante=Mathf.Clamp01(fraccion)*longitud;
        for(int i=1;i<puntos.Length;i++) {
            float segmento=Vector3.Distance(puntos[i-1],puntos[i]);
            if(restante<=segmento && segmento>0)
                return Vector3.Lerp(puntos[i-1],puntos[i],restante/segmento);
            restante-=segmento;
        }
        return puntos[puntos.Length-1];
    }
}

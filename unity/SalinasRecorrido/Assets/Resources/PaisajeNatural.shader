Shader "Salinas/PaisajeNatural"
{
    Properties {
        _Color ("Color", Color) = (0.5,0.6,0.4,1)
        _Roca ("Roca", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        fixed4 _Color;
        float _Roca;
        struct Input { float3 worldPos; };
        float hash31(float3 p) { return frac(sin(dot(p,float3(127.1,311.7,74.7)))*43758.5453); }
        float ruido(float3 p) {
            float3 i=floor(p),f=frac(p); f=f*f*(3-2*f);
            return lerp(lerp(lerp(hash31(i),hash31(i+float3(1,0,0)),f.x),lerp(hash31(i+float3(0,1,0)),hash31(i+float3(1,1,0)),f.x),f.y),
                        lerp(lerp(hash31(i+float3(0,0,1)),hash31(i+float3(1,0,1)),f.x),lerp(hash31(i+float3(0,1,1)),hash31(i+float3(1,1,1)),f.x),f.y),f.z);
        }
        void surf(Input IN,inout SurfaceOutputStandard o) {
            float3 p=IN.worldPos;
            float fino=ruido(p*58),medio=ruido(p*16),amplio=ruido(p*3.3);
            float variacion=.84+.18*medio+.10*fino+.08*amplio;
            float vetas=ruido(float3(p.x*45,p.y*2.2,p.z*45));
            variacion*=lerp(1,.85+.24*vetas,saturate(_Roca));
            o.Albedo=_Color.rgb*variacion;
            o.Metallic=0;
            o.Smoothness=.045;
            o.Alpha=1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}

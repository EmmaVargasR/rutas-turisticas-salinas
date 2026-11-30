using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class ExportarWeb
{
    const string Pendiente="Salinas.ExportarWebPendiente";
    const string Escena="Assets/Scenes/RecorridoSalinas.unity";
    static ExportarWeb() {
        EditorApplication.delayCall+=Reanudar;
        EditorApplication.update+=RevisarSolicitudLocal;
    }

    static double proximaRevision;
    static void RevisarSolicitudLocal()
    {
        if(EditorApplication.timeSinceStartup<proximaRevision)return;
        proximaRevision=EditorApplication.timeSinceStartup+1;
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||
           EditorApplication.isPlayingOrWillChangePlaymode||BuildPipeline.isBuildingPlayer)return;
        string solicitud=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../build/unity-web.solicitud"));
        if(!File.Exists(solicitud)||File.ReadAllText(solicitud).Trim()!="exportar-salinas-web")return;
        // Solicitud explícita del script local; se consume una sola vez.
        File.Delete(solicitud);
        Exportar();
    }

    [MenuItem("Salinas/Exportar para navegador")]
    public static void Exportar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Detén Play antes de exportar.");
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
            throw new InvalidOperationException("Falta el módulo Web Build Support de esta versión de Unity.");
        Configurar();
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL) {
            SessionState.SetBool(Pendiente,true);
            if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL,BuildTarget.WebGL)) {
                SessionState.SetBool(Pendiente,false);
                throw new InvalidOperationException("No se pudo activar la plataforma Web.");
            }
            EditorApplication.delayCall+=Reanudar;
            return;
        }
        Construir();
    }

    static void Reanudar()
    {
        if(!SessionState.GetBool(Pendiente,false))return;
        if(EditorApplication.isCompiling||EditorApplication.isUpdating) {
            EditorApplication.delayCall+=Reanudar; return;
        }
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)return;
        SessionState.SetBool(Pendiente,false);
        Construir();
    }

    static void Configurar()
    {
        if(!File.Exists(Escena))throw new FileNotFoundException("Falta la escena del recorrido.",Escena);
        var muestra=Resources.Load<TextAsset>("ruta-ejemplo");
        if(muestra==null)throw new InvalidOperationException("Falta la ruta de ejemplo.");
        RecorridoSalinas.LeerRuta(muestra.text);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Escena,true)};
        PlayerSettings.companyName="Salinas Viva";
        PlayerSettings.productName="SalinasRecorrido";
        // La búsqueda ocurre en la página, fuera del canvas de Unity.
        PlayerSettings.runInBackground=true;
        PlayerSettings.WebGL.template="PROJECT:Salinas";
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.dataCaching=true;
        PlayerSettings.WebGL.initialMemorySize=128;
        PlayerSettings.WebGL.maximumMemorySize=512;
        PlayerSettings.WebGL.exceptionSupport=WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        // Los materiales se crean en ejecución. Sus shaders necesitan una
        // referencia en Resources para sobrevivir al stripping de la exportación.
        const string carpeta="Assets/Resources/MaterialesWeb";
        if(!AssetDatabase.IsValidFolder(carpeta))AssetDatabase.CreateFolder("Assets/Resources","MaterialesWeb");
        ConservarShader(carpeta+"/Edificios.mat","Standard");
        ConservarShader(carpeta+"/Recorrido.mat","Sprites/Default");
        AssetDatabase.SaveAssets();
    }

    static void ConservarShader(string ruta,string nombre)
    {
        if(AssetDatabase.LoadAssetAtPath<Material>(ruta)!=null)return;
        var shader=Shader.Find(nombre);
        if(shader==null)throw new InvalidOperationException("No se encuentra el shader "+nombre);
        AssetDatabase.CreateAsset(new Material(shader),ruta);
    }

    [Serializable] class Informe
    {
        public string resultado,fechaUtc,unity,carpeta;
        public long bytes;
        public double segundos;
        public int errores,avisos;
    }

    static void Construir()
    {
        Configurar();
        string salida=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../build/unity-web"));
        Directory.CreateDirectory(salida);
        Debug.Log("SALINAS_WEB_INICIO: exportando la escena para navegador.");
        var reporte=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Escena},locationPathName=salida,
            target=BuildTarget.WebGL,options=BuildOptions.None
        });
        var resumen=reporte.summary;
        var informe=new Informe {
            resultado=resumen.result.ToString(),fechaUtc=DateTime.UtcNow.ToString("O"),
            unity=Application.unityVersion,carpeta="build/unity-web",bytes=(long)resumen.totalSize,
            segundos=resumen.totalTime.TotalSeconds,errores=(int)resumen.totalErrors,avisos=(int)resumen.totalWarnings
        };
        File.WriteAllText(Path.Combine(Directory.GetParent(salida).FullName,"unity-web-informe.json"),JsonUtility.ToJson(informe,true));
        if(resumen.result!=BuildResult.Succeeded)
            throw new InvalidOperationException("La exportación Web no terminó correctamente: "+resumen.result);
        Debug.Log("SALINAS_WEB_OK: build/unity-web · "+resumen.totalSize+" bytes · "+resumen.totalTime);
    }
}

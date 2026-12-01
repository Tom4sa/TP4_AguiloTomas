using System.IO;
using UnityEditor;
using UnityEngine;

// Herramienta de editor: reduce el peso de la build Web.
// Poner en Assets/Editor/. Aparece el menu "RPG/4 - Reducir peso de la build".
public static class RPGReduceSize
{
    [MenuItem("RPG/4 - Reducir peso de la build")]
    static void Reduce()
    {
        int tex = 0, aud = 0, mod = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            // Texturas: maximo 1024 px y compresion (solo las propias del proyecto, no TextMesh Pro)
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Models", "Assets/Prefabs", "Assets/Resources", "Assets/Audio" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                imp.maxTextureSize = 1024;
                imp.isReadable = false;
                imp.crunchedCompression = false;
                imp.textureCompression = TextureImporterCompression.Compressed;
                var web = imp.GetPlatformTextureSettings("WebGL");
                web.overridden = true;
                web.maxTextureSize = 1024;
                web.textureCompression = TextureImporterCompression.Compressed;
                imp.SetPlatformTextureSettings(web);
                imp.SaveAndReimport();
                tex++;
            }

            // Audio: Vorbis comprimido, mono
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.StartsWith("Assets/")) continue;
                var imp = AssetImporter.GetAtPath(path) as AudioImporter;
                if (imp == null) continue;
                imp.forceToMono = true;
                var s = new AudioImporterSampleSettings
                {
                    loadType = AudioClipLoadType.CompressedInMemory,
                    compressionFormat = AudioCompressionFormat.Vorbis,
                    quality = 0.4f,
                    sampleRateSetting = AudioSampleRateSetting.OptimizeSampleRate
                };
                imp.SetOverrideSampleSettings("WebGL", s);
                imp.SaveAndReimport();
                aud++;
            }

            // Modelos: comprimir mallas; los FBX de animacion (con "@") no importan materiales
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null) continue;
                imp.meshCompression = ModelImporterMeshCompression.Medium;
                imp.isReadable = false;
                imp.importBlendShapes = false;
                if (Path.GetFileNameWithoutExtension(path).Contains("@"))
                    imp.materialImportMode = ModelImporterMaterialImportMode.None;
                imp.SaveAndReimport();
                mod++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        EditorUtility.DisplayDialog("RPG",
            "Listo.\nTexturas: " + tex + "\nAudios: " + aud + "\nModelos: " + mod +
            "\n\nAhora volve a hacer la build en una carpeta nueva y vacia.", "OK");
    }
}

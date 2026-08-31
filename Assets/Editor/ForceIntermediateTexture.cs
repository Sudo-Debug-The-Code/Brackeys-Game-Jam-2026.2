using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class ForceIntermediateTexture
{
    [MenuItem("Tools/VNTG/Force Intermediate Texture")]
    private static void Apply()
    {
        UniversalRendererData renderer = Selection.activeObject as UniversalRendererData;
        if (renderer == null) { Debug.LogError("Select PC_Renderer first."); return; }
        renderer.intermediateTextureMode = IntermediateTextureMode.Always;
        EditorUtility.SetDirty(renderer);
        AssetDatabase.SaveAssets();
        Debug.Log("Intermediate Texture forced to Always on " + renderer.name);
    }
}
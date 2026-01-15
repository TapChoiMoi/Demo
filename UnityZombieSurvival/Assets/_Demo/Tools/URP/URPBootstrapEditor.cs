using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Demo.Tools.URP
{
    public static class URPBootstrapEditor
    {
        [MenuItem("Demo/Setup/Assign URP Pipeline")]
        public static void AssignPipeline()
        {
            var asset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(asset, "Assets/_Demo/Tools/URP/DemoURP.asset");
                AssetDatabase.SaveAssets();
            }
            GraphicsSettings.renderPipelineAsset = asset;
            QualitySettings.renderPipeline = asset;
        }
    }
}


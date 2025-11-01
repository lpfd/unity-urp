using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.IO;

namespace Leap.Forward
{
    public class RenderWithCustomShaderTool : EditorWindow
    {
        private Camera targetCamera;
        private CustomRenderPipelineAsset overridePipelineAsset;
        private int resolutionWidth = 1920;
        private int resolutionHeight = 1080;
        private string outputFileName = "OfflineRender.png";

        [MenuItem("Tools/Leap Forward/Render With Custom Shader")]
        public static void ShowWindow()
        {
            GetWindow<RenderWithCustomShaderTool>("Shader Override Renderer");
        }

        private void OnGUI()
        {
            GUILayout.Label("Shader Override Renderer", EditorStyles.boldLabel);

            // 1. Target Camera Selection
            targetCamera = (Camera)EditorGUILayout.ObjectField("Target Camera", targetCamera ?? GetDefaultCamera(), typeof(Camera), true);

            // 2. Custom Pipeline Asset Selection (The selected asset)
            overridePipelineAsset = (CustomRenderPipelineAsset)EditorGUILayout.ObjectField(
                "Override Pipeline Asset",
                overridePipelineAsset ?? AssetDatabase.LoadAssetAtPath<CustomRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath("28d1560b5c49e4441b838a25e1e981c0")),
                typeof(CustomRenderPipelineAsset),
                false
            );

            // 3. Resolution and Output Settings
            resolutionWidth = EditorGUILayout.IntField("Width", resolutionWidth);
            resolutionHeight = EditorGUILayout.IntField("Height", resolutionHeight);
            outputFileName = EditorGUILayout.TextField("Output Filename", outputFileName);

            EditorGUILayout.Space(10);

            if (GUILayout.Button("Render and Save PNG"))
            {
                RenderCameraToPNG();
            }
        }

        private Camera GetDefaultCamera()
        {
            // 2. Check if a GameObject in the scene hierarchy is selected and has a Camera component
            if (Selection.activeGameObject != null)
            {
                Camera selectedCam = Selection.activeGameObject.GetComponent<Camera>();
                if (selectedCam != null)
                {
                    return selectedCam;
                }
            }

            // 3. Fallback to the Main Camera
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                return mainCam;
            }

            return null;
        }

        private void RenderCameraToPNG()
        {
            if (targetCamera == null || overridePipelineAsset == null)
            {
                Debug.LogError("Camera and Override Pipeline Asset must be assigned.");
                return;
            }

            // --- Start Render Process ---

            RenderPipelineAsset originalPipeline = GraphicsSettings.defaultRenderPipeline;
            RenderTexture tempRT = null;

            try
            {
                Debug.Log("Starting offline render with custom shader override...");
                // A. Temporarily assign the custom pipeline
                GraphicsSettings.defaultRenderPipeline = overridePipelineAsset;

                // B. Configure the Render Texture
                tempRT = new RenderTexture(resolutionWidth, resolutionHeight, 24, RenderTextureFormat.ARGB32);
                targetCamera.targetTexture = tempRT;

                // C. Force the camera to render one frame using the new pipeline
                // This is the key step!
                targetCamera.Render();

                // D. Read the pixels from the RenderTexture
                RenderTexture.active = tempRT;
                Texture2D texture2D = new Texture2D(resolutionWidth, resolutionHeight, TextureFormat.RGB24, false);
                texture2D.ReadPixels(new Rect(0, 0, resolutionWidth, resolutionHeight), 0, 0);
                texture2D.Apply();

                // E. Encode and Save
                byte[] bytes = texture2D.EncodeToPNG();
                string path = Path.Combine(Application.dataPath, outputFileName);
                File.WriteAllBytes(path, bytes);
                Debug.Log($"Successfully rendered to: {path}");

                // F. Clean up temporary texture assets
                Object.DestroyImmediate(texture2D);
                AssetDatabase.Refresh();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Rendering failed: {e.Message}");
            }
            finally
            {
                // G. Restore original settings (CRITICAL for editor stability)
                if (tempRT != null)
                {
                    targetCamera.targetTexture = null;
                    RenderTexture.active = null;
                    tempRT.Release();
                    Object.DestroyImmediate(tempRT);
                }
                GraphicsSettings.defaultRenderPipeline = originalPipeline;
            }
        }
    }
}
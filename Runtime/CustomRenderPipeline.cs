using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


// The actual pipeline that gets executed by Unity.
public class CustomRenderPipeline : RenderPipeline
{
    private CustomRenderPass m_CustomPass;

    // Constructor: Takes the override material to set up the pass.
    public CustomRenderPipeline(Material overrideMaterial)
    {
        // Instantiate the custom pass with the shader override material.
        m_CustomPass = new CustomRenderPass(overrideMaterial);
    }

    protected override void Render(ScriptableRenderContext context, List<Camera> cameras)
    {
        foreach (Camera camera in cameras)
        {
            // This is where you can write custom rendering code. Customize this method to customize your SRP.
            // Create and schedule a command to clear the current render target
            var cmd = new CommandBuffer();
            cmd.ClearRenderTarget(true, true, Color.black);
            context.ExecuteCommandBuffer(cmd);
            cmd.Release();

            if (camera.TryGetCullingParameters(out ScriptableCullingParameters cullingParams))
            {
                CullingResults cullingResults = context.Cull(ref cullingParams);
                context.SetupCameraProperties(camera);
                m_CustomPass.ExecutePass(context, cullingResults, camera);
            }

            // Tell the ScriptableRenderContext to tell the graphics API to perform the scheduled commands
            context.Submit();
        }
    }

    // This is the main method where all rendering logic is defined.
    protected override void Render(ScriptableRenderContext context, Camera[] cameras)
    {
        //Debug.Log($"CustomRenderPipeline: Starting Render {cameras.Length} cameras");

        //// 1. Iterate over all active cameras
        //foreach (Camera camera in cameras)
        //{
        //    // Culling Parameters: Gets basic settings for culling (which objects are visible).
        //    ScriptableCullingParameters cullingParams;
        //    if (!camera.TryGetCullingParameters(out cullingParams))
        //    {
        //        continue;
        //    }

        //    // Perform culling to determine visible objects.
        //    CullingResults cullingResults = context.Cull(ref cullingParams);

        //    // Set up the camera properties (projection, view matrices, etc.)
        //    context.SetupCameraProperties(camera);

        //    // --- Pass Execution ---

        //    // Step 1: Setup the necessary data structures for the render pass execution.

        //    // Initialize CameraData (part of the RenderingData struct)
        //    // Note: cameraTargetDescriptor is the correct property name (of type RenderTextureDescriptor).
        //    var cameraData = new CameraData();
        //    cameraData.camera = camera;
        //    cameraData.cameraTargetDescriptor = camera.targetTexture.descriptor;

        //    // Execute the single pass immediately
        //    RenderingData renderingData = new RenderingData
        //    {
        //        cullResults = cullingResults,
        //        cameraData = cameraData
        //    };
        //    m_CustomPass.ExecutePass(context, ref renderingData);

        //    // Step 2: Final cleanup and submission.
        //    context.Submit();
        //}
    }
}

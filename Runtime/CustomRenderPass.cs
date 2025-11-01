using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CustomRenderPass : ScriptableRenderPass
{
    private readonly Material m_OverrideMaterial;
    // Standard URP LightMode Tag for rendering opaque objects
    private readonly ShaderTagId m_ShaderTagId = new ShaderTagId("UniversalForward");
    private readonly FilteringSettings m_FilteringSettings = new FilteringSettings(RenderQueueRange.all); //RenderQueueRange.opaque

    public CustomRenderPass(Material overrideMaterial)
    {
        m_OverrideMaterial = overrideMaterial;
        // Setting the event allows this pass to be compatible with URP's internal structure 
        // if this was ever used in a ScriptableRenderer, but here it's mostly documentation.
        renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
    }
    public void ExecutePass(ScriptableRenderContext context, CullingResults cullingResults, Camera camera)
    {
        // 1. Setup Drawing Settings
        // Use the override material (which uses DepthOverrideShader)
        DrawingSettings drawingSettings = new DrawingSettings(m_ShaderTagId, new SortingSettings(camera))
        {
            // Use the override material at submesh index 0
            overrideMaterial = m_OverrideMaterial,
            overrideMaterialPassIndex = 0,
        };

        // 2. Create RendererList using the new API
        // This replaces the functionality of context.DrawRenderers
        RendererList rendererList = context.CreateRendererList(
            new UnityEngine.Rendering.RendererUtils.RendererListDesc(m_ShaderTagId, cullingResults, camera)
            {
                sortingCriteria = drawingSettings.sortingSettings.criteria,
                rendererConfiguration = PerObjectData.None,
                overrideMaterial = m_OverrideMaterial,
                overrideMaterialPassIndex = 0,
                renderQueueRange = m_FilteringSettings.renderQueueRange
            }
        );

        // 3. Record drawing command into a CommandBuffer
        // All draw calls must now go through a CommandBuffer
        CommandBuffer cmd = CommandBufferPool.Get("Draw Override Objects");

        // Execute the drawing command
        cmd.DrawRendererList(rendererList);

        // 4. Execute the CommandBuffer and release resources
        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);

        // 5. Dispose of the RendererList struct
        //rendererList.Dispose();
    }
}

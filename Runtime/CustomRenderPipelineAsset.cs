using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Rendering/Custom URP Override Pipeline")]
public class CustomRenderPipelineAsset : RenderPipelineAsset<CustomRenderPipeline>
{
    // The custom shader override material is exposed here for the inspector setup.
    [Tooltip("The Material containing the shader to use for overriding all geometry rendering.")]
    public Material overrideMaterial;

    // This method is called by Unity when the rendering pipeline needs to be instantiated.
    protected override RenderPipeline CreatePipeline()
    {
        Debug.Log("Creating Custom Render Pipeline with Override Material: " + (overrideMaterial != null ? overrideMaterial.name : "None"));

        // We pass the configured override material to our custom pipeline implementation.
        return new CustomRenderPipeline(overrideMaterial);
    }
}

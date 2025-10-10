using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Graphics
{
    public class ReflectionPass : ScriptableRenderPass
    {
        public Material             blitMaterial;
        class PassData
        {
            internal TextureHandle src;
            internal Material      blitMaterial;
        }
        
        // static void ExecutePass(PassData data, RasterGraphContext context)
        // {
            // var rtHandle = (RTHandle) data.activeColorTexture;
            // Records a rendering command to copy, or blit, the contents of the source texture
            // to the color render target of the render pass.
            // Blitter.BlitTexture(context.cmd, data.copySourceTexture, new Vector4(1, 1, 0, 0), data.blitMaterial, 0);
            // CoreUtils.DrawFullScreen(context.cmd, data.blitMaterial);
        // }
        static void ExecutePass(PassData data, RasterGraphContext context, int pass)
        {
            // data.blitMaterial.SetTexture("_CameraTexture", data.src);
            Blitter.BlitTexture(context.cmd, data.src, new Vector4(1, 1, 0, 0), data.blitMaterial, pass);
        }

        
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameContext)
        {
            string passName = "Copy To Debug Texture";

            // Add a raster render pass to the render graph. The PassData type parameter determines
            // the type of the passData output variable.
            using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData))
            {
                UniversalResourceData resourceData = frameContext.Get<UniversalResourceData>();
                passData.src = resourceData.activeColorTexture;
                passData.blitMaterial      = blitMaterial;
                // UniversalCameraData     cameraData = frameContext.Get<UniversalCameraData>();
                // RenderTextureDescriptor desc       = cameraData.cameraTargetDescriptor;
                // desc.msaaSamples     = 1;
                // desc.depthBufferBits = 0;

                // For demonstrative purposes, this sample creates a temporary destination texture.
                // UniversalRenderer.CreateRenderGraphTexture is a helper method
                // that calls the RenderGraph.CreateTexture method.
                // Using a RenderTextureDescriptor instance instead of a TextureDesc instance
                // simplifies your code.
                // TextureHandle destination = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_CameraTexture", false);

                // Declare that this render pass uses the source texture as a read-only input.
                // builder.UseTexture(resourceData.cameraOpaqueTexture);

                // Declare that this render pass uses the temporary destination texture
                // as its color render target.
                // This is similar to cmd.SetRenderTarget prior to the RenderGraph API.
                builder.SetRenderAttachment(passData.src, 0);
                // builder.SetInputAttachment(resourceData.activeColorTexture, 0);

                // RenderGraph automatically determines that it can remove this render pass
                // because its results, which are stored in the temporary destination texture,
                // are not used by other passes.
                // For demonstrative purposes, this sample turns off this behavior to make sure
                // that render graph executes the render pass. 
                builder.AllowPassCulling(false);

                // Set the ExecutePass method as the rendering function that render graph calls
                // for the render pass. 
                // This sample uses a lambda expression to avoid memory allocations.
                builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context, 0));
            }
        }
    }
}
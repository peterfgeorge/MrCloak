using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Graphics
{
    public class ReflectionFeature : ScriptableRendererFeature
    {
        private ReflectionPass _pass;
        public override void Create()
        {
            _pass = new()
                    {
                        blitMaterial = new Material(Shader.Find("Custom/Reflection")),
                        renderPassEvent = RenderPassEvent.AfterRenderingTransparents
                    };
        }

        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(_pass?.blitMaterial);
            base.Dispose(disposing);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            renderer.EnqueuePass(_pass);
        }
    }
}
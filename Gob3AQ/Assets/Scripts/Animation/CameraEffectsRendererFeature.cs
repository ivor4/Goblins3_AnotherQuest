using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Gob3AQ.Graphics
{
    /// <summary>
    /// URP 2D / RenderGraph Renderer Feature that executes the active full-screen camera effect
    /// managed by <see cref="CameraEffectsClass"/> (Drunk / Dream shaders).
    /// Add this feature to Assets/Settings/Renderer2D.asset.
    /// </summary>
    public sealed class CameraEffectsRendererFeature : ScriptableRendererFeature
    {
        [SerializeField]
        private RenderPassEvent injectionPoint = RenderPassEvent.BeforeRenderingPostProcessing;

        private CameraEffectsRenderPass _renderPass;

        public override void Create()
        {
            _renderPass = new CameraEffectsRenderPass
            {
                renderPassEvent = injectionPoint
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType != CameraType.Game)
            {
                return;
            }

            Material activeMaterial = CameraEffectsClass.ActiveEffectMaterial;
            if (activeMaterial == null)
            {
                return;
            }

            _renderPass.renderPassEvent = injectionPoint;
            _renderPass.Setup(activeMaterial);
            renderer.EnqueuePass(_renderPass);
        }

        private sealed class CameraEffectsRenderPass : ScriptableRenderPass
        {
            private const string CopyPassName = "CameraEffects Copy Color";
            private const string BlitPassName = "CameraEffects FullScreen Pass";

            private Material _activeMaterial;

            public CameraEffectsRenderPass()
            {
                profilingSampler = new ProfilingSampler(nameof(CameraEffectsRenderPass));
                requiresIntermediateTexture = true;
            }

            public void Setup(Material material)
            {
                _activeMaterial = material;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_activeMaterial == null)
                {
                    return;
                }

                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                if (!resourceData.activeColorTexture.IsValid())
                {
                    return;
                }

                TextureHandle activeColor = resourceData.activeColorTexture;
                TextureDesc copyDesc = renderGraph.GetTextureDesc(activeColor);
                copyDesc.name = "_CameraEffectsColorCopy";
                copyDesc.clearBuffer = false;

                TextureHandle copiedColor = renderGraph.CreateTexture(copyDesc);

                renderGraph.AddBlitPass(activeColor, copiedColor, Vector2.one, Vector2.zero, passName: CopyPassName);

                RenderGraphUtils.BlitMaterialParameters blitParams = new(copiedColor, activeColor, _activeMaterial, 0);
                renderGraph.AddBlitPass(blitParams, passName: BlitPassName);
            }
        }
    }
}


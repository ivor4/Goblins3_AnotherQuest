using UnityEngine;

public class CameraEffectsClass : MonoBehaviour
{
    private enum ActiveEffectType
    {
        ACTIVE_EFFECT_NONE,
        ACTIVE_EFFECT_DRUNK,
        ACTIVE_EFFECT_DREAM
    }

    private static readonly int DistortionStrengthId = Shader.PropertyToID("_DistortionStrength");
    private static readonly int ColorTintId = Shader.PropertyToID("_ColorTint");

    [SerializeField]
    private Material drunkMaterial;

    [SerializeField]
    private Material dreamMaterial;

    private Material _drunkRuntimeMaterial;
    private Material _dreamRuntimeMaterial;
    private ActiveEffectType _activeEffectType;
    private int _drunkForce;

    /// <summary>
    /// Active full-screen effect material consumed by <see cref="Gob3AQ.Graphics.CameraEffectsRendererFeature"/> in URP RenderGraph.
    /// Null when no effect is active so URP skips the render pass with zero GPU cost.
    /// </summary>
    public static Material ActiveEffectMaterial { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        ActiveEffectMaterial = null;
    }

    private void Awake()
    {
        if (drunkMaterial != null)
        {
            _drunkRuntimeMaterial = new Material(drunkMaterial);
        }

        if (dreamMaterial != null)
        {
            _dreamRuntimeMaterial = new Material(dreamMaterial);
        }

        _activeEffectType = ActiveEffectType.ACTIVE_EFFECT_NONE;
        _drunkForce = -1;
        ActiveEffectMaterial = null;
    }

    private void OnDisable()
    {
        if (ActiveEffectMaterial == _drunkRuntimeMaterial || ActiveEffectMaterial == _dreamRuntimeMaterial)
        {
            ActiveEffectMaterial = null;
        }
    }

    private void OnDestroy()
    {
        if (ActiveEffectMaterial == _drunkRuntimeMaterial || ActiveEffectMaterial == _dreamRuntimeMaterial)
        {
            ActiveEffectMaterial = null;
        }

        if (_drunkRuntimeMaterial != null)
        {
            Destroy(_drunkRuntimeMaterial);
            _drunkRuntimeMaterial = null;
        }

        if (_dreamRuntimeMaterial != null)
        {
            Destroy(_dreamRuntimeMaterial);
            _dreamRuntimeMaterial = null;
        }
    }

    public void ActivateDrunkEffect(int force)
    {
        if (_activeEffectType == ActiveEffectType.ACTIVE_EFFECT_DRUNK && _drunkForce == force)
        {
            return;
        }

        _activeEffectType = ActiveEffectType.ACTIVE_EFFECT_DRUNK;
        _drunkForce = force;

        if (_drunkRuntimeMaterial != null)
        {
            _drunkRuntimeMaterial.SetFloat(DistortionStrengthId, 0.01f * force);
            _drunkRuntimeMaterial.SetColor(ColorTintId, new Color(0.05f, 0.547f, 0.202f, 0.053f * force));
            ActiveEffectMaterial = _drunkRuntimeMaterial;
        }
        else
        {
            ActiveEffectMaterial = null;
        }
    }

    public void ActivateDreamEffect()
    {
        if (_activeEffectType == ActiveEffectType.ACTIVE_EFFECT_DREAM)
        {
            return;
        }

        _activeEffectType = ActiveEffectType.ACTIVE_EFFECT_DREAM;
        _drunkForce = -1;
        ActiveEffectMaterial = _dreamRuntimeMaterial;
    }

    public void DeactivateEffects()
    {
        if (_activeEffectType == ActiveEffectType.ACTIVE_EFFECT_NONE && ActiveEffectMaterial == null)
        {
            return;
        }

        _activeEffectType = ActiveEffectType.ACTIVE_EFFECT_NONE;
        _drunkForce = -1;
        ActiveEffectMaterial = null;
    }
}

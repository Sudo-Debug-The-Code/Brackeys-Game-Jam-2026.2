using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BlindEffect : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    //[SerializeField] private float _darkenAmount = -5f;
    [SerializeField] private float _fogDensity = 0.05f;
    [SerializeField] private Color _fogColor = Color.black;

    private ColorAdjustments _colorAdjustments;

    private void Awake()
    {
        _volume.profile.TryGet(out _colorAdjustments);
    }

    public void OnImpairmentBlindness()
    {
        //_colorAdjustments.postExposure.value = _darkenAmount;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = _fogColor;
        RenderSettings.fogDensity = _fogDensity;
    }
}

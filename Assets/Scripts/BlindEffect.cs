using ColbyO.VNTG.CRT;
using ColbyO.VNTG.PSX;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BlindEffect : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    [SerializeField] private float _effectDuration = 15f;
    [SerializeField] private float _fadeTime = 3f;

    [SerializeField] private float _fogDensity = 0.75f;
    [SerializeField] private float _noiseScale = 0.45f;
    [SerializeField] private float _noiseOffsetX = 0.45f;
    [SerializeField] private float _noiseOffsetY = 0.45f;
    [SerializeField] private float _noiseSpeed = 0.45f;
    [SerializeField] private float _noiseFade = 0.45f;
    [SerializeField] private Color _shadowTint = Color.red;
    

    [SerializeField] private float _scanLineVerticalOpacity = 0f;
    [SerializeField] private float _scanLineHorizontalOpacity = 0f;
    [SerializeField] private float _scanLineVerticalSpeed = -1f;
    [SerializeField] private float _scanLineHorizontalSpeed = -1f;
    [SerializeField] private float _scanLineStrength = 0f;

    private PSXEffectSettings _psxSettings;
    private CRTSettings _crtSettings;
    private Coroutine _blindnessCoroutine;

    private void Awake()
    {
        _volume.profile.TryGet(out _psxSettings);
        _volume.profile.TryGet(out _crtSettings);
    }

    public void OnImpairmentBlindness()
    {
        if (_blindnessCoroutine != null) StopCoroutine(_blindnessCoroutine);
        _blindnessCoroutine = StartCoroutine(BlindnessRoutine());
    }

    private IEnumerator BlindnessRoutine()
    {
        float defaultFogDensity = _psxSettings.FogDensity.value;
        float defaultNoiseScale = _crtSettings.NoiseScale.value;
        float defaultNoiseOffsetX = _crtSettings.NoiseRBGOffsetX.value;
        float defaultNoiseOffsetY = _crtSettings.NoiseRBGOffsetY.value;
        float defaultNoiseSpeed = _crtSettings.NoiseSpeed.value;
        float defaultNoiseFade = _crtSettings.NoiseFade.value;
        Color defaultShadowTint = _crtSettings.ShadowTint.value;

        float defaultScanVOpacity = _crtSettings.ScanLineVerticalOpacity.value;
        float defaultScanHOpacity = _crtSettings.ScanLineHorizontalOpacity.value;
        float defaultScanVSpeed = _crtSettings.ScanLineVerticalSpeed.value;
        float defaultScanHSpeed = _crtSettings.ScanLineHorizontalSpeed.value;
        float defaultScanStrength = _crtSettings.ScanLineStrength.value;

        _psxSettings.FogDensity.value = _fogDensity;
        _crtSettings.NoiseScale.value = _noiseScale;
        _crtSettings.NoiseRBGOffsetX.value = _noiseOffsetX;
        _crtSettings.NoiseRBGOffsetY.value = _noiseOffsetY;
        _crtSettings.NoiseSpeed.value = _noiseSpeed;
        _crtSettings.NoiseFade.value = _noiseFade;
        _crtSettings.ShadowTint.value = _shadowTint;

        _crtSettings.ScanLineVerticalOpacity.value = _scanLineVerticalOpacity;
        _crtSettings.ScanLineHorizontalOpacity.value = _scanLineHorizontalOpacity;
        _crtSettings.ScanLineVerticalSpeed.value = _scanLineVerticalSpeed;
        _crtSettings.ScanLineHorizontalSpeed.value = _scanLineHorizontalSpeed;
        _crtSettings.ScanLineStrength.value = _scanLineStrength;

        yield return new WaitForSeconds(_effectDuration);

        float t = 0;
        while (t < _fadeTime)
        {
            t += Time.deltaTime;
            float progress = t / _fadeTime;

            _psxSettings.FogDensity.value = Mathf.Lerp(_fogDensity, defaultFogDensity, progress);
            _crtSettings.NoiseScale.value = Mathf.Lerp(_noiseScale, defaultNoiseScale, progress);
            _crtSettings.NoiseRBGOffsetX.value = Mathf.Lerp(_noiseOffsetX, defaultNoiseOffsetX, progress);
            _crtSettings.NoiseRBGOffsetY.value = Mathf.Lerp(_noiseOffsetY, defaultNoiseOffsetY, progress);
            _crtSettings.NoiseSpeed.value = Mathf.Lerp(_noiseSpeed, defaultNoiseSpeed, progress);
            _crtSettings.NoiseFade.value = Mathf.Lerp(_noiseFade, defaultNoiseFade, progress);
            _crtSettings.ShadowTint.value = Color.Lerp(_shadowTint, defaultShadowTint, progress);

            _crtSettings.ScanLineVerticalOpacity.value = Mathf.Lerp(_scanLineVerticalOpacity, defaultScanVOpacity, progress);
            _crtSettings.ScanLineHorizontalOpacity.value = Mathf.Lerp(_scanLineHorizontalOpacity, defaultScanHOpacity, progress);
            _crtSettings.ScanLineVerticalSpeed.value = Mathf.Lerp(_scanLineVerticalSpeed, defaultScanVSpeed, progress);
            _crtSettings.ScanLineHorizontalSpeed.value = Mathf.Lerp(_scanLineHorizontalSpeed, defaultScanHSpeed, progress);
            _crtSettings.ScanLineStrength.value = Mathf.Lerp(_scanLineStrength, defaultScanStrength, progress);

            yield return null;
        }

        _psxSettings.FogDensity.value = defaultFogDensity;
        _crtSettings.NoiseScale.value = defaultNoiseScale;
        _crtSettings.NoiseRBGOffsetX.value = defaultNoiseOffsetX;
        _crtSettings.NoiseRBGOffsetY.value = defaultNoiseOffsetY;
        _crtSettings.NoiseSpeed.value = defaultNoiseSpeed;
        _crtSettings.NoiseFade.value = defaultNoiseFade;
        _crtSettings.ShadowTint.value = defaultShadowTint;

        _crtSettings.ScanLineVerticalOpacity.value = defaultScanVOpacity;
        _crtSettings.ScanLineHorizontalOpacity.value = defaultScanHOpacity;
        _crtSettings.ScanLineVerticalSpeed.value = defaultScanVSpeed;
        _crtSettings.ScanLineHorizontalSpeed.value = defaultScanHSpeed;
        _crtSettings.ScanLineStrength.value = defaultScanStrength;
    }
}

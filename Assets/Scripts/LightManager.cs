using System.Collections.Generic;
using UnityEngine;

public class LightManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] lightRoots;

    [Header("Distance")]
    [SerializeField] private float enableDistance = 20f;
    [SerializeField] private float disableDistance = 25f;

    [Header("Performance")]
    [SerializeField] private float checkInterval = 0.2f;
    [SerializeField] private int maxActiveLights = 24;

    private readonly List<Light> lights = new();
    private readonly List<LightDistance> candidates = new();
    private float timer;

    private struct LightDistance
    {
        public Light light;
        public float sqrDistance;

        public LightDistance(Light light, float sqrDistance)
        {
            this.light = light;
            this.sqrDistance = sqrDistance;
        }
    }

    private void Start()
    {
        CollectLights();
        UpdateLights();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < checkInterval) return;

        timer = 0f;
        UpdateLights();
    }

    private void CollectLights()
    {
        lights.Clear();

        foreach (Transform root in lightRoots)
        {
            if (root == null) continue;

            Light[] rootLights = root.GetComponentsInChildren<Light>(true);

            foreach (Light light in rootLights)
            {
                if (!lights.Contains(light))
                    lights.Add(light);
            }
        }

        Debug.Log($"LightManager found {lights.Count} lights.");
    }

    private void UpdateLights()
    {
        if (player == null) return;

        candidates.Clear();

        float enableSqr = enableDistance * enableDistance;
        float disableSqr = disableDistance * disableDistance;

        foreach (Light light in lights)
        {
            if (light == null) continue;

            float sqrDistance = (light.transform.position - player.position).sqrMagnitude;

            if (sqrDistance <= enableSqr)
            {
                candidates.Add(new LightDistance(light, sqrDistance));
            }
            else if (sqrDistance >= disableSqr)
            {
                light.enabled = false;
            }
        }

        candidates.Sort((a, b) => a.sqrDistance.CompareTo(b.sqrDistance));

        for (int i = 0; i < candidates.Count; i++)
            candidates[i].light.enabled = i < maxActiveLights;
    }
}
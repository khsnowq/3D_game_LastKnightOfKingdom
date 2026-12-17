using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class FadeableObstacle : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Material transparentMaterial;

    [Header("Fade Settings")]
    [SerializeField, Range(0.05f, 0.95f)] private float fadedAlpha = 0.2f;
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.2f;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    private sealed class RendererState
    {
        public Renderer renderer;
        public Material[] original;
        public Material[] transparent;
    }

    private readonly List<RendererState> renderers = new List<RendererState>();
    private Material fadeInstance;
    private Color fadeColor;
    private float currentAlpha = 1f;
    private bool occluded;
    private bool usingTransparentMaterials;

    private void Awake()
    {
        if (originalMaterial == null || transparentMaterial == null ||
            originalMaterial == transparentMaterial ||
            !transparentMaterial.HasProperty(BaseColor))
        {
            Debug.LogWarning("FadeableObstacle: assign two different materials " +
                             "(Opaque and URP/Lit Transparent).", this);
            enabled = false;
            return;
        }

        // Only a private instance is modified; shared assets are untouched.
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer))
                continue;

            Material[] original = r.sharedMaterials;
            Material[] transparent = null;

            for (int i = 0; i < original.Length; i++)
            {
                if (original[i] != originalMaterial) continue;

                if (fadeInstance == null)
                {
                    fadeInstance = new Material(transparentMaterial);
                    fadeInstance.name = transparentMaterial.name + " (Occlusion)";
                    fadeColor = fadeInstance.GetColor(BaseColor);
                    ApplyAlpha(1f);
                }

                if (transparent == null)
                    transparent = (Material[])original.Clone();

                transparent[i] = fadeInstance;
            }

            if (transparent != null)
            {
                renderers.Add(new RendererState
                {
                    renderer = r,
                    original = original,
                    transparent = transparent
                });
            }
        }

        if (renderers.Count == 0)
        {
            Debug.LogWarning("FadeableObstacle: no renderer uses Original Material.", this);
            enabled = false;
        }
    }

    public void SetOccluded(bool value)
    {
        occluded = value;
    }

    private void Update()
    {
        if (fadeInstance == null) return;

        float targetAlpha = occluded ? fadedAlpha : 1f;
        if (currentAlpha == targetAlpha) return;

        if (!usingTransparentMaterials)
            SwitchMaterials(true);

        // A full fade from opaque to the desired alpha takes fadeDuration seconds.
        float speed = (1f - fadedAlpha) / Mathf.Max(0.01f, fadeDuration);
        float nextAlpha = Mathf.MoveTowards(
            currentAlpha, targetAlpha, speed * Time.deltaTime);

        ApplyAlpha(nextAlpha);

        if (!occluded && currentAlpha >= 1f)
            SwitchMaterials(false);
    }

    private void ApplyAlpha(float alpha)
    {
        currentAlpha = alpha;
        fadeColor.a = alpha;
        fadeInstance.SetColor(BaseColor, fadeColor);
    }

    private void SwitchMaterials(bool transparent)
    {
        foreach (RendererState state in renderers)
        {
            if (state.renderer != null)
                state.renderer.sharedMaterials = transparent
                    ? state.transparent
                    : state.original;
        }

        usingTransparentMaterials = transparent;
    }

    private void OnDisable()
    {
        occluded = false;
        if (fadeInstance == null) return;

        ApplyAlpha(1f);
        if (usingTransparentMaterials)
            SwitchMaterials(false);
    }

    private void OnDestroy()
    {
        if (fadeInstance != null)
            Destroy(fadeInstance);
    }
}

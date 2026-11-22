using System.Collections.Generic;
using UnityEngine;

public class SouthWallFade : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Renderer wallRenderer;
    [SerializeField] private Renderer plinthRenderer;
    [SerializeField] private Renderer accentRenderer;
    [SerializeField] private Transform pilastersGroup;

    [Header("Fade Materials")]
    [SerializeField] private Material wallFade;
    [SerializeField] private Material trimFade;
    [SerializeField] private Material accentFade;

    [Header("Fade Settings")]
    [SerializeField] private float fadeStartZ = -17f;
    [SerializeField] private float fadeEndZ = -21f;
    [SerializeField] private float minAlpha = 0.12f;

    private class Entry
    {
        public Renderer renderer;
        public Material original;
        public Material fade;
    }

    private readonly List<Entry> entries = new List<Entry>();

    void Awake()
    {
        Add(wallRenderer, wallFade);
        Add(plinthRenderer, trimFade);
        Add(accentRenderer, accentFade);

        foreach(Renderer r in pilastersGroup.GetComponentsInChildren<Renderer>(true))
        {
            Add(r, trimFade);
        }
    }

    private void Add(Renderer r, Material fadeTemplate)
    {
        Entry entry = new Entry();
        entry.renderer = r;
        entry.original = r.sharedMaterial;
        entry.fade = new Material(fadeTemplate);
        entries.Add(entry);
    }

    void LateUpdate()
    {
        float t = Mathf.InverseLerp(fadeStartZ, fadeEndZ, player.position.z);
        float alpha = Mathf.Lerp(1f, minAlpha, t);
        bool fading = t > 0f;

        foreach(Entry e in entries)
        {
            if(fading)
            {
                if(e.renderer.sharedMaterial != e.fade)
                {
                    e.renderer.sharedMaterial = e.fade;
                }

                Color c = e.fade.color;
                c.a = alpha;
                e.fade.color = c;
            }
            else if(e.renderer.sharedMaterial != e.original)
            {
                e.renderer.sharedMaterial = e.original;
            }

        }
    }
}
using UnityEngine;

public class Highlightable : MonoBehaviour
{
    [SerializeField] private Color highlightColor = Color.blue;
    [SerializeField] private float highlightIntensity = 4f;

    private Material[] materials;
    private Color[] baseEmission;

    private void Awake()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        materials = new Material[renderers.Length];
        baseEmission = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].material;
            baseEmission[i] = materials[i].HasProperty("_EmissionColor")
                ? materials[i].GetColor("_EmissionColor")
                : Color.black;
        }
    }

    public void SetHighlighted(bool on)
    {
        for (int i = 0; i < materials.Length; i++)
        {
            if(!materials[i].HasProperty("_EmissionColor")) continue;

            materials [i].EnableKeyword("_EMISSION");
            materials[i].SetColor("_EmissionColor", on ? highlightColor * highlightIntensity : baseEmission[i]);
        }
    }
}

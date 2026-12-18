using UnityEngine;

public class SpinNFloat : MonoBehaviour
{
    [Header("Spin")]
    [SerializeField] private float spinSpeed = 60f;

    [Header("Bob")]
    [SerializeField] private float bobHeight = .15f;
    [SerializeField] private float bobSpeed = 2f;
 
    [Header("Glow Pulse (optional)")]
    [SerializeField] private Renderer glowRenderer;
    [SerializeField] private Color glowColor = Color.yellow;
    [SerializeField] private float minIntensity = 1.5f;
    [SerializeField] private float maxIntensity = 3.5f;
    [SerializeField] private float pulseSpeed = 2f;

    private Vector3 startPosition;
    private Material glowMaterial;

    private void Start()
    {
        startPosition = transform.position;

        if (glowRenderer != null)
        {
            glowMaterial = glowRenderer.material;
            glowMaterial.EnableKeyword("_EMISSION");
        }
    }
    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + Vector3.up * offset;

        if (glowMaterial != null)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            float intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
            glowMaterial.SetColor("_EmissionColor", glowColor * intensity);
        }
    }
}

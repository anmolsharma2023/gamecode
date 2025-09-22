using UnityEngine;

public class Objectglow : MonoBehaviour
{
    Renderer targetRenderer;
    Color baseEmissionColor = Color.cyan;
    float pulseSpeed = 2f;
    float pulseStrength = 2f;
    float hitTolerance = 0.5f; // Margin of error (in world units)
    float glowDistance = 3f;   // Distance to start glowing

    [SerializeField] private float slowFactor = 0.25f; // Adjust to slow down oscillation
    [SerializeField] private bool useCutoff = false;   // Toggle between smooth bias or hard cutoff
    [SerializeField] private float cutoffThreshold = 0.3f; // Only used if useCutoff = true

    private Material mat;
    private Camera mainCam;
    private Objectdata objectdata;

    void Start()
    {
        objectdata = GetComponent<Objectdata>();
        targetRenderer = objectdata.targetRenderer;
        baseEmissionColor = objectdata.baseEmissionColor;
        pulseSpeed = objectdata.pulseSpeed;
        pulseStrength = objectdata.pulseStrength;
        hitTolerance = objectdata.hitTolerance;
        glowDistance = objectdata.glowDistance;

        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        mat = targetRenderer.material;
        mat.EnableKeyword("_EMISSION");

        mainCam = Camera.main;
    }

    void Update()
    {
        if (mainCam == null) return;

        // Check distance from camera to object
        float camDist = Vector3.Distance(mainCam.transform.position, transform.position);
        if (camDist > glowDistance)
        {
            mat.SetColor("_EmissionColor", Color.black);
            return;
        }

        // Cast ray from center of screen
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;
        bool shouldGlow = false;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.gameObject == gameObject)
            {
                shouldGlow = true;
            }
            else
            {
                float distToObject = Vector3.Distance(hit.point, transform.position);
                if (distToObject <= hitTolerance)
                    shouldGlow = true;
            }
        }

        if (shouldGlow)
        {
            // --- Oscillation with longer "off" time ---
            float raw = (Mathf.Sin(Time.time * pulseSpeed * slowFactor) + 1f) / 2f;

            float emission;
            if (useCutoff)
            {
                // Hard cutoff → full pause at 0
                emission = Mathf.Max(0f, raw - cutoffThreshold);
            }
            else
            {
                // Smooth bias → stays dark longer
                emission = Mathf.Pow(raw, 3f);
            }

            Color finalColor = baseEmissionColor * Mathf.LinearToGammaSpace(1f + emission * pulseStrength);
            mat.SetColor("_EmissionColor", finalColor);
        }
        else
        {
            mat.SetColor("_EmissionColor", Color.black);
        }
    }
}

using UnityEngine;

public class Objectdata : MonoBehaviour
{

    public Renderer targetRenderer;
    public Color baseEmissionColor = Color.cyan;
    public float pulseSpeed = 2f;
    public float pulseStrength = 2f;
    public float hitTolerance = 0.5f; // Margin of error (in world units)
    public float glowDistance = 3f;   // Distance to start glowing

    [SerializeField] Idcardmanageraction idcardmanageraction;
 
    private void Start()
    {
        if (idcardmanageraction != null)
        {
            hitTolerance=idcardmanageraction.hitTolerance;
        }
    }


}

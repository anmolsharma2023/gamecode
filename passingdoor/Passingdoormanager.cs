using UnityEngine;

public class Passingdoormanager : MonoBehaviour
{
    [Header("Gate Settings")]
    public bool gateOpen = false;
    public float moveTime = 2f;
    public Transform closedPoint;
    public Transform openPoint;
    public bool cangatestatechannged = true;

    [Header("Gate open/close Settings")]
    public Rigidbody guardrb; // assign your rigidbody in inspector
    public GameObject dooropenbtn;
    public GameObject doorclosedbtn;

}

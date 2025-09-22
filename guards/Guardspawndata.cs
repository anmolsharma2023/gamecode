using UnityEngine;

public class Guardspawndata : MonoBehaviour
{
    public bool startFromA = true;
    public Transform guardspawnpta;
    public Transform guardspawnptb;
    public Transform[] guardstoppoints; // now supports multiple stop points
    public GameObject guardwrbody;
    public float velocity = 2f;
    public bool guardatstoppt=false;


}

using UnityEngine;
using UnityEngine.Events;

public class Idcardmanageraction : MonoBehaviour
{
    [SerializeField] private Transform idcard3d;
    [SerializeField] private Objectdata objectdata;
    [SerializeField] private UnityEvent toggleidui;
    [SerializeField] private float toggleDistance = 3f;
    public float hitTolerance = 0.5f;
    [SerializeField] private Transform player; // Assign the player or camera transform in the Inspector

    private bool isidshowing = false;

    private void Start()
    {
         toggleDistance = objectdata.glowDistance;
    }

    void Update()
    {
        if (player == null)
        {
        //    Debug.Log("pkg");
            return;
        }

        if (Input.GetMouseButtonDown(0) && Time.timeScale != 0f)
        {
            if (isidshowing)
            {
        
                toggleidui?.Invoke();
                isidshowing = false;
            }
            else
            {
                // Only open if raycast hits
                float dist = Vector3.Distance(player.position, idcard3d.position);
                if (dist > toggleDistance) return;

                Camera cam = Camera.main;
                if (cam == null) return;

                Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                RaycastHit hit;
                bool isCenter = false;

                if (Physics.Raycast(ray, out hit, 100f))
                {
                    if (hit.collider.gameObject == gameObject)
                    {
                        isCenter = true;
                    }
                    else
                    {
                        float distToObject = Vector3.Distance(hit.point, idcard3d.position);
                        if (distToObject <= hitTolerance)
                            isCenter = true;
                    }
                }

         //       Debug.Log("is hitting center " + isCenter);

                if (isCenter)
                {
                 //   Debug.Log("Opening ID card");
                    toggleidui?.Invoke();
                    isidshowing = true;
                }
            }
        }
    }
}




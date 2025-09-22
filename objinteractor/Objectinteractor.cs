using UnityEngine;
using UnityEngine.Events;

public class Objectinteractor : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private float toggleDistance = 3f;
    public float hitTolerance = 0.5f;
    [SerializeField] private Transform player; // Assign the player or camera transform in the Inspector
    [SerializeField] private UnityEvent onObjectClicked;
    //[SerializeField] private Objectdata objectdata;

    private void Reset()
    {
        if (mainCam == null) mainCam = Camera.main;
    }
    private void Start()
    {
       // toggleDistance = objectdata.glowDistance;
    }
    private void Awake()
    {
        if (mainCam == null) mainCam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)&&Time.timeScale!=0f)
            CheckObject();
    }

    private void CheckObject()
    {
        if (mainCam == null)
        {
            Debug.LogWarning("ObjectClicker: mainCam is null. Assign a camera in inspector or ensure Camera.main exists.");
            return;
        }

        // Only open if raycast hits
        float dist = Vector3.Distance(player.position, transform.position);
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
                float distToObject = Vector3.Distance(hit.point, transform.position);
                if (distToObject <= hitTolerance)
                    isCenter = true;
            }
        }
        if (isCenter)
        {
            //   Debug.Log("Opening ID card");
            onObjectClicked?.Invoke();
            
        }
        //       Debug.Log("is hitting center " + isCenter);


    }

}

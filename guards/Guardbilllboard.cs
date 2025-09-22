using UnityEngine;

public class Guardbilllboard : MonoBehaviour
{

    [SerializeField] private Camera mainCam;

    private void Reset()
    {
        if (mainCam == null) mainCam = Camera.main;
    }

    private void Awake()
    {
        if (mainCam == null) mainCam = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCam == null) return;

        // Get camera position but lock Y to this object's Y
        Vector3 targetPos = mainCam.transform.position;
        targetPos.y = transform.position.y;

        // Rotate only around Y axis to face the camera center
        transform.LookAt(targetPos);
    }
}

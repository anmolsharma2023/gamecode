using UnityEngine;

public class Passingdooropenclose : MonoBehaviour
{
    [SerializeField] Passingdoormanager passingdoormanager;  
    

     bool gateOpen = false;
     float moveTime = 2f;
     Transform closedPoint;
     Transform openPoint;

    private Coroutine moveRoutine;
    private bool lastGateOpen;
    private void Start()
    {
        gateOpen = passingdoormanager.gateOpen;
        moveTime = passingdoormanager.moveTime;
        closedPoint = passingdoormanager.closedPoint;
        openPoint = passingdoormanager.openPoint;   
    }
    void Update()
    {
        gateOpen = passingdoormanager.gateOpen;

        if (gateOpen != lastGateOpen) // only when toggled
        {
            if (moveRoutine != null) StopCoroutine(moveRoutine);
            moveRoutine = StartCoroutine(MoveGate(gateOpen ? openPoint.position : closedPoint.position));
            lastGateOpen = gateOpen;
        }
    }

    private System.Collections.IEnumerator MoveGate(Vector3 targetPosition)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < moveTime)
        {
            transform.position = Vector3.Lerp(startPos, targetPosition, elapsed / moveTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition; // snap
    }
}

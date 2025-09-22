using UnityEngine;

public class Passingdooropenclosecontrol : MonoBehaviour
{
    [SerializeField] private Passingdoormanager passingdoormanager;
    private bool isInsideTrigger = false;
    private Rigidbody guardrb;
    private bool lastGateOpen; // track previous state

    private void Start()
    {
        guardrb = passingdoormanager.guardrb;

        // Initialize last state
        lastGateOpen = passingdoormanager.gateOpen;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == guardrb)
        {
            passingdoormanager.cangatestatechannged = false;
            Debug.Log("guard entered");
            isInsideTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody == guardrb)
        {
            passingdoormanager.cangatestatechannged =true;

            Debug.Log("guard exited");
            isInsideTrigger = false;
        }
    }

    // Public method to attempt changing the bool
    public void SetGateOpenValue(bool value)
    {
        // Only change if value is different
        if (value == passingdoormanager.gateOpen)
            return;

        if (!isInsideTrigger) // only allow change when guard is NOT inside trigger
        {
            passingdoormanager.gateOpen = value;
            Debug.Log("Bool changed to: " + value);
        }
        else
        {
            Debug.Log("Change blocked: Rigidbody is inside the trigger!");
        }
    }

    private void Update()
    {
        //// Toggle on G key
        //if (Input.GetKeyDown(KeyCode.G))
        //{
        //    bool newValue = !passingdoormanager.gateOpen;
        //    SetGateOpenValue(newValue);
        //}

        // Detect external changes to gateOpen (from other scripts/UI etc.)
        if (passingdoormanager.gateOpen != lastGateOpen)
        {
            SetGateOpenValue(passingdoormanager.gateOpen);
            lastGateOpen = passingdoormanager.gateOpen;
        }
    }
}

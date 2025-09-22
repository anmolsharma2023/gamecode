using UnityEngine;

public class Passingdoorswitch : MonoBehaviour
{
     private GameObject gateOpen;
    private GameObject gateClose;
    [SerializeField] private bool isGateOpen = false;
    [SerializeField] Passingdoormanager passingdoormanager;

    private void Start()
    {
        gateOpen=passingdoormanager.dooropenbtn;
        gateClose=passingdoormanager.doorclosedbtn;
    }
    // Call this function to toggle gate state
    public void ToggleGate()
    {
        if(passingdoormanager.cangatestatechannged)
       { isGateOpen = !isGateOpen;
        passingdoormanager.gateOpen= isGateOpen;
        // Set active state based on isGateOpen
        if (gateOpen != null) gateOpen.SetActive(isGateOpen);
            if (gateClose != null) gateClose.SetActive(!isGateOpen);
        }
    }




}

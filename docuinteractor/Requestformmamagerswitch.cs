using UnityEngine;

public class Requestformmamagerswitch : MonoBehaviour
{
    [SerializeField] GameObject reqcardobj;
    [SerializeField] GameObject reqcardmanager;


    public bool reqformenabler = true; // The boolean switch

    void Update()
    {
        // Apply the active state based on the boolean switch
        if (reqcardobj.activeSelf != reqformenabler)
            reqcardobj.SetActive(reqformenabler);

        if (reqcardmanager.activeSelf != reqformenabler)
            reqcardmanager.SetActive(reqformenabler);
    }


}

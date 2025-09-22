using UnityEngine;

public class Idcardmanagerswitch : MonoBehaviour
{

    [SerializeField] private GameObject idcard;
    [SerializeField] private GameObject idcardmanager;

    public bool idcardenabler = true; // The boolean switch

    void Update()
    {
        // Apply the active state based on the boolean switch
        if (idcard.activeSelf != idcardenabler)
            idcard.SetActive(idcardenabler);

        if (idcardmanager.activeSelf != idcardenabler)
            idcardmanager.SetActive(idcardenabler);
    }

}

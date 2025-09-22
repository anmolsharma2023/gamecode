using UnityEngine;

public class Toggleplayermovement : MonoBehaviour
{
  [SerializeField] Idcardinteractormanagerdata idcardinteractormanagerdata;
     FirstPersonController firstPersonController;
    //[SerializeField] Camera playermovementcamera;
    private void Start()
    {
        firstPersonController = idcardinteractormanagerdata.firstPersonController;
        //playermovementcamera = firstPersonController.playerCamera;
        if(firstPersonController == null)
        {
            Debug.Log("firstpersoncontroller is null");
        }
    }
    public void Toggleplayermobility()
    {
        firstPersonController.cameraCanMove = !(firstPersonController.cameraCanMove);
        firstPersonController.playerCanMove =!(firstPersonController.playerCanMove);
        firstPersonController.enableHeadBob =!(firstPersonController.enableHeadBob);
    }


}

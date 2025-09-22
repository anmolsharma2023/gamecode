using UnityEngine;

public class Idcardtoggler : MonoBehaviour
{
  [SerializeField] Idcardinteractormanagerdata idcardinteractormanagerdata;
    GameObject uiblur;
     GameObject idcard3d;
     GameObject idcardui;
    private void Start()
    {
        uiblur=idcardinteractormanagerdata.uiblur;
        idcard3d = idcardinteractormanagerdata.idcard3d;
        idcardui = idcardinteractormanagerdata.idcardui;
    }
    public void ToggleIdcard()
    {
        uiblur.SetActive(!uiblur.activeSelf);
        idcard3d.SetActive(!idcard3d.activeSelf);
        idcardui.SetActive(!idcardui.activeSelf); 
    }


}

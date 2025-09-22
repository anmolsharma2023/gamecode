using TMPro;
using UnityEngine;

public class Digitalclocktimecontrol : MonoBehaviour
{
    [SerializeField] Gameclocktime gameclocktime;
    [SerializeField] TextMeshPro digitalclocktext;

    private void Update()
    {
        digitalclocktext.text = gameclocktime.gameTime.ToString("hh:mm");
    }



}

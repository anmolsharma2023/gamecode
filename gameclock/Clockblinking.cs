using TMPro;
using UnityEngine;

public class Clockblinking : MonoBehaviour
{
    [SerializeField] private float visibleTime = 2f;   // how long text stays visible
    [SerializeField] private float hiddenTime = 0.1f;  // how long text is invisible
    [SerializeField] private TextMeshPro tmpText;
  //  private TextMeshProUGUI tmpTextUI;

    private float timer;
    private bool isVisible = true;

    private void Awake()
    {
        tmpText = GetComponent<TextMeshPro>();
      //  tmpTextUI = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (isVisible && timer >= visibleTime)
        {
            SetAlpha(0f); // hide
            isVisible = false;
            timer = 0f;
        }
        else if (!isVisible && timer >= hiddenTime)
        {
            SetAlpha(1f); // show
            isVisible = true;
            timer = 0f;
        }
    }

    private void SetAlpha(float alpha)
    {
        if (tmpText != null)
        {
            Color c = tmpText.color;
            c.a = alpha;
            tmpText.color = c;
        }
        //if (tmpTextUI != null)
        //{
        //    Color c = tmpTextUI.color;
        //    c.a = alpha;
        //    tmpTextUI.color = c;
        //}
    }


}

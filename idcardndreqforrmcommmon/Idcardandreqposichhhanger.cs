using UnityEngine;
using UnityEngine.PlayerLoop;

public class Idcardandreqposichhhanger : MonoBehaviour
{
    [SerializeField] Guardspawndata guardspawndata;
    [SerializeField] Transform leftposi;
    [SerializeField] Transform rightposi;
    [SerializeField] Transform cardshholder;

    private bool lastStartFromA;

    private void Start()
    {
        // Initialize at start
        lastStartFromA = guardspawndata.startFromA;
        UpdateCardshHolder(lastStartFromA);
    }

    private void Update()
    {
        if (guardspawndata.startFromA != lastStartFromA)
        {
            lastStartFromA = guardspawndata.startFromA;
            UpdateCardshHolder(lastStartFromA);
        }
    }

    private void UpdateCardshHolder(bool fromA)
    {
        if (fromA)
        {
            cardshholder.position = rightposi.position;
            cardshholder.rotation = rightposi.rotation;
        }
        else
        {
            cardshholder.position = leftposi.position;
            cardshholder.rotation = leftposi.rotation;
        }
    }





}

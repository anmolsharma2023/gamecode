using UnityEngine;

public class Dialoguemanagerdata : MonoBehaviour
{
    public string[] textsToShow = new string[0]; // holds multiple lines
    public bool isDialogueActive = false;
    public float timeForEachChar = 0.1f;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {
            // Placeholder lines
            textsToShow = new string[]
            {
            "Hello there, traveler!",
            "Welcome to our test dialogue system.",
            "Press P again anytime to restart.",
            "Good luck on your journey!"
            };

            isDialogueActive = true;
        }

    }


    }

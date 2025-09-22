using UnityEngine;
using System.Collections;
using TMPro;
public class Dialogueemanageraction : MonoBehaviour
{
    [SerializeField] private Dialoguemanagerdata dialogueManagerData;
    [SerializeField] private TextMeshProUGUI dialogueText; // Assign UI Text in Inspector

    private string[] textsToShow = new string[0];
    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private float timeForEachChar = 0.1f;

    private Coroutine typingCoroutine;

    //  new variable
    private bool waitingForNext = false;

    void Start()
    {
        if (dialogueManagerData == null || dialogueText == null)
        {
            Debug.LogError("DialogueManagerData or DialogueText not assigned!");
            return;
        }

        textsToShow = dialogueManagerData.textsToShow;
        isDialogueActive = dialogueManagerData.isDialogueActive;
        timeForEachChar = dialogueManagerData.timeForEachChar;

        if (isDialogueActive && textsToShow.Length > 0)
        {
            StartDialogue();
        }
    }

    void Update()
    {
        // Detect dialogue start
        if (!isDialogueActive && dialogueManagerData.isDialogueActive)
        {
            textsToShow = dialogueManagerData.textsToShow;
            timeForEachChar = dialogueManagerData.timeForEachChar;
            StartDialogue();
        }

        // 👇 Check for player click & release waiting
        if (waitingForNext && Input.GetMouseButtonDown(0))
        {
            waitingForNext = false;
        }
    }

    private void StartDialogue()
    {
        isDialogueActive = true;
        currentLineIndex = 0;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeAllDialogue());
    }

    private IEnumerator TypeAllDialogue()
    {
        while (currentLineIndex < textsToShow.Length)
        {
            string line = textsToShow[currentLineIndex];
            dialogueText.text = "";

            // Type out characters
            foreach (char c in line)
            {
                dialogueText.text += c;
                yield return new WaitForSeconds(timeForEachChar);
            }

            //  Wait for mouse click via boolean
            waitingForNext = true;
            yield return new WaitUntil(() => waitingForNext == false);

            currentLineIndex++;
        }

        // Reset after all lines are done
        dialogueText.text=string.Empty;
        isDialogueActive = false;
        dialogueManagerData.isDialogueActive = false;
        dialogueManagerData.textsToShow = new string[0];
        currentLineIndex = 0;
        typingCoroutine = null;
    }
}

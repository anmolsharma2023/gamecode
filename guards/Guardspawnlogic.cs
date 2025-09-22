using UnityEngine;
using System.Collections;
using System.Linq;
public class Guardspawnlogic : MonoBehaviour
{
    bool startFromA = true; // if true, guard starts from spawn point A, else from B
    
    Transform guardspawnpta;
    Transform guardspawnptb;
    GameObject guardwrbody;
    Transform[] guardstoppoints;

    [SerializeField] Idcardmanagerswitch idcardmanagerswitch;
    [SerializeField] Requestformmamagerswitch requestformmamagerswitch;
    [SerializeField] Passingdoormanager passingdoormanager;
    float velocity = 2f;
    Guardspawndata guardspawndata;

    private Coroutine currentRoutine; // store current coroutine so we can stop it when starting a new one
    private bool choiceMade = false;  // flag to signal if player pressed Y or N
    private KeyCode lastChoice;       // store the actual key pressed (Y or N)

    private void Start()
    {
        // Get required data from Guardspawndata script
        guardspawndata = GetComponent<Guardspawndata>();
        guardspawnpta = guardspawndata.guardspawnpta;
        guardspawnptb = guardspawndata.guardspawnptb;
        guardwrbody = guardspawndata.guardwrbody;
        velocity = guardspawndata.velocity;
        guardstoppoints = guardspawndata.guardstoppoints;
    }

    void Update()
    {
        startFromA=guardspawndata.startFromA;
        HandleStopPointUI();
        HandleGuardStartInput();
        HandleChoiceInput();
    }

    #region --- Input + UI Handlers ---

    private void HandleStopPointUI()
    {
        
        // Show/hide request form & ID card when guard is at a stop point
        bool atStop = guardspawndata.guardatstoppt;
        requestformmamagerswitch.reqformenabler = atStop;
            idcardmanagerswitch.idcardenabler = atStop;
        
    }

    private void HandleGuardStartInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            guardspawndata.guardatstoppt = false;
            if (currentRoutine != null) StopCoroutine(currentRoutine);

            // Instantly place guard at chosen start point
            Transform start = startFromA ? guardspawnpta : guardspawnptb;
            guardwrbody.transform.position = start.position;

            currentRoutine = StartCoroutine(GoToFirstStop());
        }
    }

    private void HandleChoiceInput()
    {
        if (passingdoormanager.gateOpen)
        {
            choiceMade = true;
            lastChoice = KeyCode.Y;
        }

        //if (Input.GetKeyDown(KeyCode.N))
        //{
        //    choiceMade = true;
        //    lastChoice = KeyCode.N;
        //}
    }

    #endregion

    #region --- Guard Routines ---

    private IEnumerator GoToFirstStop()
    {
        Transform start = startFromA ? guardspawnpta : guardspawnptb;
        Transform closestStop = GetClosestStop(start);

        if (closestStop != null)
        {
            yield return MoveToPoint(closestStop.position);
            yield return WaitForPlayerChoice();

            // Decide what to do next
            if (lastChoice == KeyCode.Y)
                yield return GoToEndPoint();
            //else if (lastChoice == KeyCode.N)
            //    yield return GoBackToStart();
        }
    }

    private IEnumerator GoToEndPoint()
    {
        Transform end = startFromA ? guardspawnptb : guardspawnpta;
        yield return MoveToPoint(end.position);
        Debug.Log("Guard reached END point.");
    }

    //private IEnumerator GoBackToStart()
    //{
    //    Transform start = startFromA ? guardspawnpta : guardspawnptb;
    //    yield return MoveToPoint(start.position);
    //    Debug.Log("Guard returned to START point.");
    //}

    #endregion

    #region --- Helper Functions ---

    private Transform GetClosestStop(Transform from)
    {
        return guardstoppoints
            .OrderBy(p => Vector3.Distance(from.position, p.position))
            .FirstOrDefault();
    }

    private IEnumerator WaitForPlayerChoice()
    {
        if(!passingdoormanager.gateOpen){ guardspawndata.guardatstoppt = true; }
        choiceMade = false;

        // Wait until player presses Y or N
        yield return new WaitUntil(() => choiceMade);

        guardspawndata.guardatstoppt = false;
        Debug.Log("Player made choice: " + lastChoice);
    }

    private IEnumerator MoveToPoint(Vector3 target)
    {
        while (Vector3.Distance(guardwrbody.transform.position, target) > 0.05f)
        {
            guardwrbody.transform.position = Vector3.MoveTowards(
                guardwrbody.transform.position,
                target,
                velocity * Time.deltaTime
            );
            yield return null;
        }
    }

    #endregion
}

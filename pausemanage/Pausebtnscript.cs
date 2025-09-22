using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Pausebtnscript : MonoBehaviour
{
    public bool ispaused=false;
    [SerializeField] private UnityEvent pauseresumeevent;
    [SerializeField] private GameObject pausecanvas;
    [SerializeField] private FirstPersonController personController;
    [SerializeField] Idcardmanagerswitch idcardmanagerswitch;
    [SerializeField] Requestformmamagerswitch requestformmamagerswitch;
    [SerializeField] Guardspawndata guardspawndata;
    void Update()
    {
        // If Esc is pressed, toggle pause/resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
           // Pausescreencome();
            Pauseresumetoggle();
        }
    }

    // Call this function whenever you want to invoke the UnityEvent
    public void Pauseresumetoggle()
    {
        Debug.Log("pause resume Event Triggered!");
    
        pauseresumeevent?.Invoke();
    }

    public void Pausescreencome()
    {
        ispaused = !ispaused;
  
        if (pausecanvas == null) return;

        bool isActive = pausecanvas.activeSelf;

        // Toggle active state
        pausecanvas.SetActive(!isActive);

        if (!isActive)
        {
            // If we just activated pause screen → stop game time
            Time.timeScale = 0f;
          //  Debug.Log("Game Paused");
        }
        else
        {
            // If we just closed pause screen → resume game time
            Time.timeScale = 1f;
          //  Debug.Log("Game Resumed");
        }
    }
    public void ToggleCursorLock()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None; // Unlock cursor
            Cursor.visible = true; // Make it visible
            Debug.Log("Cursor Unlocked");
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked; // Lock cursor to center
            Cursor.visible = false; // Hide it
            Debug.Log("Cursor Locked");
        }
    }

    public void Toggleplayerrotation()
    {
        personController.cameraCanMove=!personController.cameraCanMove;
    }

    public void Quitbutton(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }


}

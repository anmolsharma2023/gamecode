using UnityEngine;
using UnityEngine.SceneManagement;

public class Startuilogic : MonoBehaviour
{
    // Method to change scene by scene index
    public void ChangeScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void Quittingapplication()
    {
        Application.Quit();
    }




}

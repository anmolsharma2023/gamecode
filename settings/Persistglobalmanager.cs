using UnityEngine;

public class Persistglobalmanager : MonoBehaviour
{
    private static Persistglobalmanager instance;

    private void Awake()
    {
        // Check if an instance already exists
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // destroy duplicate
            return;
        }

        // Assign the first instance
        instance = this;
        DontDestroyOnLoad(gameObject); // make persistent across scenes
    }

}

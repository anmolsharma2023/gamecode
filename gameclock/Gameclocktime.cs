using System;
using UnityEngine;

public class Gameclocktime : MonoBehaviour
{
    [Header("UI")]
  //  [SerializeField] private Text clockText; // Assign a UI Text (or TextMeshProUGUI)

    [Header("Settings")]
    [SerializeField] private int startHour = 8;   // starting hour (0–23)
    [SerializeField] private int startMinute = 30; // starting minute (0–59)
    [SerializeField] private float gameHourToRealMinutes = 1.66f; // 1 game hour = 1.66 real minutes

    public DateTime gameTime;     // stores the current game time
    private float secondsPerGameHour;
    private float gameSecondsPerRealSecond;

    private void Start()
    {
        // Setup starting game time
        gameTime = new DateTime(1, 1, 1, startHour, startMinute, 0);

        // How many real seconds = 1 game hour
        secondsPerGameHour = gameHourToRealMinutes * 60f; // convert minutes to seconds

        // How many game seconds pass each real second
        gameSecondsPerRealSecond = 3600f / secondsPerGameHour; // 3600 = seconds in game hour
    }

    private void Update()
    {
        // Advance game timezzzz
        gameTime = gameTime.AddSeconds(Time.deltaTime * gameSecondsPerRealSecond);
        //Debug.Log("the game time is "+gameTime.ToString("HH:mm"));
        // Update UI text in HH:MM format
        //if (clockText != null)
        //{
        //    clockText.text = gameTime.ToString("HH:mm");
        //}
    }
}

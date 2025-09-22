using System;
using UnityEngine;

public class Clockhandsmover : MonoBehaviour
{
    [SerializeField] Gameclocktime gameclocktime;
    [SerializeField] Transform hourhand;
    [SerializeField] Transform minutehand;
    private DateTime gameTime;

    private void Update()
    {
        gameTime = gameclocktime.gameTime;
        Debug.Log(gameTime);
        float hourRotation = (gameTime.Hour % 12 + gameTime.Minute / 60f) * 30f; // 360/12 = 30 degrees per hour
        float minuteRotation = gameTime.Minute * 6f; // 360/60 = 6 degrees per minute
        hourhand.localRotation = Quaternion.Euler(0, hourRotation, -43.66f);
        minutehand.localRotation = Quaternion.Euler(0, minuteRotation, 0);
    }

}

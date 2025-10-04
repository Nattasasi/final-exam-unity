using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseGame : MonoBehaviour
{
    public GameObject pauseScreen;
    public bool isPaused = false;
    // Start is called before the first frame update
    void Start()
    {
        isPaused = false;
        Time.timeScale = 1f;
        // Make sure the pause screen is initially hidden
        if (pauseScreen != null)
        {
            pauseScreen.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check if ESC key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // Method to toggle pause state
    public void TogglePause()
    {
        isPaused = !isPaused;
        
        if (pauseScreen != null)
        {
            pauseScreen.SetActive(isPaused);
        }
        
        // Pause or resume the game by setting Time.timeScale
        Time.timeScale = isPaused ? 0f : 1f;
        
        Debug.Log(isPaused ? "Game Paused" : "Game Resumed");
    }
}

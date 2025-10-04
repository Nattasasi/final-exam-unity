using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuButton : MonoBehaviour
{
    private Button button;
    public GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        // Get the Button component attached to this GameObject
        button = GetComponent<Button>();
        
        // Add listener to the button's onClick event
        if (button != null)
        {
            button.onClick.AddListener(LoadSceneFromButtonText);
        }
        else
        {
            Debug.LogError("MenuButton script requires a Button component!");
        }
    }
    

    // Method to load scene based on button text
    void LoadSceneFromButtonText()
    {
        // Get the button's TextMeshPro component
        TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();

        if (buttonText != null)
        {
            string sceneName = buttonText.text;
            Debug.Log("Button clicked: " + sceneName);

            // Check if the button text is "Resume"
            if (sceneName.ToLower() == "resume")
            {
                // Find the PauseGame script and resume the game
                PauseGame pauseGame = FindObjectOfType<PauseGame>();
                if (pauseGame != null && pauseGame.isPaused)
                {
                    pauseGame.TogglePause();
                    Debug.Log("Game resumed via Resume button");
                }
                else
                {
                    Debug.LogWarning("PauseGame script not found or game is not paused");
                }
            }
            // Check if the button text is "Restart"
            else if (sceneName.ToLower() == "restart")
            {
                // Reload the current scene
                string currentScene = SceneManager.GetActiveScene().name;
                Debug.Log("Restarting current scene: " + currentScene);
                SceneManager.LoadScene(currentScene);
            }
            // Check if the button text is "BackButton"
            else if (buttonText.text.ToLower().Contains("back"))
            {
                // Load the MainMenu scene
                Debug.Log("Loading MainMenu scene");
                SceneManager.LoadScene("MainMenu");
            }
            else
            {
                // Load the scene with the same name as the button text
                SceneManager.LoadScene(sceneName);
            }
        }
        else
        {
            Debug.LogError("Button does not have a TextMeshProUGUI component as a child!");
        }
    }
}

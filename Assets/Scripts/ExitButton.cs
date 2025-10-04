using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    private Button button;

    // Start is called before the first frame update
    void Start()
    {
        // Get the Button component attached to this GameObject
        button = GetComponent<Button>();
        
        // Add listener to the button's onClick event
        if (button != null)
        {
            button.onClick.AddListener(ExitGame);
        }
        else
        {
            Debug.LogError("ExitButton script requires a Button component!");
        }
    }

    // Method to exit the game
    void ExitGame()
    {
        Debug.Log("Exiting game...");
        
        #if UNITY_EDITOR
            // If running in the Unity Editor, stop play mode
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // If running as a built application, quit the application
            Application.Quit();
        #endif
    }
}

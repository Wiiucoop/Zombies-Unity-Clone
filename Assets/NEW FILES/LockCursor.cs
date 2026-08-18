using UnityEngine;
using System.Collections;

public class LockCursor : MonoBehaviour
{


    void Start()
    {
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }

    void DidLockCursor()
    {
        Debug.Log("Locking cursor");

        // Disable the button
        //guiTexture.enabled = false;
    }

    // Called when the cursor is being unlocked
    // or by a script calling Screen.lockCursor = false;
    void DidUnlockCursor()
    {
        Debug.Log("Unlocking cursor");
        Time.timeScale = 0;
        // Show the button again
        // guiTexture.enabled = true;
    }

    private bool wasLocked = false;

    void Update()
    {
        // In standalone player we have to provide our own key
        // input for unlocking the cursor
        if (Input.GetKeyDown("escape"))
        {
            Cursor.lockState = CursorLockMode.None; // Usually escape unlocks the cursor, change to Locked if you intended otherwise
            Cursor.visible = true;
        }

        // Did we lose cursor locking?
        // eg. because the user pressed escape
        // or because he switched to another application
        bool isLocked = (Cursor.lockState == CursorLockMode.Locked);

        if (!isLocked && wasLocked)
        {
            wasLocked = false;
            DidUnlockCursor();
        }
        // Did we gain cursor locking?
        else if (isLocked && !wasLocked)
        {
            wasLocked = true;
            DidLockCursor();
        }
    }

    void OnGUI()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (GUI.Button(new Rect(Screen.width - 120, 20, 100, 30), "Lock Cursor"))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1;
            }
        }
    }
}
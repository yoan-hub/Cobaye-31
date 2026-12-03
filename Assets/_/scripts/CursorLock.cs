using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Put on the Player (or any object) in every LEVEL scene (not in menus).
// Locks and hides the mouse for first-person play. If the mouse gets released
// (Esc, alt-tab, or the browser asking for a click on itch.io), clicking locks it again.
public class CursorLock : MonoBehaviour
{
    bool released;

    void Start()
    {
        Lock();
    }

    void Update()
    {
        // lost the lock for any reason (Esc, alt-tab, browser rules)
        if (Cursor.lockState != CursorLockMode.Locked) released = true;

        if (released && ClickPressed()) Lock();
    }

    void OnApplicationFocus(bool focused)
    {
        if (focused) Lock();
    }

    // Leaving the level / turning this off gives the mouse back (for menus, lose screen...)
    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Lock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        released = false;
    }

    bool ClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
}

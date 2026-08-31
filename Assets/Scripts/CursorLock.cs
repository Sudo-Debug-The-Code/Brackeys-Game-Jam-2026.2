using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CursorLock : MonoBehaviour
{
    private bool locked;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        locked = false;
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name != "Main")
            return;

        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused)
            return;

        if (!locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            locked = true;
        }
    }
}
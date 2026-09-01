using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CursorLock : MonoBehaviour
{
    public static CursorLock Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UnlockCursor();
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name != "Main") return;
        if (MenuManager.Instance != null && MenuManager.Instance.IsPaused) return;

#if UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
#else
        if (Mouse.current != null && Cursor.lockState != CursorLockMode.Locked && Mouse.current.leftButton.wasPressedThisFrame) LockCursor();
#endif
    }

    public void LockCursor()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
#else
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
#endif
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnGameResumed()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
#else
        LockCursor();
#endif
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
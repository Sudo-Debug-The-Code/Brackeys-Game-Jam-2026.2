using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [SerializeField] private GameObject _pauseUIPrefab;
    [SerializeField] private GameObject _loseUIPrefab;
    [SerializeField] private GameObject _winUIPrefab;

    private GameObject _pauseUI;
    private GameObject _loseUI;
    private GameObject _winUI;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        DestroyRuntimeUI();

        SceneManager.LoadScene("Main");
    }

    private void PauseGame()
    {
        if (IsPaused || _pauseUI != null)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        _pauseUI = Instantiate(_pauseUIPrefab, transform);

        if (CursorLock.Instance != null)
        {
            CursorLock.Instance.UnlockCursor();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        if (_pauseUI != null)
        {
            Destroy(_pauseUI);
            _pauseUI = null;
        }

        if (CursorLock.Instance != null)
            CursorLock.Instance.OnGameResumed();
    }

    public void OnPause()
    {
        if (SceneManager.GetActiveScene().name != "Main")
            return;

        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void LoseGame()
    {
        if (_loseUI != null)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        if (_pauseUI != null)
        {
            Destroy(_pauseUI);
            _pauseUI = null;
        }

        _loseUI = Instantiate(_loseUIPrefab, transform);

        if (CursorLock.Instance != null)
            CursorLock.Instance.UnlockCursor();

        StartCoroutine(BackToMenuRoutine());
    }

    private IEnumerator BackToMenuRoutine()
    {
        yield return new WaitForSecondsRealtime(10f);

        LoadMainMenu();
    }

    public void WinGame()
    {
        if (_winUI != null)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        if (_pauseUI != null)
        {
            Destroy(_pauseUI);
            _pauseUI = null;
        }

        _winUI = Instantiate(_winUIPrefab, transform);

        if (CursorLock.Instance != null)
            CursorLock.Instance.UnlockCursor();
    }

    public void RetryGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        IsPaused = false;
        Time.timeScale = 1f;

        DestroyRuntimeUI();

        if (CursorLock.Instance != null)
            CursorLock.Instance.UnlockCursor();

        SceneManager.LoadScene("Main");
    }

    public void LoadMainMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        DestroyRuntimeUI();

        if (CursorLock.Instance != null)
            CursorLock.Instance.UnlockCursor();
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        SceneManager.LoadScene("Menu");
    }

    private void DestroyRuntimeUI()
    {
        if (_pauseUI != null)
        {
            Destroy(_pauseUI);
            _pauseUI = null;
        }

        if (_loseUI != null)
        {
            Destroy(_loseUI);
            _loseUI = null;
        }

        if (_winUI != null)
        {
            Destroy(_winUI);
            _winUI = null;
        }
    }

    public void QuitGame()
    {
#if !UNITY_WEBGL
        Application.Quit();
#endif
    }

    public void SetVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume(Mathf.Clamp01(value));
    }
}
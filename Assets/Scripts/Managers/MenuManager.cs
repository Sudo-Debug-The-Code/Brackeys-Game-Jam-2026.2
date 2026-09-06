using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [SerializeField] private GameObject _pauseUIPrefab;
    [SerializeField] private GameObject _loseUIPrefab;
    [SerializeField] private GameObject _winUIPrefab;
    private Coroutine _backToMenuCoroutine;

    private GameObject _pauseUI;
    private GameObject _loseUI;
    private GameObject _winUI;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log($"[Music Manager] Destroyed a temporary duplicate in scene: {SceneManager.GetActiveScene().name}");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void OnEnable()
    {
        // Only the real instance hooks up to the event system
        if (Instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    void OnDisable()
    {
        // Only the real instance unhooks when the game completely shuts down
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    public void PlayGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        DestroyRuntimeUI();
        
        AudioManager.Instance.StopMusic();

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
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[Music Manager] Scene loaded: {scene.name}");
        
        if (scene.name == "Menu")
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MenuMusic);
        }
        else
        {
            AudioManager.Instance.StopMusic();
        }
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

        _backToMenuCoroutine = StartCoroutine(BackToMenuRoutine());
    }

    private IEnumerator BackToMenuRoutine()
    {
        yield return new WaitForSecondsRealtime(10f);

        _backToMenuCoroutine = null;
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
        if (_backToMenuCoroutine != null)
        {
            StopCoroutine(_backToMenuCoroutine);
            _backToMenuCoroutine = null;
        }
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
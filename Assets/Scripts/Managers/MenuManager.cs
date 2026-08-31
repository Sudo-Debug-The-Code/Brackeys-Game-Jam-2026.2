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

        SceneManager.LoadScene("Main");
    }

    private void PauseGame()
    {
        if (_pauseUI != null)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        _pauseUI = Instantiate(_pauseUIPrefab, transform);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;

        if (_pauseUI != null)
        {
            Destroy(_pauseUI);
            _pauseUI = null;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        Instantiate(_loseUIPrefab, transform);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(BackToMenuRoutine());
    }

    private IEnumerator BackToMenuRoutine()
    {
        yield return new WaitForSecondsRealtime(10f);

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }

    public void WinGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        Instantiate(_winUIPrefab, transform);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RetryGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Main");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SetVolume(float value)
    {
        AudioManager.Instance.SetVolume(Mathf.Clamp01(value));
    }

    public void OnPause()
    {
        if (SceneManager.GetActiveScene().name == "Main")
        {
            if (IsPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void LoadMainMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }
}
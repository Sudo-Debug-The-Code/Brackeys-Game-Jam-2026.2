using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [SerializeField] private GameObject _pauseUIPrefab;
    [SerializeField] private GameObject _loseUIPrefab;
    [SerializeField] private GameObject _winUIPrefab;

    private GameObject _pauseUI;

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
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }
    
    private void PauseGame()
    {
        Time.timeScale = 0f;
        _pauseUI = Instantiate(_pauseUIPrefab);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        Destroy(_pauseUI);
    }
    
    public void LoseGame()
    {
        Time.timeScale = 0f;
        Instantiate(_loseUIPrefab);
    }
    
    public void WinGame()
    {
        Time.timeScale = 0f;
        Instantiate(_winUIPrefab);
    }
    
    public void RetryGame()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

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
        if(SceneManager.GetActiveScene().name == "Main")
        {
            PauseGame();
        }
    }
}

using System;
using System.Collections;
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
        Time.timeScale = 1f;
    }

    private void PauseGame()
    {
        if(_pauseUI==null)
        {
            Time.timeScale = 0f;
            _pauseUI = Instantiate(_pauseUIPrefab, transform);
            
            Cursor.lockState = CursorLockMode.None; 
            Cursor.visible = true;
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        Destroy(_pauseUI);
        
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    public void LoseGame()
    {
        Time.timeScale = 0f;
        Instantiate(_loseUIPrefab, transform);
        StartCoroutine(BackToMenuRoutine());
    }

    private IEnumerator BackToMenuRoutine()
    {
        yield return new WaitForSeconds(10f);
        SceneManager.LoadScene("Menu");
    }

    public void WinGame()
    {
        Time.timeScale = 0f;
        Instantiate(_winUIPrefab, transform);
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
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}

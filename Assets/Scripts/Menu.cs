using UnityEngine;

public class Menu : MonoBehaviour
{
    public void OnPlayClick()
    {
        MenuManager.Instance?.PlayGame();
    }

    public void OnQuitClick()
    {
        MenuManager.Instance?.QuitGame();
    }

    public void OnRetryClick()
    {
        MenuManager.Instance?.RetryGame();
    }

    public void OnResumeClick()
    {
        MenuManager.Instance?.ResumeGame();
    }

    public void OnVolumeChanged(float value)
    {
        MenuManager.Instance?.SetVolume(value);
    }
    public void OnMainMenuClick()
    {
        MenuManager.Instance?.LoadMainMenu();
    }
}

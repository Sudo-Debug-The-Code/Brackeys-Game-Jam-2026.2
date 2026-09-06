using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip Phone_Message;
    public AudioClip MenuMusic;
    public AudioClip ChaseMusic;
    public AudioClip GateUp;
    public AudioClip GateDown;
    

    [Header("--- Audio Sources ---")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip == clip) return;
        
        musicSource.clip = clip;
        if (musicSource.clip == ChaseMusic)     // Chase music, don't loop.
        {
            musicSource.loop = false;
        }
        else
        {
            musicSource.loop = true;
        }
        musicSource.Play();
    }
    
    public void StopMusic()
    {
        if(musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
        sfxSource.volume = volume;
    }
}


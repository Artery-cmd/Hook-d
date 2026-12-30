using UnityEngine;
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    private AudioSource musicSource;
    public AudioClip journeyMusic;
    public AudioClip endlessMusic;
    public AudioClip menuMusic;
    public bool musicEnabled = true;
    void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void Update()
    {
        if (!musicEnabled)
        {
            if (musicSource.isPlaying)
            {
                musicSource.Stop();
            }
            return;
        }
        else
        {
         switch (GameData.mode)
            {
                case Gamemode.Journey:
                 if (musicSource.clip != journeyMusic)
                 {
                    musicSource.clip = journeyMusic;
                    musicSource.Play();
                 }
                break;

                case Gamemode.Endless:
                 if (musicSource.clip != endlessMusic)
                 {
                    musicSource.clip = endlessMusic;
                    musicSource.Play();
                 }
                break;

                case Gamemode.Menu:
                if (musicSource.clip != menuMusic)
                {
                    musicSource.clip = menuMusic;
                    musicSource.Play();
                }
                break;
            }
        }
    }

}
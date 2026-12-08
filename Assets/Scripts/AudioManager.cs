using UnityEngine;

//This is a script that focuses around streamlining all audio based effects through this.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    public AudioClip backgroundMusic;
    public float masterVolume = 0.7f;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        /*
        //This is a setting that is meant to change the volume based on the player's chosen idea, but it was removed due to not being able to set that value in game.
        if (PlayerPrefs.GetFloat("volume") == null)
        {
            PlayerPrefs.SetFloat("volume", 0.7f);
            PlayerPrefs.Save();
            masterVolume = PlayerPrefs.GetFloat("volume");
        } else {
            masterVolume = PlayerPrefs.GetFloat("volume");
        }
        */
    }
    
    //Sets the volume and starts playing the background music.
    void Start()
    {
        AudioListener.volume = masterVolume;
        PlayMusic(backgroundMusic);
    }

    //Since the master volume can be updated outside of this script, it checks to see if it has changed and sets it to that
    void Update()
    {
       AudioListener.volume = masterVolume; 
       PlayerPrefs.SetFloat("volume", masterVolume);
       PlayerPrefs.Save();
    }
    
    //Plays the music that is selected, makes sure that the music is looping.
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
    

    //Plays a sound effect based on the current audio settings.
    public void PlaySoundEffect(AudioClip clip, float volume){
        if (volume == null) volume = 1f;
        float trueVolume = masterVolume * volume;
        sfxSource.PlayOneShot(clip, 1f);
    }
}
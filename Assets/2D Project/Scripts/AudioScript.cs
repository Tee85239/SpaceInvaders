using UnityEngine;

public class AudioScript : MonoBehaviour
{

    public static AudioScript Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip playerDeath;
    public AudioClip enemyDeath;
    public AudioClip playerShoot;
    public AudioClip enemyShoot;
    public AudioClip backround;

    [SerializeField]
    private AudioSource sfxSource;
    [SerializeField]
    private AudioSource playMusic;

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

    }

    private void Start()
    {
        playBackround(backround);
    }




    public void playPlayerdeath()
    {
        sfxSource.PlayOneShot(playerDeath);
    }

    public void playEnemydeath() 
    { 
        sfxSource.PlayOneShot(enemyDeath);
    }
    public void playPlayerShoot() 
    {
        print("sound play");
        sfxSource.PlayOneShot(playerShoot);
    }
    public void playEnemyShoot() 
    { 
        sfxSource.PlayOneShot(enemyShoot);
    }

    public void playBackround(AudioClip clip)
    {
        playMusic.clip = clip;
        playMusic.loop = true;
        playMusic.Play();

    }


}

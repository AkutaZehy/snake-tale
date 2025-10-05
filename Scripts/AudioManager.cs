using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sound Effects")]
    public AudioClip bumpWallSound;
    public AudioClip invalidMoveSound;
    public AudioClip gameOverSound;
    public AudioClip levelCompleteSound;
    public AudioClip eatSound;
    public AudioClip plateDownSound;
    public AudioClip plateUpSound;
    public AudioClip uiClickSound;

    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            sfxSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}

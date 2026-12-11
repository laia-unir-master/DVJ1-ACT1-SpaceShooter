using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public const string MusicVolumeKey = "MusicVolume";
    public const string SfxVolumeKey = "SfxVolume";
    public const float DefaultMusicVolume = 0.4f;
    public const float DefaultSfxVolume = 0.7f;

    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Space]
    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Space]
    [Header("Clips")]
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip enemyShootClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip bombClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip powerUpClip;
    [SerializeField] private AudioClip gameOverClip;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, DefaultMusicVolume);
        float sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, DefaultSfxVolume);

        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        musicSlider.SetValueWithoutNotify(musicVolume);
        sfxSlider.SetValueWithoutNotify(sfxVolume);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
    }

    public void SetSfxVolume(float volume)
    {
        sfxSource.volume = volume;
        PlayerPrefs.SetFloat(SfxVolumeKey, volume);
    }

    public void PlayShoot()
    {
        PlaySfx(shootClip);
    }

    public void PlayEnemyShoot()
    {
        PlaySfx(enemyShootClip);
    }

    public void PlayExplosion()
    {
        PlaySfx(explosionClip);
    }

    public void PlayBomb()
    {
        PlaySfx(bombClip);
    }

    public void PlayHurt()
    {
        PlaySfx(hurtClip);
    }

    public void PlayPowerUp()
    {
        PlaySfx(powerUpClip);
    }

    public void PlayGameOver()
    {
        musicSource.Stop();
        PlaySfx(gameOverClip);
    }

    public void SetMusicPaused(bool paused)
    {
        if (paused)
        {
            musicSource.Pause();
        }
        else
        {
            musicSource.UnPause();
        }
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
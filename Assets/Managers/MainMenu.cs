using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private AudioSource musicSource;

    void Start()
    {
        musicSource.volume = PlayerPrefs.GetFloat(AudioManager.MusicVolumeKey, AudioManager.DefaultMusicVolume);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
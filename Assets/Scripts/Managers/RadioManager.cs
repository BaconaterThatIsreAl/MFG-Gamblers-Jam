
using UnityEngine;

public class RadioManager : MonoBehaviour
{
    public static RadioManager Instance;

    [Header("Radio Settings")]
    public AudioSource musicSource;
    public AudioClip[] tracks;

    private int currentTrack = -1;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void NextTrack()
    {
        if (musicSource == null || tracks.Length == 0)
            return;

        currentTrack++;

        if (currentTrack >= tracks.Length)
        {
            TurnOff();
            return;
        }

        PlayTrack();
    }

    void PlayTrack()
    {
        if (tracks[currentTrack] == null)
            return;

        musicSource.Stop();
        musicSource.clip = tracks[currentTrack];
        musicSource.loop = true;
        musicSource.Play();

        Debug.Log("Now playing: " + tracks[currentTrack].name);
    }

    void TurnOff()
    {
        currentTrack = -1;

        musicSource.Stop();
        musicSource.clip = null;

        Debug.Log("Radio turned off.");
    }
}

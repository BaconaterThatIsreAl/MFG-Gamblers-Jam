using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShiftManager : MonoBehaviour
{
    public static ShiftManager instance;
    
    public enum GameState
    {
        Calendar,
        Playing,
        Finishing,
        Reviewing
    }

    [System.Serializable]
    public class ShiftSettings
    {
        public float shiftLength = 480.0f;
        public string shiftName;

        [Header("Difficulty stuff")]
        public float lossMultiplier = 1f;
        public float refillMultiplier = 1f;
        [Range(0f, 1f)]
        public float requestThreshold = 0.25f;

        [Header("Audio tracks lalalala")]
        public AudioClip music;

        [Header("Spoooooky Events")]
        public bool lightsDim = false;
        [Header("Door")]
        public bool doorOpen = false;
        public bool blindsOpen = false;
        public bool OutsideLightOn = false;
        [Header("Papers")]
        public bool radioGlitch = false;
        [Header("Forest")]
        public bool wolfEyes = false;
    }
    [Header("Scenes")]
    public string calendarScene = "Calendar";
    public string doorScene = "Door";
    [Header("Settings")]
    public ShiftSettings[] shifts = new ShiftSettings[5];
    public int currentShift = 0;
    public GameState currentState = GameState.Calendar;
    [Header("Managers")]
    public RequestManager requestManager;
    public AudioSource musicSource;
    [Header("End Affects")]
    [Range(0f, 1f)]
    public float overlayAlpha = 0.5f;
    public float fadeDuration = 4f;


    private int selectedShift = -1;
    private bool shiftStarted = false;
    private bool fadeFinished = false;

    [SerializeField] private float timeRemaining;
    public float TimeRemaining => timeRemaining;

    const string UnlockedKey = "Unlocked Shifts";
    const string SelectedKey = "Selected Shift";

    private DoorSceneManager doorController;
    private Coroutine fadeCoroutine;
    
    void Awake()
    {
        Debug.Log("SHIFT MANAGER AWAKENING");
        Debug.Log("Object name: " + gameObject.name);

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        selectedShift = PlayerPrefs.GetInt(SelectedKey, -1);
    }


    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        if (requestManager == null)
        {
            requestManager = FindAnyObjectByType<RequestManager>();
        }

        SceneEffects();
    }

    void Update()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;
        

        if(timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndShift();
        }
    }

    // Basically the calander manageron
    public void TestCalendarButton()
    {
        Debug.Log("TEST CALENDAR BUTTON PRESSED!");


        selectedShift = 0;

        Debug.Log("Selected shift forced to: " + selectedShift);

        SceneManager.LoadScene(doorScene);
    }

    public void SelectShift(int shiftIndex)
    {
       
        Debug.Log("SELECTSHIFT FUNCTION ENTERED!");

        Debug.Log("Received index: " + shiftIndex);

        if (shiftIndex < 0 || shiftIndex >= shifts.Length)
        {
            Debug.LogError("INVALID SHIFT INDEX!");
            return;
        }

        Debug.Log("Index is valid!");
        selectedShift = shiftIndex;
        PlayerPrefs.SetInt(SelectedKey, selectedShift);
        PlayerPrefs.Save();

        selectedShift = shiftIndex;

        Debug.Log("Selected shift: " + selectedShift);

        Debug.Log("Attempting scene transition!");

        SceneManager.LoadScene("Door");
    }


    public void StartShift(int shiftIndex)
    {
        if (shiftIndex < 0 || shiftIndex >= shifts.Length)
        {
            return;
        }

        currentShift = shiftIndex;
        ShiftSettings settings = shifts[currentShift];
        timeRemaining = settings.shiftLength;
        currentState = GameState.Playing;
        shiftStarted = true;
        fadeFinished = false;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        if (doorController != null)
        {
            doorController.ResetClosingVisuals();
        }

        // difficulty scalingg (The part we're all actually here for ngl)
        if (requestManager != null)
        {
            requestManager.lossMultiplier = settings.lossMultiplier;
            requestManager.refillMultiplier = settings.refillMultiplier;
            requestManager.requestThreshold = settings.requestThreshold;

            requestManager.Configure();
        }

        // Gonna keep this pseudo music changing function till I implement the radio (thinking emoji)
        if (musicSource != null)
        {
            if (settings.music != null)
            {
                musicSource.Stop();

                musicSource.clip = settings.music;
                musicSource.loop = true;
                musicSource.Play();
            }
            else
            {
                musicSource.Stop();
                musicSource.clip = null;
            }
        }

        SceneEffects();
        // test that the shifts are working 
        Debug.Log("Beggining " + settings.shiftName);
    }

    void EndShift()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Finishing;
        fadeFinished = false;
        SceneEffects();
        // Force players back to the door scene
        if (SceneManager.GetActiveScene().name != doorScene)
        {
            SceneManager.LoadScene(doorScene);
            return;
        }

        Fade();

    }

    public void Fade()
    {
        if (currentState != GameState.Finishing)
        {
            return;
        }
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeToBlack());
    }

    IEnumerator FadeToBlack()
    {
        CanvasGroup overlay = doorController.overlay;

        if (overlay == null)
        {
            fadeFinished = true;
            yield break;
        }

        overlay.gameObject.SetActive(true);
        overlay.blocksRaycasts = false;
        overlay.interactable = false;

        float elapsed = 0f;
        float startingAlpha = overlay.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            overlay.alpha = Mathf.Lerp(startingAlpha, overlayAlpha, elapsed / fadeDuration);
            yield return null;
        }
        overlay.alpha = overlayAlpha;
        fadeFinished = true;
    }


    public void DoorClick()
    {
        if (currentState != GameState.Finishing || !fadeFinished)
        {
            return;
        }

        currentState = GameState.Reviewing;

        if (doorController != null && doorController.reviewPage != null)
        {
            doorController.reviewPage.SetActive(true);
        }
        // TODO: Make sure you get the art for this later when glitxh gets back from work!!!!

        NextShiftUnlock();
    }

    public void CalendarReturn()
    {
        if (currentState != GameState.Reviewing)
        {
            Debug.LogWarning("Cannot return: Current state is " + currentState);
            return;
        }

        currentState = GameState.Calendar;

        shiftStarted = false;
        fadeFinished = false;
        selectedShift = -1;
        timeRemaining = 0f;


        if (musicSource != null)
        {
            musicSource.Stop();
        }

        SceneManager.LoadScene(calendarScene);
    }

    public void NextShiftUnlock()
    {
        int unlocked = GetUnlockedShifts();
        int nextShift = currentShift + 1;
        if (nextShift >= unlocked && nextShift < shifts.Length)
        {
            PlayerPrefs.SetInt(UnlockedKey, nextShift + 1);
            PlayerPrefs.Save();
        }    
    }

    public static int GetUnlockedShifts()
    {
        return PlayerPrefs.GetInt(UnlockedKey, 1);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("SCENE LOADED: " + scene.name);
        Debug.Log("Current state: " + currentState);
        Debug.Log("Selected shift: " + selectedShift);
        Debug.Log("Shift started: " + shiftStarted);

        doorController = FindAnyObjectByType<DoorSceneManager>();

        if (scene.name == doorScene)
        {
            Debug.Log("Door scene detected.");

            if (currentState == GameState.Calendar && !shiftStarted)
            {
                if (selectedShift >= 0 && selectedShift < shifts.Length)
                {
                    Debug.Log("Starting shift: " + selectedShift);

                    StartShift(selectedShift);
                }
                else
                {
                    Debug.LogError("NO VALID SHIFT SELECTED! Index: " + selectedShift);
                }
            }
        }

        SceneEffects();

        Debug.Log("============================");
    }

    // the (sparkles) aesthetics (sparkles)
    public void SceneEffects()
    {
        bool dark = currentState == GameState.Finishing || currentState == GameState.Reviewing;

        ShiftSceneVisuals[] visuals = FindObjectsByType<ShiftSceneVisuals>();

        foreach (ShiftSceneVisuals visual in visuals)
        {
            visual.SetDark(dark);
        }
    }

    public ShiftSettings GetCurrentSettings()
    {
        if (currentShift < 0 || currentShift >= shifts.Length)
        {
            return null;
        }
        return shifts[currentShift];
    }
}

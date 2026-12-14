using UnityEngine;

public class RequestManager : MonoBehaviour
{
    [Header("Sector (F) References")] //Omg Sector F reference no wayyy lets freaking goooo. Make sure to watch my hit indie show Sector: F when it releases eventually
    public SectorRequests[] sectors;

    [Header("Shift Difficulty")]
    public float lossMultiplier = 1f;
    public float refillMultiplier = 1f;
    [Range(0f, 1f)]
    public float requestThreshold = 0.25f;
    
    private static RequestManager instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        Configure();
    }

    public void Configure()
    {
        if (sectors == null)
            return;

        foreach (SectorRequests sector in sectors)
        {
            if (sector == null)
                continue;

            sector.ConfigureShift(lossMultiplier, refillMultiplier, requestThreshold);
        }
    }
}
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

//I'm gonna redo this whole system. Please don't regret this.
public class SectorRequests : MonoBehaviour
{
    public string sectorName;
    public LossManager lossManager;

    public enum Resource
    {
        Power,
        Water,
        Gas
    }

    [Header("Resource like amount?")]
    [Range(0f, 1f)]
    public float powerAmount = 1f;
    [Range(0f, 1f)]
    public float waterAmount = 1f;
    [Range(0f, 1f)]
    public float gasAmount = 1f;

    [Header("Loss Rates")]
    public Vector2 powerLossRange = new Vector2(0.003f, 0.008f);
    public Vector2 waterLossRange = new Vector2(0.001f, 0.01f);
    public Vector2 gasLossRange = new Vector2(0.004f, 0.009f);
    private float powerLossRate;
    private float waterLossRate;
    private float gasLossRate;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float requestThreshold = 0.25f;
    public int maxActiveRequests = 3;

    public List<ResourcesScript.SupplementType> activeRequests = new List<ResourcesScript.SupplementType>();

    [Header("Refill/refresh/restoreeee")]
    public float refillRate = 0.04f;

    [Header("InfoBubble")]
    public GameObject infoBubble;

    [Header("Bar sprites")]
    public SpriteRenderer powerFill;
    public SpriteRenderer waterFill;
    public SpriteRenderer gasFill;
    private Vector3 powerOgScale;
    private Vector3 waterOgScale;
    private Vector3 gasOgScale;

    [Header("Outilne")]
    public SpriteRenderer outline;
    public Color hoverColour = Color.white;
    public Color powerHighLight = new Color(0.761f, 0.404f, 0.922f);
    public Color waterHighLight = new Color(0.404f, 0.733f, 0.922f);
    public Color gasHighLight = new Color(0.533f, 0.922f, 0.404f);

    [Header("The Other stuff")]
    public float deliveryTime = 1f;
    public WalkerTalkerManager walkieTalkie;
    private float lastClick = -1f;
    private float doubleClick = 0.5f;
    private ResourcesScript.SupplementType receivingType;
    private bool isHovering = false;
    private bool isReceiving = false;
    private bool isBubble = false;

    private static SectorRequests[] resourceOwner = new SectorRequests[3];
    
    private bool[] Satisfied = new bool[3];
    // I REMEMBER THAT NIGHT, I JUT MIGHT REGRET THAT NIGHT FOR THE RET OF MY DAYYSS /hamiltonn

    // Modifiers for the shift system (Your welcome future me)
    private float lossMultiplier = 1f;
    private float refillMultiplier = 1f;

    // May the code be ever in your favour (saluting emoji)
    void Awake()
    {
        if (outline != null)
        {
            outline.enabled = false;
        }

        if (infoBubble != null)
        {
            infoBubble.SetActive(false);
        }

        // Randomises like everything, in awake so it happens even if the script is disabled, and before everything else
        powerLossRate = Random.Range(powerLossRange.x, powerLossRange.y);
        waterLossRate = Random.Range(waterLossRange.x, waterLossRange.y);
        gasLossRate = Random.Range(gasLossRange.x, gasLossRange.y);

        // Keeps scaling consistent
        if (powerFill != null)
            powerOgScale = powerFill.transform.localScale;

        if (waterFill != null)
            waterOgScale = waterFill.transform.localScale;

        if (gasFill != null)
            gasOgScale = gasFill.transform.localScale;

        UpdateBars();
    }

    void OnDisable()
    {
        if(isReceiving)
        {
            int index = (int)receivingType;

            if (resourceOwner[index] == this)
            {
                resourceOwner[index] = null;
            }

            isReceiving = false;
        }
        if (infoBubble != null)
        {
            infoBubble.SetActive(false);
            isBubble = false;
        }

        ChangeOutline();
    }

    void Update()
    {
        UpdateResourceAmounts();
        CheckRequests();
        UpdateBars();
        CheckForResourceFailure();
    }
    
    //Diminish our resourcesss!!!
    void UpdateResourceAmounts()
    {
        if (!Satisfied[(int)ResourcesScript.SupplementType.Power] && !(isReceiving && receivingType == ResourcesScript.SupplementType.Power))
        {
            powerAmount -= powerLossRate * lossMultiplier * Time.deltaTime;
        }

        if (!Satisfied[(int)ResourcesScript.SupplementType.Water] && !(isReceiving && receivingType == ResourcesScript.SupplementType.Water))
        {
            waterAmount -= waterLossRate * lossMultiplier * Time.deltaTime;
        }

        if (!Satisfied[(int)ResourcesScript.SupplementType.Gas] && !(isReceiving && receivingType == ResourcesScript.SupplementType.Gas))
        {
            gasAmount -= gasLossRate * lossMultiplier * Time.deltaTime;
        }

        powerAmount = Mathf.Clamp01(powerAmount);
        waterAmount = Mathf.Clamp01(waterAmount);
        gasAmount = Mathf.Clamp01(gasAmount);

        if (isReceiving)
        {
            RefillResource();
        }
    }

    // reBUILD resources??!?!?
    void RefillResource()
    {
        float amount = refillRate * refillMultiplier * Time.deltaTime;

        switch (receivingType)
        {
            case ResourcesScript.SupplementType.Power:
                powerAmount = Mathf.MoveTowards(powerAmount, 1f, amount);
                break;

            case ResourcesScript.SupplementType.Water:
                waterAmount = Mathf.MoveTowards(waterAmount, 1f, amount);
                break;

            case ResourcesScript.SupplementType.Gas:
                gasAmount = Mathf.MoveTowards(gasAmount, 1f, amount);
                break;
        }

        if(GetResourceAmount(receivingType) >= 1f)
        {
            FinishDelivery();
        }
    }


    // Request manager
    void CheckRequests()
    {
        CheckResourceRequest(ResourcesScript.SupplementType.Power, powerAmount);
        CheckResourceRequest(ResourcesScript.SupplementType.Water, waterAmount);
        CheckResourceRequest(ResourcesScript.SupplementType.Gas, gasAmount);
    }

    void CheckResourceRequest(ResourcesScript.SupplementType type, float level)
    {
        if (Satisfied[(int)type])
        {
            return;
        }

        if (level > requestThreshold)
        {
            return;
        }

        if (activeRequests.Contains (type))
        {
            return;
        }

        if (activeRequests.Count >= maxActiveRequests)
        {
            return;
        }

        MakeRequest(type);
    }

    void MakeRequest(ResourcesScript.SupplementType type)
    {
        activeRequests.Add(type);
        Debug.Log(sectorName + " is requesting for " + type);

        if (walkieTalkie != null)
        {
            walkieTalkie.ShowMessage(sectorName + " is requesting " + type + "!!!");
        }
    }

    // The actual visual feedback that I made this whole thing for:
    void UpdateBars()
    {
        UpdateBar(powerFill, powerAmount, powerOgScale);
        UpdateBar(waterFill, waterAmount, waterOgScale);
        UpdateBar(gasFill, gasAmount, gasOgScale);
    }

    void UpdateBar(SpriteRenderer bar, float value, Vector3 ogScale)
    {
        if (bar == null)
        {
            return;
        }

        Vector3 scale = ogScale;
        scale.y *= value;
        bar.transform.localScale = scale;
    }

    public float GetResourceAmount(ResourcesScript.SupplementType type)
    {
        switch (type)
        {
            case ResourcesScript.SupplementType.Power:
                return powerAmount;

            case ResourcesScript.SupplementType.Water:
                return waterAmount;

            case ResourcesScript.SupplementType.Gas:
                return gasAmount;
        }
        return 0f;
    }


    void OnMouseEnter()
    {
        isHovering = true;
        ChangeOutline();
    }

    void OnMouseExit()
    {
        isHovering = false;
        ChangeOutline();
    }

    void OnMouseOver()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }
        if (infoBubble != null)
        {
            isBubble = !isBubble;
            infoBubble.SetActive(isBubble);

        }

        
        if (Time.time - lastClick < doubleClick && lastClick >= 0f)
        {
            DeliverResource();
            lastClick = -1f;
        }
        else
        {
            lastClick = Time.time;
        }
    }

    // Hihglightingggg (That's hat I call the outline... except for when I call it outline....
    // ok look I wrote both of them on different days and sometimes I feel like calling it highlihting
    // and others outline, like with supplements and resources, and I just haven't been bothered enough to
    // go back and change everything
    void HighLight(ResourcesScript.SupplementType type, bool state)
    {
        if (state)
        {
            receivingType = type;
            isReceiving = true;
        }

        else
        {
            isReceiving = false;
        }
    }

    void ChangeOutline()
    {
        if (outline == null)
        {
            return;
        }
        if (isReceiving)
        {
            switch (receivingType)
            {
                case ResourcesScript.SupplementType.Power:
                    outline.color = powerHighLight;
                    break;

                case ResourcesScript.SupplementType.Water:
                    outline.color = waterHighLight;
                    break;

                case ResourcesScript.SupplementType.Gas:
                    outline.color = gasHighLight;
                    break;
            }

            outline.enabled = true;
        }

        else if (isHovering)
        {
            outline.color = hoverColour;
            outline.enabled = true;
        }

        else
        {
            outline.enabled = false;
        }
    }

    void DeliverResource()
    {
        // Basically makes sure the buttons aren't locked from THE CRANK
        if (CrankManager.Locked)
        {
            return;
        }

        ResourcesScript pressedButton = ResourcesScript.GetPressedButton();

        if (pressedButton == null)
        {
            Debug.Log("Mate... Choose a freaking resource, supplement thing");
            return;
        }

        if (isReceiving)
        {
            Debug.Log(sectorName + "is already receiving one of those...");
            return;
        }

        ResourcesScript.SupplementType type = pressedButton.supplementType;

        if(!activeRequests.Contains(type))
        {
            Debug.Log("Gang. You can NOT be serious, that is legit the WRONG supplement!?");
            return;
        }

        int index = (int)type;

        if (resourceOwner[index] != null)
        {
            Debug.Log(type + " is already being delivere to another sector!");
            return;
        }

        // Look guys, it's the theme!! Seee, our game DOES follow the theme trust
        if (pressedButton.IsPoweredSelection())
        {
            if (!CrankManager.Instance.PoweredResourceEffort())
            {
                return;
            }

            SatisfyResource(type);
            ResourcesScript.RefreshALLLButtons();

            Debug.Log("Test: " + sectorName + "has permanately received" + type);
            if (walkieTalkie != null)
            {
                walkieTalkie.ShowMessage(sectorName + "'s " + type + "has been powered to 11! No more requests for " + type + " from " + sectorName + "for a while.");
            }
            return;
        }

        resourceOwner[index] = this;
        HighLight(type, true);
        Debug.Log(sectorName + "is receiving " + type);

        if (walkieTalkie != null)
        {
            walkieTalkie.ShowMessage(sectorName + " is receiving " + type + "!!");
        }
    }

    void SatisfyResource(ResourcesScript.SupplementType type)
    {
        int index = (int)type;
        Satisfied[index] = true;

        if (resourceOwner[index] == this)
        {
            resourceOwner[index] = null;
        } 

        if(isReceiving && receivingType == type)
        {
            isReceiving = false;
        }
        
        // Makes sure the resource is completely refilled.
        SetResourceAmount(type, 1f);
        activeRequests.Remove(type);
    }

    void FinishDelivery()
    {
        ResourcesScript.SupplementType completedType = receivingType;
        int index = (int)completedType;

        if (resourceOwner[index] == this)
        {
            resourceOwner[index] = null;
        }
        isReceiving = false;

        activeRequests.Remove(completedType);
        SetResourceAmount(completedType, 1f);

        ChangeOutline();
        Debug.Log(sectorName + " has finished receiving their " + completedType);

        if (walkieTalkie != null)
        {
            walkieTalkie.ShowMessage(sectorName + " is done with their " + completedType);
        }
    }

    void SetResourceAmount(ResourcesScript.SupplementType type, float value)
    {
        switch (type)
        {
            case ResourcesScript.SupplementType.Power:
                powerAmount = value;
                break;

            case ResourcesScript.SupplementType.Water:
                waterAmount = value;
                break;

            case ResourcesScript.SupplementType.Gas:
                gasAmount = value;
                break;
        }
    }

    void CheckForResourceFailure()
    {
        if (lossManager == null)
        {
            lossManager = FindAnyObjectByType<LossManager>();
        }

        if (powerAmount <= 0f && waterAmount <= 0f && gasAmount <= 0f)
        {
            if (lossManager != null)
            {
                lossManager.LossOfReources();
            }
            else
            {
                Debug.LogError("Loss Manager lwk found dead in a ditch");
            }
        }
    }

    public void ConfigureShift(float newLossMultiplier, float newRefillMultiplier, float newRequestThreshold)
    {
        lossMultiplier = Mathf.Max(0f, newLossMultiplier);
        refillMultiplier = Mathf.Max(0.01f, newRefillMultiplier);
        requestThreshold = Mathf.Clamp01(newRequestThreshold);
    }

    // Bro this script just keeps growing 
    public void ResetOnNewShift()
    {

    }
}
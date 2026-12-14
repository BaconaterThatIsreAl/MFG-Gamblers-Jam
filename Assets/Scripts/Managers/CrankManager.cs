using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class CrankManager : MonoBehaviour
{
    public static CrankManager Instance;

    [Header("Settings")]
    public float lockoutDuration = 5.0f;
    public float crankCooldown = 20.0f;

    [Header("Lever")]
    public Animator LeverAnimator;
    public string pullTrigger = "PullLever";
    public string reverseTrigger = "ReturnTrigger";
    public AnimationClip returnAnim;

    public bool isPowered = false;
    private bool coolingDown = false;
    public bool locked = false;

    public static bool IsPowered => Instance != null && Instance.isPowered;
    public static bool Locked => Instance != null && Instance.locked;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void OnMouseDown()
    {
        Crank();
    }

    public void Crank()
    {
        if (coolingDown ||  locked || isPowered)
        {
            return;
        }

        isPowered = true;

        if (LeverAnimator != null)
        {
            LeverAnimator.SetTrigger(pullTrigger);
        }

        ResourcesScript.RefreshALLLButtons();
        Debug.Log("I'm cranking itt");
    }

    // 
    public bool PoweredResourceEffort()
    {
        if (!isPowered || coolingDown)
        {
            return false;
        }

        isPowered = false;
        coolingDown = true;
        locked = true;

        if (LeverAnimator != null)
        {
            LeverAnimator.SetTrigger(reverseTrigger);
        }    

        ResourcesScript.RefreshALLLButtons();
        StartCoroutine(CrankCooldownCoroutine());
        return true;
    }

    // Makes all buttons pressed an unable to work during the cooldown
    IEnumerator CrankCooldownCoroutine()
    {
        if (LeverAnimator != null && returnAnim != null)
        {
            float animationSpeed = returnAnim.length / crankCooldown;

            LeverAnimator.speed = animationSpeed;
        }

        yield return new WaitForSeconds(lockoutDuration);

        if (LeverAnimator != null)
        {
            if (returnAnim != null && crankCooldown > 0f)
            {
                LeverAnimator.speed = returnAnim.length / crankCooldown;
            }
            LeverAnimator.SetTrigger(reverseTrigger);

        }

        locked = false;
        coolingDown = false;
        ResourcesScript.RefreshALLLButtons();

        

        float remainingCooldown = Mathf.Max(0f, crankCooldown - lockoutDuration);
        yield return new WaitForSeconds(remainingCooldown);
        coolingDown = false;

        Debug.Log("Ready to crank it again");
    }
}

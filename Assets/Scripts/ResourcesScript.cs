using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ResourcesScript : MonoBehaviour
{
    // I don't think I've changed any script as much as this one.
    // At first I wanted to drag things bro (Broken Heart Emoji)

    public SupplementType supplementType;
    public enum SupplementType
    {
        Power,
        Water,
        Gas
    }

    private static ResourcesScript pressedButton;

    // The sexy new sprites are here :3
    [Header("Btn Sprites")]
    public SpriteRenderer buttonRenderer;
    public Sprite defaultSpr;
    public Sprite pressedSpr;
    public Sprite poweredSpr;

    private bool isPressed = false;

    void Awake()
    {
        RefreshButton();
    }

    // Ok so NOW, basically when you click on a button, it goes through 2 checks, and then it just moves a lil bit because we on't have the beautiful
    // sexy sprites done by our artist yet. The first check checks whether the button you clicked was already being pressed, and if it is, unpreses it.
    // The second check sees if a DIFFERENT button is pressed, and if it is, when you press a new one, the other one is unpressed, and the new one is
    // pressed down. Other than that, it's just the like prototype flourish so we get ome visual feeback until the sprites come along. 

    // I'm gonna keep that previous paragraph because I think it's such a beautiful, artistic reflection of my state of mind during the proccess of 
    // making this game. Developing this has been a different beast. I think I've stayed up till 1 am every single day for like the entirety of the jam so far
    // (4 days left *is stressed*), but yeah anyway, we have the sexy button sprites now :D. So that offset thing aint gonna happen anymore, instead
    // it just swaps the sprite to the pressed version of the sprite. Still the same basic logic as before.
    void OnMouseDown()
    {
        if (CrankManager.Locked)
        {
            return;
        }

        if (pressedButton == this)
        {
            UnPress();
            return;
        }

        if (pressedButton != null)
        {
            pressedButton.UnPress();
        }

        pressedButton = this;
        isPressed = true;

        RefreshButton();
    }

    public void RefreshButton()
    {
        if (buttonRenderer == null)
        {
            return;
        }

        if (CrankManager.Locked)
        {
            buttonRenderer.sprite = pressedSpr;
        }
        else if (isPressed && CrankManager.IsPowered)
        {
            buttonRenderer.sprite = poweredSpr != null ? poweredSpr : pressedSpr;
        }
        else if (isPressed)
        {
            buttonRenderer.sprite = pressedSpr;
        }
        else
        {
            buttonRenderer.sprite = defaultSpr;
        }
    }

    public static void RefreshALLLButtons()
    {
        ResourcesScript[] buttons = FindObjectsByType<ResourcesScript>();

        foreach (ResourcesScript button in buttons)
        {
            button.RefreshButton();
        }
    }

    void UnPress()
    {
        isPressed = false;

        if (pressedButton == this)
        {
            pressedButton = null;
        }

        RefreshButton();
    }

    public bool IsPoweredSelection()
    {
        return isPressed && CrankManager.IsPowered;
    }

    public static void CleaPressedButtons()
    {
        if(pressedButton != null)
        {
            pressedButton.UnPress();
        }
    }


    void OnDisable()
    {
        if (pressedButton == this)
        {
            isPressed = false;
            pressedButton = null;
        }
    }

    public static ResourcesScript GetPressedButton()
    {
        return pressedButton;
    }
}
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class WalkerTalkerManager : MonoBehaviour
{
    [Header("UI *thinking emoji*")]
    public GameObject speechBubble;
    public TMP_Text speechText;

    [Header("Timing")]
    public float transmissionLength = 1.0f;
    public float resetDelay = 0.5f;
    public float textAppearance = 3f;

    [Header("Walkie Talkie Animation")]
    public Animator walkieAnimator;
    public string transmitTrigger = "Transmit";

    private Queue<string> messageQueue = new Queue<string>();
    private bool isProcessing = false;

    //tut = tutorial, msgs = messages
    [Header("TUTORIAL TEXT RAHHHHHHHHHHHHHH")]
    [TextArea(2, 4)]
    public List<string> tutMsgs = new List<string>()
    {
        "OI, MATE, in the watchtower!? It's Jerry, from plainville. I know you aren't getting paid for this, but I need you to seriously lock in.",
        "The towns you oversee have lately been experiencing some outages, so to speak.",
        "as a result, your gonna have to manage their resources when an outage occurs.",
        "Just press the relavent button, and think",
        "REALLY hard",
        "about where you want the resource to go.",
        "On the wall to your right, you can see a bunch of posters explaining everything you might need",
        "the wall to your left holds the exit door, and a clock showing how much is left of your shift.",
        "Behind you is another window, out into the forest behind you.",
        "Surely nothing bas will happen there. heh. Maybe check it periodically, just in case...",
        "Anyhow, good luck in there. Keep your sectors supplied. That's all from me.",
        "Jerry out.",
        "...",
        "..",
        ".",
        "Greetings. Something tells me this week will not be easy for you.",
        "Fret not, I provide an opportunity to you.",
        "at the small cost of some... natural resources, feel free to pull the lever in front of you.",
        "This lever will crank the power of a resource all the way to 11.",
        "Providing a resource while the lever is cranked stops that town from requesting that resource ever again!",
        "Or at least, until the end of your shift.",
        "Do be careful with your usage, the loss of natural resources prevents you from providing ANY resources for a short time.",
        "Crank wisely.",
        "I look forward to your future.",
        "kttchk"
    };
    
    void Start()
    {
        if (speechBubble != null)
        {
            speechBubble.SetActive(false);
        }
    }

    public void ShowMessage(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        messageQueue.Enqueue(message);

        if (!isProcessing)
        {
            StartCoroutine(ProcessMessages());
        }
    }


    IEnumerator ProcessMessages()
    {
        isProcessing = true;

        while (messageQueue.Count > 0)
        {
            string message = messageQueue.Dequeue();

            // Hide previous messages
            if (speechBubble != null)
            {
                speechBubble.SetActive(false);
            }

            if (walkieAnimator != null)
            {
                walkieAnimator.SetTrigger(transmitTrigger);
            }

            yield return new WaitForSeconds(transmissionLength);

            // Display message
            if (speechBubble != null)
            {
                speechBubble.SetActive(true);
            }

            if (speechText != null)
            {
                speechText.text = message;
            }

            Debug.Log("Walkie Talkie: " + message);

            yield return new WaitForSeconds(textAppearance);

            // Hide message
            if (speechBubble != null)
            {
                speechBubble.SetActive(false);
            }

            // Allow animation to reset before the NEXT transmission
            yield return new WaitForSeconds(resetDelay);
        }

        isProcessing = false;
    }

    public void ShowTutMessages()
    {
        if (tutMsgs.Count == 0)
        {
            return;
        }

        int index = Random.Range(0, tutMsgs.Count);

        ShowMessage(tutMsgs[index]);

        
    }
}

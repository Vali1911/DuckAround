using UnityEngine;
using TMPro;

public class FoxDrowningEffect : MonoBehaviour
{
    // Bubble Animation
    public SpriteRenderer bubbleRenderer;
    public Sprite[] bubbleFrames;
    public float frameDuration = 0.1f;

    // Speech Bubble
    public TMP_Text speechText;
    [TextArea]
    public string[] possibleMessages;

    // Lifetime
    public float lifetime = 1.5f;

    private int currentFrame;
    private float frameTimer;

    private void Start()
    {
        PickRandomMessage();
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        PlayBubbleAnimation();
    }

    private void PickRandomMessage()
    {
        if (possibleMessages.Length == 0 || speechText == null)
        {
            return;
        }
        int randomIndex = Random.Range(0, possibleMessages.Length);
        speechText.text = possibleMessages[randomIndex];
    }

    private void PlayBubbleAnimation()
    {
        if (bubbleFrames.Length == 0 || bubbleRenderer == null)
        {
            return;
        }

        frameTimer += Time.deltaTime;
        if (frameTimer < frameDuration)
        {
            return;
        }
        frameTimer = 0f;

        currentFrame++;
        if (currentFrame >= bubbleFrames.Length)
        {
            currentFrame = bubbleFrames.Length - 1;
            return;
        }
        bubbleRenderer.sprite = bubbleFrames[currentFrame];
    }
}
using UnityEngine;
using System.Collections;
using TMPro;

public class Messages : MonoBehaviour
{
    public static Messages Instance {get; private set;}

    [SerializeField] private TMP_Text promptText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 3f;

    private float messageTimer;
 

    private void Awake()
    {
        Instance = this;
        promptText.text = "";
        messageText.text = "";
    }

    private void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f)
            {
                messageText.text = "";
            }
        }
    }

    public void ShowPrompt(string text)
    {
        promptText.text = text;
    }

    public void ShowMessage(string text, float duration = 2f)
    {
        messageText.text = text;
        messageTimer = messageDuration;
    }

}

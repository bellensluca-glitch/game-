using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public Text collectText;
    public Text messageText;

    void Start()
    {
        if (messageText) messageText.gameObject.SetActive(false);
    }

    public void UpdateCollectText(int have, int total)
    {
        if (collectText) collectText.text = $"Notities: {have}/{total}";
    }

    public void ShowWinMessage(string msg)
    {
        if (messageText)
        {
            messageText.text = msg;
            messageText.gameObject.SetActive(true);
        }
    }
}

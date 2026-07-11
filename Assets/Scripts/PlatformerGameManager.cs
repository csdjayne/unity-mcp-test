using UnityEngine;
using UnityEngine.UI;

public class PlatformerGameManager : MonoBehaviour
{
    public static PlatformerGameManager Instance { get; private set; }

    [SerializeField] private Text gemText;
    [SerializeField] private Text messageText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        RefreshGemCount(0);
        if (messageText != null)
        {
            messageText.text = "Reach the gold pad";
        }
    }

    public void RefreshGemCount(int count)
    {
        if (gemText != null)
        {
            gemText.text = $"GEMS  {count}/3";
        }
    }

    public void ShowWin(int count)
    {
        if (messageText != null)
        {
            messageText.text = count >= 3 ? "COURSE CLEAR!  All gems collected." : "COURSE CLEAR!  Try collecting all 3 gems.";
        }
    }
}

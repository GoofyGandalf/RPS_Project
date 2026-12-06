using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    private static readonly int[] HighChoiceUnlockEnemyIndexes = { 2, 4, 3 };

    public static int GetHighChoiceUnlockEnemyIndex(int buttonIndex)
    {
        return buttonIndex < HighChoiceUnlockEnemyIndexes.Length
            ? HighChoiceUnlockEnemyIndexes[buttonIndex]
            : int.MaxValue;
    }

    [SerializeField]
    private RoundManager roundManager;

    [SerializeField]
    private Button[] regularButtons;

    [SerializeField]
    private Button[] highChoiceButtons;

    [SerializeField]
    private Button specialButton;

    private bool highChoiceButtonsAllowed;
    private int currentEnemyIndex;

    public void OnPlayerChoice(int playerChoice)
    {
        roundManager.OnPlayerChoice(playerChoice);
    }

    public void SetRegularButtonsInteractable(bool interactable)
    {
        foreach (Button currentButton in regularButtons)
        {
            if (currentButton != specialButton)
                currentButton.interactable = interactable;
        }
    }

    public void SetSpecialButtonInteractable(bool interactable)
    {
        specialButton.interactable = interactable;
    }

    public void SetSpecialButtonVisible(bool visible)
    {
        specialButton.gameObject.SetActive(visible);
    }

    public void SetHighChoiceButtonsInteractable(bool interactable, int enemyIndex)
    {
        highChoiceButtonsAllowed = interactable;
        currentEnemyIndex = enemyIndex;

        for (int index = 0; index < highChoiceButtons.Length; index++)
        {
            Button currentButton = highChoiceButtons[index];
            if (currentButton == specialButton)
                continue;

            int unlockIndex = GetHighChoiceUnlockEnemyIndex(index);
            bool isUnlocked = currentEnemyIndex >= unlockIndex;
            currentButton.gameObject.SetActive(isUnlocked);
            currentButton.interactable = highChoiceButtonsAllowed && isUnlocked;
        }
    }
}

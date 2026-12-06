using System.Collections.Generic;
using UnityEngine;

public class TutorialTooltipManager : MonoBehaviour
{
    private static readonly string[] HighChoiceUnlockMessages =
    {
        "Gun is unlocked! It is now available as a choice.\n\n This is your first 'Double', which is a choice that can be used to counter two different enemy choices but only once per turn, it deals one damage to the enemy and heals you for one health point.\n\n But Be careful, if the enemy beats your double, they will heal for one health point and deal one damage to you.",
        "Hydraulic Press is unlocked! This is a new 'Double' choice.",
        "Balloon is unlocked! This is a new 'Double' choice."
    };

    private const string FirstDoubleUnlockFollowupMessage =
        "When a double is used by both the player and the enemy, both will heal for one health point.\n\n" +
        "Lastly, parrying when using a double will deal double damage and heal for two health points.";

    private static readonly string[] HighChoiceFirstUseMessages =
    {
        "The enemy used Gun! Gun beats both Paper and Scissors, but loses to Rock. It can only be used once per turn.\n\n Beating the enemy's Gun will heal you for one health point and deal one damage to the enemy. If the enemy beats your choice, they will heal for one health point and deal one damage to you.",
        "The enemy used Hydraulic Press! Hydraulic Press beats both Rock and Scissors, but loses to Paper. It can only be used once per turn.\n\n Beating the enemy's Hydraulic Press will heal you for one health point and deal one damage to the enemy. If the enemy beats your choice, they will heal for one health point and deal one damage to you.",
        "The enemy used Balloon! Balloon beats both Rock and Paper, but loses to Scissors. It can only be used once per turn.\n\n Beating the enemy's Balloon will heal you for one health point and deal one damage to the enemy. If the enemy beats your choice, they will heal for one health point and deal one damage to you."
    };

    private const string FirstSpecialCountdownMessage =
        "You just experienced an Unblockable attack!\n\n" +
        "Unblockable attacks will be highlighted in yellow. These can only be avoided by successfully parrying the attack. A parry countdown is marked in yellow. " +
        "Press Parry on the next count of the countdown to attempt a parry.\n\n" +
        "If successful, you will deflect the enemy's attack, damaging them and gaining a health point. " +
        "If you fail, you will take damage and the enemy will gain a health point.";

    private const string FirstTurnCompletedMessage =
        "Your first turn is complete!\n\n A timeline can be found at the Bottom of the screen that shows the order of all choices submitted by both you and the enemy. You can use this to help predict what the enemy will do next.";

    private const string BeforeFirstTurnMessage =
        "Choose four attacks to begin your first turn. Once all four are chosen, the battle will play out.";

    [SerializeField]
    private TooltipWindow tooltipWindow;

    private readonly Queue<string> pendingMessages = new Queue<string>();
    private readonly bool[] hasShownHighChoiceFirstUseMessages = new bool[3];
    private bool isShowingTooltip;
    private bool hasShownSpecialCountdownMessage;
    private bool hasShownFirstTurnMessage;
    private bool hasShownBeforeFirstTurnMessage;

    private void OnEnable()
    {
        tooltipWindow.TooltipDismissed += HandleTooltipDismissed;
    }

    private void OnDisable()
    {
        tooltipWindow.TooltipDismissed -= HandleTooltipDismissed;
    }

    public void ShowNewlyUnlockedHighChoices(int previousEnemyIndex, int currentEnemyIndex)
    {
        for (int index = 0; index < HighChoiceUnlockMessages.Length; index++)
        {
            int unlockIndex = ButtonHandler.GetHighChoiceUnlockEnemyIndex(index);
            if (previousEnemyIndex < unlockIndex && currentEnemyIndex >= unlockIndex)
            {
                QueueTooltip(HighChoiceUnlockMessages[index]);

                if (index == 0)
                    QueueTooltip(FirstDoubleUnlockFollowupMessage);
            }
        }
    }

    public void NotifyFirstSpecialCountdown()
    {
        if (hasShownSpecialCountdownMessage)
            return;

        hasShownSpecialCountdownMessage = true;
        QueueTooltip(FirstSpecialCountdownMessage);
    }

    public void NotifyFirstTurnAgainstFirstEnemyCompleted()
    {
        if (hasShownFirstTurnMessage)
            return;

        hasShownFirstTurnMessage = true;
        QueueTooltip(FirstTurnCompletedMessage);
    }

    public void NotifyBeforeFirstTurnAgainstFirstEnemy()
    {
        if (hasShownBeforeFirstTurnMessage)
            return;

        hasShownBeforeFirstTurnMessage = true;
        QueueTooltip(BeforeFirstTurnMessage);
    }

    public void NotifyHighChoicesUsed(IReadOnlyList<int> choices)
    {
        for (int index = 0; index < choices.Count; index++)
        {
            int messageIndex = choices[index] - 4;
            if (messageIndex < 0 ||
                messageIndex >= HighChoiceFirstUseMessages.Length ||
                hasShownHighChoiceFirstUseMessages[messageIndex])
            {
                continue;
            }

            hasShownHighChoiceFirstUseMessages[messageIndex] = true;
            QueueTooltip(HighChoiceFirstUseMessages[messageIndex]);
        }
    }

    private void QueueTooltip(string message)
    {
        pendingMessages.Enqueue(message);
        ShowNextTooltip();
    }

    private void ShowNextTooltip()
    {
        if (isShowingTooltip || pendingMessages.Count == 0)
            return;

        isShowingTooltip = true;
        tooltipWindow.ShowTooltipWithMessage(pendingMessages.Dequeue());
    }

    private void HandleTooltipDismissed()
    {
        isShowingTooltip = false;
        ShowNextTooltip();
    }
}

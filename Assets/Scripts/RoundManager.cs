using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    // Shared timing values for the queued result playback.
    private const float TimeBetweenCountdowns = 1.71f;
    private const float TimeAfterChoiceDisplayClears = 0.855f;
    private const float PlayerDefeatTransitionDelay = 1f;
    private const float EnemyDefeatTransitionDelay = 1f;
    private const float FinalVictoryDisplayDuration = 3f;

    [SerializeField]
    private PlayerHandler Players;

    [SerializeField]
    private CountdownUI countdownUI;

    [SerializeField]
    private ButtonHandler buttonHandler;

    [SerializeField]
    private ChoiceDisplayUI choiceDisplayUI;

    [SerializeField]
    private EnemyProgressionManager enemyProgressionManager;

    [SerializeField]
    private VictoryScreen victoryScreen;

    [SerializeField]
    private TutorialTooltipManager tutorialTooltipManager;

    [SerializeField]
    private AudioClip successfulSpecialTimingSound;

    [SerializeField]
    private AudioClip missedSpecialTimingSound;

    private RoundInputBuffer roundInputBuffer;
    private readonly SpecialTimingTracker specialTimingTracker = new SpecialTimingTracker();
    private AudioSource specialTimingAudioSource;

    private bool isPlayingResults;
    private bool hasWonRun;
    public bool IsRoundExecutionActive => isPlayingResults;
    public event System.Action PlayerDefeated;

    private void Awake()
    {
        specialTimingAudioSource = gameObject.AddComponent<AudioSource>();
        specialTimingAudioSource.playOnAwake = false;
        specialTimingAudioSource.spatialBlend = 0f;

        roundInputBuffer = new RoundInputBuffer(enemyProgressionManager.CurrentEnemy);

        SetHighChoiceButtonsInteractable(true);
        buttonHandler.SetSpecialButtonVisible(false);
        buttonHandler.SetSpecialButtonInteractable(false);
        choiceDisplayUI.Clear();
    }

    private void Start()
    {
        if (enemyProgressionManager.CurrentEnemyIndex == 0)
            tutorialTooltipManager.NotifyBeforeFirstTurnAgainstFirstEnemy();
    }

    // Validates a player choice and queues it into the current batch.
    public void OnPlayerChoice(int selectedPlayerChoice)
    {
        if (isPlayingResults || hasWonRun || selectedPlayerChoice < 1 || selectedPlayerChoice > 6)
            return;

        if (selectedPlayerChoice >= 4)
            SetHighChoiceButtonsInteractable(false);

        ProcessButtonClick(selectedPlayerChoice);
    }

    private void ProcessButtonClick(int selectedPlayerChoice)
    {
        if (isPlayingResults || hasWonRun)
            return;

        roundInputBuffer.SetEnemyAI(enemyProgressionManager.CurrentEnemy);
        RoundBatch batch = roundInputBuffer.AddChoice(selectedPlayerChoice);

        if (batch == null)
            return;

        

        buttonHandler.SetRegularButtonsInteractable(false);
        SetHighChoiceButtonsInteractable(false);

        StartCoroutine(ReadResultsAndSetHealth(batch));
    }

    public void OnSpecialButtonClick()
    {
        bool isFirstAttempt = isPlayingResults && !specialTimingTracker.HasAttemptedSpecialMove;
        bool wasOnTime = specialTimingTracker.HandleSpecialButtonClick(isPlayingResults, countdownUI);

        if (isFirstAttempt)
            specialTimingAudioSource.PlayOneShot(wasOnTime
                ? successfulSpecialTimingSound
                : missedSpecialTimingSound);

        buttonHandler.SetSpecialButtonInteractable(false);
    }

    // Plays out the queued batch one countdown at a time and applies the resulting health changes.
    private IEnumerator ReadResultsAndSetHealth(RoundBatch batch)
    {
        bool isFirstTurnAgainstFirstEnemy =
            enemyProgressionManager.CurrentEnemyIndex == 0;

        isPlayingResults = true;
        specialTimingTracker.StartExecution();

        buttonHandler.SetSpecialButtonInteractable(false);
        countdownUI.Clear();

        yield return new WaitForSecondsRealtime(3.42f);

        int specialCountdownIndex = enemyProgressionManager.CurrentEnemy
            .GenerateSpecialCountdownIndex();
        bool specialCountdownWasPlayed = false;
        List<int> executedEnemyChoices = new List<int>(batch.EnemyChoices.Count);

        for (int index = 0; index < batch.PlayerChoices.Count; index++)
        {
            if (Players.Health <= 0f || Players.Enemy_Health <= 0f)
            {
                break;
            }

            choiceDisplayUI.Clear();

            yield return new WaitForSecondsRealtime(TimeAfterChoiceDisplayClears);

            bool isSpecialCountdown = index == specialCountdownIndex;
            if (isSpecialCountdown)
                buttonHandler.SetSpecialButtonVisible(true);

            buttonHandler.SetSpecialButtonInteractable(true);
            yield return StartCoroutine(countdownUI.PlayCountdown(isSpecialCountdown));

            buttonHandler.SetSpecialButtonInteractable(false);

            if (isSpecialCountdown)
                specialCountdownWasPlayed = true;

            choiceDisplayUI.DisplayChoices(
                batch.PlayerChoices[index],
                batch.EnemyChoices[index],
                index == specialCountdownIndex);

            string resultToExecute = RoundResultEvaluator.GetBaseResult(
                batch.PlayerChoices[index],
                batch.EnemyChoices[index]);

            bool specialMoveSucceeded = isSpecialCountdown && specialTimingTracker.SpecialMoveRequested;

            if (isSpecialCountdown && !specialMoveSucceeded)
            {
                resultToExecute = RoundResultEvaluator.GetMissedSpecialResult(batch.EnemyChoices[index]);
                if (!specialTimingTracker.HasAttemptedSpecialMove)
                    specialTimingAudioSource.PlayOneShot(missedSpecialTimingSound);
            }

            if (specialMoveSucceeded)
            {
                specialTimingTracker.ConsumeSpecialMoveRequest();
                resultToExecute = RoundResultEvaluator.GetSuccessfulParryResult(batch.PlayerChoices[index]);
            }

            RoundResultEvaluator.ApplyResult(Players, resultToExecute);
            executedEnemyChoices.Add(batch.EnemyChoices[index]);

            if (Players.Health <= 0f || Players.Enemy_Health <= 0f)
            {
                break;
            }

            if (index < batch.PlayerChoices.Count - 1)
                yield return new WaitForSecondsRealtime(TimeBetweenCountdowns);
            else
                yield return new WaitForSecondsRealtime(TimeBetweenCountdowns);
        }
        
        choiceDisplayUI.DisplayLingeringChoices(
            batch.PlayerChoices,
            batch.EnemyChoices,
            specialCountdownIndex);

        yield return StartCoroutine(HandleEnemyDefeat());
        yield return StartCoroutine(HandlePlayerDefeat());

        isPlayingResults = false;

        countdownUI.Clear();
        choiceDisplayUI.Clear();

        buttonHandler.SetSpecialButtonInteractable(false);
        buttonHandler.SetRegularButtonsInteractable(!hasWonRun);
        SetHighChoiceButtonsInteractable(!hasWonRun);

        if (specialCountdownWasPlayed)
            tutorialTooltipManager.NotifyFirstSpecialCountdown();

        tutorialTooltipManager.NotifyHighChoicesUsed(executedEnemyChoices);

        if (isFirstTurnAgainstFirstEnemy)
            tutorialTooltipManager.NotifyFirstTurnAgainstFirstEnemyCompleted();

    }

    private void SetHighChoiceButtonsInteractable(bool interactable)
    {
        buttonHandler.SetHighChoiceButtonsInteractable(
            interactable,
            enemyProgressionManager.CurrentEnemyIndex);
    }

    private IEnumerator HandleEnemyDefeat()
    {
        if (Players.Enemy_Health > 0f)
            yield break;

        int previousEnemyIndex = enemyProgressionManager.CurrentEnemyIndex;
        yield return new WaitForSecondsRealtime(EnemyDefeatTransitionDelay);
        yield return StartCoroutine(victoryScreen.ShowVictory());

        if (!enemyProgressionManager.ChallengeNextEnemy())
        {
            hasWonRun = true;
            victoryScreen.ShowFinalVictory();
            yield return new WaitForSecondsRealtime(FinalVictoryDisplayDuration);
            EnemyProgressionManager.ResetSavedProgress();
            SceneManager.LoadScene("MainMenu");
            yield break;
        }

        yield return StartCoroutine(
            victoryScreen.ShowNextChallenger(enemyProgressionManager.CurrentEnemy.Data));

        tutorialTooltipManager.ShowNewlyUnlockedHighChoices(
            previousEnemyIndex,
            enemyProgressionManager.CurrentEnemyIndex);

        choiceDisplayUI.ClearTimeline();
        Players.SetEnemyHealth(100f);
        Players.SetHealth(100f);
    }

    private IEnumerator HandlePlayerDefeat()
    {
        if (Players.Health > 0f || hasWonRun)
            yield break;

        yield return new WaitForSecondsRealtime(PlayerDefeatTransitionDelay);
        PlayerDefeated?.Invoke();
    }

}

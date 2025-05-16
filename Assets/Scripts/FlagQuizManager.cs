


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UXF;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class FlagQuizManager : MonoBehaviour
{
    [Header("Content Panels")]
    [SerializeField] private GameObject[] contentPanels;
    [SerializeField] private GameObject welcomePanel;
    [SerializeField] private GameObject finalSummaryPanel;

    [Header("Navigation")]
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject nextFlagButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button finalNextInteractionButton;
    [SerializeField] private string nextSceneName;

    [Header("Options")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject[] optionButtons;

    [Header("Feedback")]
    [SerializeField] private GameObject correctFeedbackPanel;
    [SerializeField] private GameObject incorrectFeedbackPanel;

    [Header("Dynamic UI from DataFlag")]
    public DataFlagManager dataFlagManager;
    public int currentDataFlagIndex = 0;
    public int totalFlagsCompleted = 0;
    public List<Image> colorsUI;
    public Image flagPatternUI;
    public Image flagDetailsUI;
    public TMP_Text patternDescriptionText;
    public TMP_Text detailsDescriptionText;
    public TMP_Text factDescriptionText;
    public List<TMP_Text> optionsUI;

    [Header("UXF Integration")]
    public ExperimentController experimentController;

    [Header("Debug")]
    [SerializeField] private bool debugMode = false;

    public int currentClueIndex = 0;
    public bool agentHasResponded = false;
    public int totalCluesProvided = 0;
    private bool agentIsBusy = false;
    private bool inWelcomeScreen = true;
    private int correctAnswers = 0;
    private bool buttonEventsRegistered = false;
    private bool forceEventReconnect = true;
    private Coroutine updateCoroutine;

    // Add safety flags
    private bool processingNextFlag = false;
    private int totalFlags = 0;
    private bool isTransitioningToNextFlag = false;

    private void Awake()
    {
        // Fix multiple EventSystems if present
        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystems.Length > 1)
        {
            for (int i = 1; i < eventSystems.Length; i++)
            {
                eventSystems[i].enabled = false;
            }
        }
    }

    private void Start()
    {
        currentDataFlagIndex = 0;
        currentClueIndex = 0;
        totalCluesProvided = 0;
        totalFlagsCompleted = 0;
        processingNextFlag = false;
        isTransitioningToNextFlag = false;

        // Store total flags for safety checks
        if (dataFlagManager != null && dataFlagManager.quizFlags != null)
        {
            totalFlags = dataFlagManager.quizFlags.Count;
        }

        // Auto-assign ExperimentController if needed
        if (experimentController == null)
        {
            experimentController = FindObjectOfType<ExperimentController>();
        }

        // Connect to TTS completion event
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }

        // Initialize UI
        if (welcomePanel != null)
            welcomePanel.SetActive(true);

        SetupColorBoxes();
        HideGamePanels();

        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

        inWelcomeScreen = true;
        SetupButtonEvents();

        // Get next scene name preview
        if (ParticipantSessionConfig.instance != null)
        {
            string nextInSequence = ParticipantSessionConfig.instance.GetNextSceneNamePreview();
            nextSceneName = nextInSequence;
        }

        UpdateInteractiveElements();
        updateCoroutine = StartCoroutine(PeriodicUIUpdate());
    }

    private IEnumerator PeriodicUIUpdate()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);

            bool shouldShowNext = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
                                 currentClueIndex < contentPanels.Length - 1;

            bool shouldShowOptions = currentClueIndex == contentPanels.Length - 1 &&
                                    agentHasResponded && !agentIsBusy &&
                                    !correctFeedbackPanel.activeSelf && !incorrectFeedbackPanel.activeSelf;

            if (nextButton != null && shouldShowNext && !nextButton.activeSelf)
            {
                nextButton.SetActive(true);
                Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
                if (nextToggle != null)
                {
                    nextToggle.interactable = true;
                }
            }

            // More robust options panel showing with additional checks
            if (shouldShowOptions && optionsPanel != null && !optionsPanel.activeSelf)
            {
                ShowOptionsPanel();
            }
        }
    }

    public bool GetAgentBusyState()
    {
        return agentIsBusy;
    }

    private void SetupButtonEvents()
    {
        if (!forceEventReconnect && buttonEventsRegistered) return;

        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(OnStartButtonClicked);
        }

        if (finalNextInteractionButton != null)
        {
            finalNextInteractionButton.onClick.RemoveAllListeners();
            finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
        }

        if (nextButton != null)
        {
            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.onValueChanged.RemoveAllListeners();
                nextToggle.onValueChanged.AddListener((value) => {
                    if (value) OnNextClicked();
                });
            }

            Button nextBtn = nextButton.GetComponentInChildren<Button>();
            if (nextBtn != null)
            {
                nextBtn.onClick.RemoveAllListeners();
                nextBtn.onClick.AddListener(OnNextClicked);
            }
        }

        if (optionButtons != null)
        {
            for (int i = 0; i < optionButtons.Length; i++)
            {
                int optionIndex = i;

                if (optionButtons[i] != null)
                {
                    Toggle optionToggle = optionButtons[i].GetComponentInChildren<Toggle>();
                    if (optionToggle != null)
                    {
                        optionToggle.onValueChanged.RemoveAllListeners();
                        optionToggle.onValueChanged.AddListener((value) => {
                            if (value) SelectOption(optionIndex);
                        });
                    }

                    Button optionButton = optionButtons[i].GetComponentInChildren<Button>();
                    if (optionButton != null)
                    {
                        optionButton.onClick.RemoveAllListeners();
                        optionButton.onClick.AddListener(() => SelectOption(optionIndex));
                    }
                }
            }
        }

        if (nextFlagButton != null)
        {
            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
            if (nextFlagToggle != null)
            {
                nextFlagToggle.onValueChanged.RemoveAllListeners();
                nextFlagToggle.onValueChanged.AddListener((value) => {
                    if (value && !isTransitioningToNextFlag) OnNextFlagClicked();
                });
            }

            Button nextFlagBtn = nextFlagButton.GetComponentInChildren<Button>();
            if (nextFlagBtn != null)
            {
                nextFlagBtn.onClick.RemoveAllListeners();
                nextFlagBtn.onClick.AddListener(() => {
                    if (!isTransitioningToNextFlag) OnNextFlagClicked();
                });
            }
        }

        buttonEventsRegistered = true;
    }

    public void OnStartButtonClicked()
    {
        if (agentIsBusy) return;

        if (welcomePanel != null)
            welcomePanel.SetActive(false);

        inWelcomeScreen = false;

        if (experimentController != null)
        {
            experimentController.StartExperiment();
        }

        InitializePanels();
    }

    private void HideGamePanels()
    {
        foreach (GameObject panel in contentPanels)
        {
            if (panel != null)
                panel.SetActive(false);
        }
        if (nextButton != null) nextButton.SetActive(false);
        if (nextFlagButton != null) nextFlagButton.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
    }

    public void ShowFinalSummary()
    {
        HideGamePanels();
        if (finalSummaryPanel != null)
        {
            finalSummaryPanel.SetActive(true);
            UpdateInteractiveElements();

            if (experimentController != null)
            {
                experimentController.OnEnterFinalSummary();
            }
        }
    }

    public void InitializePanels()
    {
        // Defensive checks
        if (dataFlagManager == null)
        {
            Debug.LogError("DataFlagManager is null!");
            return;
        }

        if (dataFlagManager.quizFlags == null)
        {
            Debug.LogError("QuizFlags list is null!");
            return;
        }

        if (dataFlagManager.quizFlags.Count == 0)
        {
            Debug.LogError("QuizFlags list is empty!");
            return;
        }

        // Ensure index is valid
        if (currentDataFlagIndex < 0 || currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
        {
            Debug.LogError($"Invalid flag index: {currentDataFlagIndex}, total flags: {dataFlagManager.quizFlags.Count}");
            currentDataFlagIndex = Mathf.Clamp(currentDataFlagIndex, 0, dataFlagManager.quizFlags.Count - 1);
        }

        LoadNextFlagData(currentDataFlagIndex);
        ShowCurrentContent();
    }

    private void LoadNextFlagData(int flagIndex)
    {
        if (dataFlagManager == null || dataFlagManager.quizFlags == null || flagIndex >= dataFlagManager.quizFlags.Count)
        {
            Debug.LogError($"Cannot load flag data for index {flagIndex}");
            return;
        }

        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];

        int flagColorCount = dflag.colors.Count;

        for (int i = 0; i < colorsUI.Count; i++)
        {
            if (i < flagColorCount && i < dflag.colors.Count)
            {
                colorsUI[i].gameObject.SetActive(true);
                colorsUI[i].color = new Color(dflag.colors[i].r, dflag.colors[i].g, dflag.colors[i].b, 1f);
            }
            else
            {
                colorsUI[i].gameObject.SetActive(false);
            }
        }

        if (flagPatternUI != null) flagPatternUI.sprite = dflag.flagPattern;
        if (flagDetailsUI != null) flagDetailsUI.sprite = dflag.flagDetails;

        if (patternDescriptionText != null) patternDescriptionText.text = dflag.patternDescription;
        if (detailsDescriptionText != null) detailsDescriptionText.text = dflag.detailsDescription;
        if (factDescriptionText != null) factDescriptionText.text = dflag.factDescription;

        if (optionsUI.Count >= 4 && dflag.options.Length >= 4)
        {
            optionsUI[0].text = dflag.options[0];
            optionsUI[1].text = dflag.options[1];
            optionsUI[2].text = dflag.options[2];
            optionsUI[3].text = dflag.options[3];
        }
    }

    private void ShowCurrentContent()
    {
        HideGamePanels();
        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

        currentClueIndex = Mathf.Clamp(currentClueIndex, 0, contentPanels.Length - 1);

        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(true);
        }

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        agentHasResponded = false;
        UpdateInteractiveElements();
    }

    public void TriggerAgent()
    {
        if (agentHasResponded || inWelcomeScreen) return;

        if (experimentController != null)
        {
            experimentController.RecordCluePrompt(totalCluesProvided + 1);
        }

        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null)
        {
            totalCluesProvided++;

            if (!agentHasResponded)
            {
                string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
                llmComponent.TextToLLM(message);
            }

            agentIsBusy = true;
            UpdateInteractiveElements();
        }
    }

    private void UpdateInteractiveElements()
    {
        if (nextButton != null)
        {
            bool shouldBeActive = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
                                  currentClueIndex < contentPanels.Length - 1;

            nextButton.SetActive(shouldBeActive);

            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.interactable = shouldBeActive;
            }

            Button nextBtn = nextButton.GetComponentInChildren<Button>();
            if (nextBtn != null)
            {
                nextBtn.interactable = shouldBeActive;
            }
        }

        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(shouldOptionsBeVisible);
        }

        if (optionButtons != null)
        {
            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    Toggle toggle = option.GetComponentInChildren<Toggle>();
                    if (toggle != null)
                    {
                        toggle.interactable = shouldOptionsBeVisible;
                    }

                    Button btn = option.GetComponentInChildren<Button>();
                    if (btn != null)
                    {
                        btn.interactable = shouldOptionsBeVisible;
                    }
                }
            }
        }

        if (nextFlagButton != null)
        {
            bool isCurrentlyActive = nextFlagButton.activeSelf;
            nextFlagButton.SetActive(isCurrentlyActive);

            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
            if (nextFlagBtnComponent != null)
            {
                nextFlagBtnComponent.interactable = !agentIsBusy && !isTransitioningToNextFlag;
            }

            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
            if (nextFlagToggle != null)
            {
                nextFlagToggle.interactable = !agentIsBusy && !isTransitioningToNextFlag;
            }
        }

        if (startButton != null)
        {
            startButton.interactable = !agentIsBusy;
        }

        if (finalNextInteractionButton != null)
        {
            finalNextInteractionButton.interactable = !agentIsBusy;
        }
    }

    public void OnAgentFinishedSpeaking()
    {
        if (experimentController != null)
        {
            experimentController.RecordClueResponse(totalCluesProvided, Time.time);
        }

        agentHasResponded = true;
        agentIsBusy = false;

        if (inWelcomeScreen) return;

        UpdateInteractiveElements();

        // Force show options panel on last clue - more robust check
        if (currentClueIndex == contentPanels.Length - 1)
        {
            ShowOptionsPanel();
        }

        Invoke("ForceUpdateElements", 0.2f);
    }

    private void ForceUpdateElements()
    {
        agentHasResponded = true;
        agentIsBusy = false;

        UpdateInteractiveElements();

        // Force show Next button on non-final clues
        if (nextButton != null && currentClueIndex < contentPanels.Length - 1)
        {
            nextButton.SetActive(true);

            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.interactable = true;
            }

            Button nextBtn = nextButton.GetComponentInChildren<Button>();
            if (nextBtn != null)
            {
                nextBtn.interactable = true;
            }
        }

        // Force show options panel on final clue - more robust implementation
        if (currentClueIndex == contentPanels.Length - 1)
        {
            ShowOptionsPanel();
        }
    }

    // Dedicated method to show and activate the options panel
    private void ShowOptionsPanel()
    {
        if (optionsPanel == null) return;

        // Force show the options panel
        optionsPanel.SetActive(true);

        // Make sure all option buttons are shown and interactive
        if (optionButtons != null)
        {
            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    // Make sure the option button itself is active
                    option.SetActive(true);

                    // Make Toggle component interactive
                    Toggle toggle = option.GetComponentInChildren<Toggle>();
                    if (toggle != null)
                    {
                        toggle.interactable = true;
                    }

                    // Make Button component interactive
                    Button btn = option.GetComponentInChildren<Button>();
                    if (btn != null)
                    {
                        btn.interactable = true;
                    }
                }
            }
        }
    }

    public void OnNextClicked()
    {
        if (!agentHasResponded || agentIsBusy || inWelcomeScreen)
        {
            return;
        }

        currentClueIndex++;
        if (currentClueIndex >= contentPanels.Length)
        {
            currentClueIndex = contentPanels.Length - 1;
        }

        ShowCurrentContent();
    }

    public void SelectOption(int clickedOption)
    {
        // Prevent multiple selections if feedback is already showing
        if (correctFeedbackPanel != null && correctFeedbackPanel.activeSelf)
        {
            return;
        }

        if (incorrectFeedbackPanel != null && incorrectFeedbackPanel.activeSelf)
        {
            return;
        }

        if (agentIsBusy) return;

        // Hide options panel immediately after selection
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        // Hide all option buttons to prevent further selection
        if (optionButtons != null)
        {
            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    option.SetActive(false);
                }
            }
        }

        // Hide the current content panel
        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(false);
        }

        bool wasItCorrectGuess = false;

        if (currentDataFlagIndex < dataFlagManager.quizFlags.Count)
        {
            wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
        }

        if (experimentController != null)
        {
            experimentController.RecordAnswer(clickedOption, wasItCorrectGuess);
        }

        // Show appropriate feedback
        if (wasItCorrectGuess)
        {
            if (correctFeedbackPanel != null)
                correctFeedbackPanel.SetActive(true);

            if (incorrectFeedbackPanel != null)
                incorrectFeedbackPanel.SetActive(false);

            correctAnswers++;
        }
        else
        {
            if (correctFeedbackPanel != null)
                correctFeedbackPanel.SetActive(false);

            if (incorrectFeedbackPanel != null)
                incorrectFeedbackPanel.SetActive(true);
        }

        // Show Next Flag button after selection
        if (nextFlagButton != null)
        {
            nextFlagButton.SetActive(true);
        }

        UpdateInteractiveElements();
    }

    public void OnNextFlagClicked()
    {
        // Prevent multiple processing and double transitions
        if (agentIsBusy || processingNextFlag || isTransitioningToNextFlag) return;

        // Set transition flag to prevent double-clicks
        isTransitioningToNextFlag = true;
        processingNextFlag = true;

        // Start the transition process via coroutine for better control
        StartCoroutine(ProcessNextFlag());
    }

    private IEnumerator ProcessNextFlag()
    {
        // Wait a frame to ensure all UI updates are complete
        yield return null;

        // Complete current trial FIRST, before any increments
        if (experimentController != null)
        {
            experimentController.CompleteCurrentTrial();
        }

        // Wait a frame to ensure trial is properly ended
        yield return null;

        // Hide feedback panels AFTER trial is completed
        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
        if (nextFlagButton != null) nextFlagButton.SetActive(false);

        // Now increment counters
        currentDataFlagIndex++;
        totalFlagsCompleted++;

        // Use cached total for safety
        int totalFlagsToProcess = (totalFlags > 0) ? totalFlags :
            ((dataFlagManager != null && dataFlagManager.quizFlags != null) ? dataFlagManager.quizFlags.Count : 0);

        // Check if we've completed all flags
        if (currentDataFlagIndex >= totalFlagsToProcess)
        {
            // Complete the session and show final summary
            if (experimentController != null)
            {
                experimentController.CompleteSession();
            }

            processingNextFlag = false;
            isTransitioningToNextFlag = false;
            ShowFinalSummary();
            yield break;
        }

        // Reset for next flag
        currentClueIndex = 0;
        totalCluesProvided = 0;
        agentHasResponded = false;

        // Wait another frame before starting new trial
        yield return null;

        // Start new trial for next flag
        if (experimentController != null)
        {
            experimentController.StartNextTrial();
        }

        // Wait one more frame to ensure trial is started
        yield return null;

        // Reset flags after brief delay
        ProcessingNextFlagComplete();
    }

    private void ProcessingNextFlagComplete()
    {
        // Load next flag
        InitializePanels();

        // Reset flags
        processingNextFlag = false;
        isTransitioningToNextFlag = false;
    }

    public void SetAgentBusyState(bool isBusy)
    {
        if (agentIsBusy != isBusy)
        {
            agentIsBusy = isBusy;
            UpdateInteractiveElements();
        }
    }

    public void ForceNextPanel()
    {
        if (inWelcomeScreen) return;

        agentHasResponded = true;
        OnNextClicked();
    }



    public void OnFinalInteractionButtonClicked()
    {
        if (agentIsBusy) return;

        // End all trials and session
        if (experimentController != null)
        {
            experimentController.EndExperiment();
        }

        // Get next scene name - ALWAYS call GetNameNextSceneInSequence() to increment the index
        if (ParticipantSessionConfig.instance != null)
        {
            // Always get the next scene, which increments the scene index
            string nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();

            if (!string.IsNullOrEmpty(nextScene))
            {
                Debug.Log($"Moving to next scene: {nextScene}");
                PlayerPrefs.SetString("NextSceneToLoad", nextScene);
                PlayerPrefs.Save();

                // Use a simple delay before loading
                Invoke("LoadNextSceneDirectly", 1.5f);
            }
            else
            {
                Debug.LogError("Next scene name is empty!");
            }
        }
        else
        {
            Debug.LogError("ParticipantSessionConfig.instance is null!");
        }
    }

    private void LoadNextSceneDirectly()
    {
        string sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "");
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void SetupColorBoxes()
    {
        if (colorsUI.Count == 0)
        {
            GameObject[] boxes = {
                GameObject.Find("Box1"),
                GameObject.Find("Box2"),
                GameObject.Find("Box3"),
                GameObject.Find("Box4")
            };

            foreach (var box in boxes)
            {
                if (box != null)
                {
                    Image img = box.GetComponent<Image>();
                    if (img != null)
                    {
                        colorsUI.Add(img);
                    }
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
            updateCoroutine = null;
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(FlagQuizManager))]
public class FlagQuizManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var myScript = target as FlagQuizManager;

        GUILayout.Space(10);
        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

        if (GUILayout.Button("Start Experiment"))
        {
            myScript.OnStartButtonClicked();
        }

        if (GUILayout.Button("Next Clue"))
        {
            myScript.OnNextClicked();
        }

        if (myScript.currentClueIndex >= 3)
        {
            if (GUILayout.Button("Next Flag"))
            {
                myScript.OnNextFlagClicked();
            }
        }

        if (GUILayout.Button("Finish Experiment"))
        {
            myScript.OnFinalInteractionButtonClicked();
        }

        if (GUILayout.Button("Force UI Update"))
        {
            if (myScript.GetType().GetMethod("ForceUpdateElements",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null)
            {
                myScript.GetType().GetMethod("ForceUpdateElements",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(myScript, null);
            }
        }
    }
}
#endif
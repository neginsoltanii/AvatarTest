



////NEW NEW wrong

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;
//using UXF;

//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class FlagQuizManager : MonoBehaviour
//{
//    [Header("Content Panels")]
//    [SerializeField] private GameObject[] contentPanels;
//    [SerializeField] private GameObject welcomePanel;
//    [SerializeField] private GameObject finalSummaryPanel;

//    [Header("Navigation")]
//    [SerializeField] private GameObject nextButton;
//    [SerializeField] private GameObject nextFlagButton;
//    [SerializeField] private Button startButton;
//    [SerializeField] private Button finalNextInteractionButton;
//    [SerializeField] private string nextSceneName; // Will be overridden by ParticipantSessionConfig

//    [Header("Options")]
//    [SerializeField] private GameObject optionsPanel;
//    [SerializeField] private GameObject[] optionButtons;

//    [Header("Feedback")]
//    [SerializeField] private GameObject correctFeedbackPanel;
//    [SerializeField] private GameObject incorrectFeedbackPanel;

//    [Header("Dynamic UI from DataFlag")]
//    public DataFlagManager dataFlagManager;
//    public int currentDataFlagIndex = 0;
//    public int totalFlagsCompleted = 0;  // Track how many flags have been completed
//    public List<Image> colorsUI;
//    public Image flagPatternUI;
//    public Image flagDetailsUI;
//    public TMP_Text patternDescriptionText;
//    public TMP_Text detailsDescriptionText;
//    public TMP_Text factDescriptionText;
//    public List<TMP_Text> optionsUI;

//    [Header("UXF Integration")]
//    public ExperimentController experimentController;

//    [Header("Debug")]
//    [SerializeField] private bool debugMode = false;

//    public int currentClueIndex = 0;
//    public bool agentHasResponded = false;
//    public int totalCluesProvided = 0;
//    private bool agentIsBusy = false;
//    private bool inWelcomeScreen = true;
//    private int correctAnswers = 0;  // Track correct answers
//    private bool buttonEventsRegistered = false;
//    private bool forceEventReconnect = true; // Force reconnect events on scene load
//    private Coroutine updateCoroutine;

//    // Backup of current trial results for periodic saving
//    private Dictionary<string, object> backupResults = new Dictionary<string, object>();

//    private void Awake()
//    {
//        // Fix multiple EventSystems if present
//        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
//        if (eventSystems.Length > 1)
//        {
//            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");
//            for (int i = 1; i < eventSystems.Length; i++)
//            {
//                eventSystems[i].enabled = false;
//            }
//        }
//    }

//    //private void Start()
//    //{
//    //    currentDataFlagIndex = 0;
//    //    currentClueIndex = 0;
//    //    totalCluesProvided = 0;
//    //    totalFlagsCompleted = 0;

//    //    // Auto-assign ExperimentController if needed
//    //    if (experimentController == null)
//    //    {
//    //        experimentController = FindObjectOfType<ExperimentController>();
//    //        Debug.Log("Auto-assigned ExperimentController: " + (experimentController != null));
//    //    }

//    //    // Direct connection to speech events - critical for button visibility
//    //    LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//    //    if (llmComponent != null && llmComponent.ttsOpenAI != null)
//    //    {
//    //        // Clean up any existing connection first to avoid duplicates
//    //        llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//    //        // Add our direct connection
//    //        llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//    //        Debug.Log("Connected to TTS speech completion event");
//    //    }

//    //    // Show welcome panel first
//    //    if (welcomePanel != null)
//    //        welcomePanel.SetActive(true);

//    //    // Ensure all color boxes are properly set up
//    //    SetupColorBoxes();

//    //    HideGamePanels();

//    //    if (finalSummaryPanel != null)
//    //        finalSummaryPanel.SetActive(false);

//    //    inWelcomeScreen = true;

//    //    // Set up button events
//    //    SetupButtonEvents();

//    //    // Get next scene name from ParticipantSessionConfig if available
//    //    if (ParticipantSessionConfig.instance != null)
//    //    {
//    //        // This is just informational - we'll get the actual next scene when needed
//    //        string nextInSequence = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
//    //        nextSceneName = nextInSequence; // Store this for later use
//    //        Debug.Log("Next scene in sequence: " + nextInSequence);
//    //    }
//    //    else
//    //    {
//    //        Debug.LogWarning("ParticipantSessionConfig.instance is null - scene transitions may not work correctly");
//    //    }

//    //    // Initial update of UI interactive states
//    //    UpdateInteractiveElements();

//    //    // Start periodic data save
//    //    StartCoroutine(PeriodicDataSave());

//    //    // Start periodic UI update to ensure buttons appear correctly
//    //    updateCoroutine = StartCoroutine(PeriodicUIUpdate());
//    //}

//    private void Start()
//    {
//        currentDataFlagIndex = 0;
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        totalFlagsCompleted = 0;

//        // Auto-assign ExperimentController if needed
//        if (experimentController == null)
//        {
//            experimentController = FindObjectOfType<ExperimentController>();
//            Debug.Log("Auto-assigned ExperimentController: " + (experimentController != null));
//        }

//        // Direct connection to speech events - critical for button visibility
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null && llmComponent.ttsOpenAI != null)
//        {
//            // Clean up any existing connection first to avoid duplicates
//            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//            // Add our direct connection
//            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//            Debug.Log("Connected to TTS speech completion event");
//        }

//        // Show welcome panel first
//        if (welcomePanel != null)
//            welcomePanel.SetActive(true);

//        // Ensure all color boxes are properly set up
//        SetupColorBoxes();

//        HideGamePanels();

//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        inWelcomeScreen = true;

//        // Set up button events
//        SetupButtonEvents();

//        // Get next scene name from ParticipantSessionConfig if available
//        // Using GetNextSceneNamePreview() instead of GetNameNextSceneInSequence() to avoid premature increment
//        if (ParticipantSessionConfig.instance != null)
//        {
//            // This is just informational - we'll get the actual next scene when needed
//            string nextInSequence = ParticipantSessionConfig.instance.GetNextSceneNamePreview();
//            nextSceneName = nextInSequence; // Store this for later use
//            Debug.Log("Next scene in sequence: " + nextInSequence);
//        }
//        else
//        {
//            Debug.LogWarning("ParticipantSessionConfig.instance is null - scene transitions may not work correctly");
//        }

//        // Initial update of UI interactive states
//        UpdateInteractiveElements();

//        // Start periodic data save
//        StartCoroutine(PeriodicDataSave());

//        // Start periodic UI update to ensure buttons appear correctly
//        updateCoroutine = StartCoroutine(PeriodicUIUpdate());

//        // ADD DEBUG INFO ABOUT FLAGS
//        if (dataFlagManager != null && dataFlagManager.quizFlags != null)
//        {
//            Debug.Log($"=== FLAG DEBUG INFO ===");
//            Debug.Log($"Total flags configured: {dataFlagManager.quizFlags.Count}");
//            for (int i = 0; i < dataFlagManager.quizFlags.Count; i++)
//            {
//                var flag = dataFlagManager.quizFlags[i];
//                Debug.Log($"Flag {i}: {flag.flagName}");
//            }
//            Debug.Log($"======================");
//        }
//        else
//        {
//            Debug.LogError("DataFlagManager or quizFlags is null!");
//        }
//    }

//    private IEnumerator PeriodicUIUpdate()
//    {
//        while (true)
//        {
//            // Wait a bit before checking
//            yield return new WaitForSeconds(0.5f);

//            // Check for key UI states that might be incorrect
//            bool shouldShowNext = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
//                                 currentClueIndex < contentPanels.Length - 1;

//            bool shouldShowOptions = currentClueIndex == contentPanels.Length - 1 &&
//                                    agentHasResponded && !agentIsBusy;

//            // Verify next button visibility
//            if (nextButton != null && shouldShowNext && !nextButton.activeSelf)
//            {
//                if (debugMode) Debug.Log("Periodic update: Forcing next button to show");
//                nextButton.SetActive(true);

//                Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//                if (nextToggle != null)
//                {
//                    nextToggle.interactable = true;
//                }
//            }

//            // Verify options panel visibility
//            if (optionsPanel != null && shouldShowOptions && !optionsPanel.activeSelf)
//            {
//                if (debugMode) Debug.Log("Periodic update: Forcing options panel to show");
//                optionsPanel.SetActive(true);

//                // Also make sure option buttons are interactable
//                foreach (GameObject option in optionButtons)
//                {
//                    Toggle toggle = option.GetComponent<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }
//                }
//            }
//        }
//    }

//    // Added method to expose agent busy state
//    public bool GetAgentBusyState()
//    {
//        return agentIsBusy;
//    }

//    private void SetupButtonEvents()
//    {
//        if (!forceEventReconnect && buttonEventsRegistered) return;

//        // Set up the start button
//        if (startButton != null)
//        {
//            startButton.onClick.RemoveAllListeners();
//            startButton.onClick.AddListener(OnStartButtonClicked);
//            Debug.Log("Start button event registered");
//        }

//        // Set up final next interaction button
//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.onClick.RemoveAllListeners();
//            finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
//            Debug.Log("Final next interaction button event registered");
//        }

//        // Handle any Toggle in nextButton
//        if (nextButton != null)
//        {
//            // Try Toggle first
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.onValueChanged.RemoveAllListeners();
//                nextToggle.onValueChanged.AddListener((value) => {
//                    if (value) OnNextClicked();
//                });
//                Debug.Log("Next button toggle event registered");
//            }

//            // Additionally try Button
//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.onClick.RemoveAllListeners();
//                nextBtn.onClick.AddListener(OnNextClicked);
//                Debug.Log("Next button click event registered");
//            }
//        }

//        // Handle option buttons
//        if (optionButtons != null)
//        {
//            for (int i = 0; i < optionButtons.Length; i++)
//            {
//                int optionIndex = i; // Capture for lambda

//                if (optionButtons[i] != null)
//                {
//                    Toggle optionToggle = optionButtons[i].GetComponentInChildren<Toggle>();
//                    if (optionToggle != null)
//                    {
//                        optionToggle.onValueChanged.RemoveAllListeners();
//                        optionToggle.onValueChanged.AddListener((value) => {
//                            if (value) SelectOption(optionIndex);
//                        });
//                    }

//                    Button optionButton = optionButtons[i].GetComponentInChildren<Button>();
//                    if (optionButton != null)
//                    {
//                        optionButton.onClick.RemoveAllListeners();
//                        optionButton.onClick.AddListener(() => SelectOption(optionIndex));
//                    }
//                }
//            }
//        }

//        // Handle next flag button
//        if (nextFlagButton != null)
//        {
//            // Try for toggle
//            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
//            if (nextFlagToggle != null)
//            {
//                nextFlagToggle.onValueChanged.RemoveAllListeners();
//                nextFlagToggle.onValueChanged.AddListener((value) => {
//                    if (value) OnNextFlagClicked();
//                });
//            }

//            // Also check for button
//            Button nextFlagBtn = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtn != null)
//            {
//                nextFlagBtn.onClick.RemoveAllListeners();
//                nextFlagBtn.onClick.AddListener(OnNextFlagClicked);
//            }
//        }

//        buttonEventsRegistered = true;
//    }

//    public void OnStartButtonClicked()
//    {
//        // Only allow starting if agent is not busy
//        if (agentIsBusy)
//            return;

//        Debug.Log("Start button clicked");

//        if (welcomePanel != null)
//            welcomePanel.SetActive(false);

//        inWelcomeScreen = false;

//        // Start the experiment
//        if (experimentController != null)
//        {
//            experimentController.StartExperiment();
//        }

//        InitializePanels();
//    }

//    private void HideGamePanels()
//    {
//        foreach (GameObject panel in contentPanels)
//        {
//            if (panel != null)
//                panel.SetActive(false);
//        }
//        if (nextButton != null) nextButton.SetActive(false);
//        if (nextFlagButton != null) nextFlagButton.SetActive(false);
//        if (optionsPanel != null) optionsPanel.SetActive(false);
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
//    }

//    public void ShowFinalSummary()
//    {
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//        {
//            finalSummaryPanel.SetActive(true);
//            // Ensure the final button state is correct
//            UpdateInteractiveElements();

//            // Notify experiment controller we're in summary
//            if (experimentController != null)
//            {
//                experimentController.OnEnterFinalSummary();
//            }
//        }
//    }

//    public void InitializePanels()
//    {
//        // Verify we have flag data
//        if (dataFlagManager == null || dataFlagManager.quizFlags.Count == 0)
//        {
//            Debug.LogError("No data flags available!");
//            return;
//        }

//        // Verify we're not out of bounds
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            Debug.LogWarning($"Flag index out of bounds: {currentDataFlagIndex}, total flags: {dataFlagManager.quizFlags.Count}");
//            currentDataFlagIndex = 0;
//        }

//        LoadNextFlagData(currentDataFlagIndex);
//        ShowCurrentContent();
//    }

//    private void LoadNextFlagData(int flagIndex)
//    {
//        if (flagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            Debug.LogWarning("Flag index out of bounds: " + flagIndex);
//            return;
//        }

//        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];

//        // Handle dynamic color boxes based on the flag's color count
//        int flagColorCount = dflag.colors.Count;

//        // Set colors and manage visibility of color boxes
//        for (int i = 0; i < colorsUI.Count; i++)
//        {
//            if (i < flagColorCount && i < dflag.colors.Count)
//            {
//                // This color box should be active
//                colorsUI[i].gameObject.SetActive(true);
//                colorsUI[i].color = new Color(dflag.colors[i].r, dflag.colors[i].g, dflag.colors[i].b, 1f);
//            }
//            else
//            {
//                // This color box should be hidden
//                colorsUI[i].gameObject.SetActive(false);
//            }
//        }

//        // Apply sprites
//        if (flagPatternUI != null) flagPatternUI.sprite = dflag.flagPattern;
//        if (flagDetailsUI != null) flagDetailsUI.sprite = dflag.flagDetails;

//        // Apply text descriptions
//        if (patternDescriptionText != null) patternDescriptionText.text = dflag.patternDescription;
//        if (detailsDescriptionText != null) detailsDescriptionText.text = dflag.detailsDescription;
//        if (factDescriptionText != null) factDescriptionText.text = dflag.factDescription;

//        // Apply option text if we have enough options
//        if (optionsUI.Count >= 4 && dflag.options.Length >= 4)
//        {
//            optionsUI[0].text = dflag.options[0];
//            optionsUI[1].text = dflag.options[1];
//            optionsUI[2].text = dflag.options[2];
//            optionsUI[3].text = dflag.options[3];
//        }
//        else
//        {
//            Debug.LogWarning("Options array size mismatch");
//        }
//    }

//    private void ShowCurrentContent()
//    {
//        // First hide everything
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        // Clamp the clue index to valid range
//        currentClueIndex = Mathf.Clamp(currentClueIndex, 0, contentPanels.Length - 1);

//        // Then show only what needs to be shown
//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(true);
//        }

//        // Always ensure options panel is hidden initially - it will be shown only after agent responds
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        agentHasResponded = false;

//        // Update interactive elements after changing content
//        UpdateInteractiveElements();
//    }

//    public void TriggerAgent()
//    {
//        if (agentHasResponded || inWelcomeScreen) return;

//        // Record prompt time in experiment controller
//        if (experimentController != null)
//        {
//            experimentController.RecordCluePrompt(totalCluesProvided + 1);
//        }

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;

//            // Only send the message if we haven't responded yet
//            if (!agentHasResponded)
//            {
//                string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//                llmComponent.TextToLLM(message);
//            }

//            // Set the agent busy flag
//            agentIsBusy = true;

//            // Update UI interactive states
//            UpdateInteractiveElements();
//        }
//        else
//        {
//            Debug.LogError("LLM component not found");
//        }
//    }

//    // Central method to update all interactive UI elements based on agent state
//    private void UpdateInteractiveElements()
//    {
//        if (debugMode)
//        {
//            Debug.Log($"UpdateInteractiveElements - clueIndex: {currentClueIndex}, " +
//                    $"inWelcome: {inWelcomeScreen}, agentResponded: {agentHasResponded}, " +
//                    $"agentBusy: {agentIsBusy}");
//        }

//        // Handle Next button
//        if (nextButton != null)
//        {
//            bool shouldBeActive = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
//                                  currentClueIndex < contentPanels.Length - 1;

//            nextButton.SetActive(shouldBeActive);

//            if (debugMode)
//                Debug.Log($"Next button visibility set to: {shouldBeActive}");

//            // Make both Toggle and Button components interactable if present
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = shouldBeActive;
//            }

//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.interactable = shouldBeActive;
//            }
//        }

//        // Handle options panel and buttons
//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

//        // Control visibility of the entire options panel
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(shouldOptionsBeVisible);
//            if (debugMode)
//                Debug.Log($"Options panel visibility set to: {shouldOptionsBeVisible}");
//        }

//        // Control interactability of option buttons
//        if (optionButtons != null)
//        {
//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = shouldOptionsBeVisible;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = shouldOptionsBeVisible;
//                    }
//                }
//            }
//        }

//        // Handle Next Flag button
//        if (nextFlagButton != null)
//        {
//            // Only keep current state, don't change visibility here
//            bool isCurrentlyActive = nextFlagButton.activeSelf;
//            nextFlagButton.SetActive(isCurrentlyActive);

//            // Make both Button and Toggle interactable if present
//            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtnComponent != null)
//            {
//                nextFlagBtnComponent.interactable = !agentIsBusy;
//            }

//            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
//            if (nextFlagToggle != null)
//            {
//                nextFlagToggle.interactable = !agentIsBusy;
//            }
//        }

//        // Handle Start button
//        if (startButton != null)
//        {
//            startButton.interactable = !agentIsBusy;
//        }

//        // Handle Final Next Interaction button
//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.interactable = !agentIsBusy;
//        }
//    }

//    public void OnAgentFinishedSpeaking()
//    {
//        // Record response time in experiment controller
//        if (experimentController != null)
//        {
//            experimentController.RecordClueResponse(totalCluesProvided, Time.time);
//        }

//        // Force agent state update
//        agentHasResponded = true;
//        agentIsBusy = false;

//        // Don't continue if we're in welcome screen
//        if (inWelcomeScreen) return;

//        // Update UI elements immediately
//        UpdateInteractiveElements();

//        // CRITICAL: Always check if this is the last clue and force options if needed
//        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
//        {
//            optionsPanel.SetActive(true);

//            // Also make sure option buttons are interactable
//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    // Try both Toggle and Button components
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = true;
//                    }
//                }
//            }
//        }

//        // Force another update after a short delay
//        Invoke("ForceUpdateElements", 0.2f);
//    }

//    // Added method to force UI update
//    private void ForceUpdateElements()
//    {
//        // Force agent state
//        agentHasResponded = true;
//        agentIsBusy = false;

//        // Update all elements
//        UpdateInteractiveElements();

//        // Explicitly force visibility of Next button
//        if (nextButton != null && currentClueIndex < contentPanels.Length - 1)
//        {
//            nextButton.SetActive(true);

//            // Make both Toggle and Button components interactable
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = true;
//            }

//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.interactable = true;
//            }
//        }

//        // Explicitly force visibility of options if on last clue
//        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
//        {
//            optionsPanel.SetActive(true);

//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    // Try both Toggle and Button components
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = true;
//                    }
//                }
//            }
//        }
//    }

//    public void OnNextClicked()
//    {
//        Debug.Log("OnNextClicked called");

//        if (!agentHasResponded || agentIsBusy || inWelcomeScreen)
//        {
//            Debug.Log("Cannot proceed: agentHasResponded=" + agentHasResponded +
//                     ", agentIsBusy=" + agentIsBusy +
//                     ", inWelcomeScreen=" + inWelcomeScreen);
//            return;
//        }

//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        Debug.Log("Moving to clue index: " + currentClueIndex);
//        ShowCurrentContent();
//    }

//    public void SelectOption(int clickedOption)
//    {
//        Debug.Log("Selected option: " + clickedOption);

//        // If we're already showing feedback, don't allow further selections
//        if (correctFeedbackPanel != null && correctFeedbackPanel.activeSelf)
//        {
//            Debug.Log("Ignoring option selection - already showing feedback");
//            return;
//        }

//        if (incorrectFeedbackPanel != null && incorrectFeedbackPanel.activeSelf)
//        {
//            Debug.Log("Ignoring option selection - already showing feedback");
//            return;
//        }

//        // Only allow selection if agent is not busy
//        if (agentIsBusy)
//            return;

//        Debug.Log("User chose the option " + clickedOption);

//        // Hide options panel ONLY AFTER selection is confirmed
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        // Also disable individual option buttons for extra safety
//        if (optionButtons != null)
//        {
//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    option.SetActive(false); // Completely hide each option button
//                }
//            }
//        }

//        // Hide the current content panel
//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(false);
//        }

//        bool wasItCorrectGuess = false;

//        // Verify index bounds before accessing data
//        if (currentDataFlagIndex < dataFlagManager.quizFlags.Count)
//        {
//            wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
//        }

//        // Record the selection in experiment controller
//        if (experimentController != null)
//        {
//            experimentController.RecordAnswer(clickedOption, wasItCorrectGuess);
//        }

//        if (wasItCorrectGuess)
//        {
//            if (correctFeedbackPanel != null)
//                correctFeedbackPanel.SetActive(true);

//            if (incorrectFeedbackPanel != null)
//                incorrectFeedbackPanel.SetActive(false);

//            correctAnswers++; // Track correct answers
//        }
//        else
//        {
//            if (correctFeedbackPanel != null)
//                correctFeedbackPanel.SetActive(false);

//            if (incorrectFeedbackPanel != null)
//                incorrectFeedbackPanel.SetActive(true);
//        }

//        // Show next flag button
//        if (nextFlagButton != null)
//        {
//            nextFlagButton.SetActive(true);
//        }

//        // Update interactive states
//        UpdateInteractiveElements();
//    }

//    public void OnNextFlagClicked()
//    {
//        Debug.Log("Next flag button clicked");

//        // Only allow proceeding if agent is not busy
//        if (agentIsBusy)
//            return;

//        // Complete current flag data recording
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentFlag();
//        }

//        // Hide feedback panels
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
//        if (nextFlagButton != null) nextFlagButton.SetActive(false);

//        // Increment flag index
//        currentDataFlagIndex++;
//        totalFlagsCompleted++;

//        // Check if we've completed all flags
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            Debug.Log("All flags completed - showing final summary");

//            // Complete the session
//            if (experimentController != null)
//            {
//                experimentController.CompleteSession();
//            }

//            ShowFinalSummary();
//            return;
//        }

//        // Reset for next flag
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        agentHasResponded = false;

//        // Start new flag tracking
//        if (experimentController != null)
//        {
//            experimentController.StartNewFlag();
//        }

//        // Load next flag
//        Debug.Log($"Loading flag {currentDataFlagIndex}: {dataFlagManager.quizFlags[currentDataFlagIndex].flagName}");
//        InitializePanels();
//    }

//    public void SetAgentBusyState(bool isBusy)
//    {
//        // Only take action if the state is changing
//        if (agentIsBusy != isBusy)
//        {
//            agentIsBusy = isBusy;
//            if (debugMode)
//                Debug.Log("Agent busy state changed to: " + isBusy);

//            // Update all UI interactive states
//            UpdateInteractiveElements();
//        }
//    }

//    public void ForceNextPanel()
//    {
//        if (inWelcomeScreen) return;

//        Debug.Log("ForceNextPanel called - bypassing agent check");
//        agentHasResponded = true;
//        OnNextClicked();
//    }

//    private IEnumerator PeriodicDataSave()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(30f); // Save every 30 seconds

//            if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
//            {
//                if (debugMode)
//                    Debug.Log("Attempting periodic save");

//                try
//                {
//                    // Store current state
//                    backupResults.Clear();
//                    int currentClueIndex = this.currentClueIndex;
//                    int totalCluesProvided = this.totalCluesProvided;
//                    bool agentHasResponded = this.agentHasResponded;
//                    int currentFlagIndex = this.currentDataFlagIndex;

//                    // Create a backup of trial data
//                    foreach (var key in UXF.Session.instance.CurrentTrial.result.Keys)
//                    {
//                        backupResults[key] = UXF.Session.instance.CurrentTrial.result[key];
//                    }

//                    // Don't end current trial if we're in the middle of something important
//                    if (!agentIsBusy && !inWelcomeScreen)
//                    {
//                        // End current trial and begin new one to force a save
//                        UXF.Session.instance.CurrentTrial.End();
//                        UXF.Session.instance.BeginNextTrial();

//                        // Restore state and trial data
//                        this.currentClueIndex = currentClueIndex;
//                        this.totalCluesProvided = totalCluesProvided;
//                        this.agentHasResponded = agentHasResponded;
//                        this.currentDataFlagIndex = currentFlagIndex;

//                        // Restore saved results to new trial
//                        foreach (var pair in backupResults)
//                        {
//                            UXF.Session.instance.CurrentTrial.result[pair.Key] = pair.Value;
//                        }

//                        if (debugMode)
//                            Debug.Log("Periodic save completed successfully");
//                    }
//                    else
//                    {
//                        if (debugMode)
//                            Debug.Log("Skipped periodic save due to active interaction");
//                    }
//                }
//                catch (System.Exception e)
//                {
//                    Debug.LogWarning("Periodic save failed: " + e.Message);
//                }
//            }

//            yield return null;
//        }
//    }

//    public void OnFinalInteractionButtonClicked()
//    {
//        // Only allow proceeding if agent is not busy
//        if (agentIsBusy)
//            return;

//        // Ensure session is completed
//        if (experimentController != null)
//        {
//            experimentController.CompleteSession();
//        }

//        Debug.Log("Final interaction button clicked");

//        // Complete trial if not already ended
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentTrial();
//        }

//        // End session properly
//        if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
//        {
//            UXF.Session.instance.End();
//        }

//        // Get next scene name directly from ParticipantSessionConfig
//        if (ParticipantSessionConfig.instance != null)
//        {
//            string nextScene = nextSceneName;
//            if (string.IsNullOrEmpty(nextScene))
//            {
//                nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
//            }

//            if (!string.IsNullOrEmpty(nextScene))
//            {
//                Debug.Log("Loading next scene: " + nextScene);

//                // Store scene name for delayed loading
//                PlayerPrefs.SetString("NextSceneToLoad", nextScene);
//                PlayerPrefs.Save();

//                // Use direct method call for reliability
//                Invoke("LoadNextSceneDirectly", 1.5f);
//            }
//            else
//            {
//                Debug.LogError("Next scene name is empty!");
//            }
//        }
//        else
//        {
//            Debug.LogError("ParticipantSessionConfig.instance is null!");
//        }
//    }

//    // Add this new method for direct scene loading
//    private void LoadNextSceneDirectly()
//    {
//        string sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "");
//        if (!string.IsNullOrEmpty(sceneToLoad))
//        {
//            Debug.Log("Directly loading scene: " + sceneToLoad);
//            SceneManager.LoadScene(sceneToLoad);
//        }
//        else
//        {
//            Debug.LogError("NextSceneToLoad is empty in PlayerPrefs!");
//        }
//    }

//    // For better reliability, we'll use a coroutine-based approach as a fallback
//    private IEnumerator LoadSpecificSceneAfterDelay(string sceneName, float delay = 1.5f)
//    {
//        // Wait longer on Quest to ensure data is flushed to storage
//        Debug.Log("Waiting before loading scene: " + sceneName);
//        yield return new WaitForSeconds(delay);

//        if (!string.IsNullOrEmpty(sceneName))
//        {
//            Debug.Log("Loading scene: " + sceneName);
//            SceneManager.LoadScene(sceneName);
//        }
//        else
//        {
//            Debug.LogWarning("No scene name provided!");
//        }
//    }

//    private void SetupColorBoxes()
//    {
//        // Find all color boxes if not manually assigned
//        if (colorsUI.Count == 0)
//        {
//            // Try to find color boxes by name
//            GameObject[] boxes = {
//            GameObject.Find("Box1"),
//            GameObject.Find("Box2"),
//            GameObject.Find("Box3"),
//            GameObject.Find("Box4")
//        };

//            foreach (var box in boxes)
//            {
//                if (box != null)
//                {
//                    Image img = box.GetComponent<Image>();
//                    if (img != null)
//                    {
//                        colorsUI.Add(img);
//                    }
//                }
//            }
//        }

//        Debug.Log($"Color UI elements found: {colorsUI.Count}");
//    }

//    private void OnDestroy()
//    {
//        // Clean up the coroutine if active
//        if (updateCoroutine != null)
//        {
//            StopCoroutine(updateCoroutine);
//            updateCoroutine = null;
//        }
//    }


//}

//#if UNITY_EDITOR
//[CustomEditor(typeof(FlagQuizManager))]
//public class FlagQuizManagerEditor : Editor
//{
//    public override void OnInspectorGUI()
//    {
//        // Draw default inspector first
//        base.OnInspectorGUI();

//        var myScript = target as FlagQuizManager;

//        GUILayout.Space(10);
//        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

//        if (GUILayout.Button("Start Experiment"))
//        {
//            myScript.OnStartButtonClicked();
//        }

//        if (GUILayout.Button("Next Clue"))
//        {
//            myScript.OnNextClicked();
//        }

//        // Only show Next Flag button if we're on the last clue
//        if (myScript.currentClueIndex >= 3)
//        {
//            if (GUILayout.Button("Next Flag"))
//            {
//                myScript.OnNextFlagClicked();
//            }
//        }

//        if (GUILayout.Button("Finish Experiment"))
//        {
//            myScript.OnFinalInteractionButtonClicked();
//        }

//        if (GUILayout.Button("Force UI Update"))
//        {
//            if (myScript.GetType().GetMethod("ForceUpdateElements",
//                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null)
//            {
//                myScript.GetType().GetMethod("ForceUpdateElements",
//                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(myScript, null);
//            }
//        }
//    }
//}
//#endif



//2 trials :)

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;
//using UXF;

//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class FlagQuizManager : MonoBehaviour
//{
//    [Header("Content Panels")]
//    [SerializeField] private GameObject[] contentPanels;
//    [SerializeField] private GameObject welcomePanel;
//    [SerializeField] private GameObject finalSummaryPanel;

//    [Header("Navigation")]
//    [SerializeField] private GameObject nextButton;
//    [SerializeField] private GameObject nextFlagButton;
//    [SerializeField] private Button startButton;
//    [SerializeField] private Button finalNextInteractionButton;
//    [SerializeField] private string nextSceneName;

//    [Header("Options")]
//    [SerializeField] private GameObject optionsPanel;
//    [SerializeField] private GameObject[] optionButtons;

//    [Header("Feedback")]
//    [SerializeField] private GameObject correctFeedbackPanel;
//    [SerializeField] private GameObject incorrectFeedbackPanel;

//    [Header("Dynamic UI from DataFlag")]
//    public DataFlagManager dataFlagManager;
//    public int currentDataFlagIndex = 0;
//    public int totalFlagsCompleted = 0;
//    public List<Image> colorsUI;
//    public Image flagPatternUI;
//    public Image flagDetailsUI;
//    public TMP_Text patternDescriptionText;
//    public TMP_Text detailsDescriptionText;
//    public TMP_Text factDescriptionText;
//    public List<TMP_Text> optionsUI;

//    [Header("UXF Integration")]
//    public ExperimentController experimentController;

//    [Header("Debug")]
//    [SerializeField] private bool debugMode = false;

//    public int currentClueIndex = 0;
//    public bool agentHasResponded = false;
//    public int totalCluesProvided = 0;
//    private bool agentIsBusy = false;
//    private bool inWelcomeScreen = true;
//    private int correctAnswers = 0;
//    private bool buttonEventsRegistered = false;
//    private bool forceEventReconnect = true;
//    private Coroutine updateCoroutine;

//    private void Awake()
//    {
//        // Fix multiple EventSystems if present
//        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
//        if (eventSystems.Length > 1)
//        {
//            for (int i = 1; i < eventSystems.Length; i++)
//            {
//                eventSystems[i].enabled = false;
//            }
//        }
//    }

//    private void Start()
//    {
//        currentDataFlagIndex = 0;
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        totalFlagsCompleted = 0;

//        // Auto-assign ExperimentController if needed
//        if (experimentController == null)
//        {
//            experimentController = FindObjectOfType<ExperimentController>();
//        }

//        // Connect to TTS completion event
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null && llmComponent.ttsOpenAI != null)
//        {
//            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//        }

//        // Initialize UI
//        if (welcomePanel != null)
//            welcomePanel.SetActive(true);

//        SetupColorBoxes();
//        HideGamePanels();

//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        inWelcomeScreen = true;
//        SetupButtonEvents();

//        // Get next scene name preview
//        if (ParticipantSessionConfig.instance != null)
//        {
//            string nextInSequence = ParticipantSessionConfig.instance.GetNextSceneNamePreview();
//            nextSceneName = nextInSequence;
//        }

//        UpdateInteractiveElements();
//        updateCoroutine = StartCoroutine(PeriodicUIUpdate());
//    }

//    private IEnumerator PeriodicUIUpdate()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(0.5f);

//            bool shouldShowNext = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
//                                 currentClueIndex < contentPanels.Length - 1;

//            bool shouldShowOptions = currentClueIndex == contentPanels.Length - 1 &&
//                                    agentHasResponded && !agentIsBusy;

//            if (nextButton != null && shouldShowNext && !nextButton.activeSelf)
//            {
//                nextButton.SetActive(true);
//                Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//                if (nextToggle != null)
//                {
//                    nextToggle.interactable = true;
//                }
//            }

//            if (optionsPanel != null && shouldShowOptions && !optionsPanel.activeSelf)
//            {
//                optionsPanel.SetActive(true);
//                foreach (GameObject option in optionButtons)
//                {
//                    Toggle toggle = option.GetComponent<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }
//                }
//            }
//        }
//    }

//    public bool GetAgentBusyState()
//    {
//        return agentIsBusy;
//    }

//    private void SetupButtonEvents()
//    {
//        if (!forceEventReconnect && buttonEventsRegistered) return;

//        if (startButton != null)
//        {
//            startButton.onClick.RemoveAllListeners();
//            startButton.onClick.AddListener(OnStartButtonClicked);
//        }

//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.onClick.RemoveAllListeners();
//            finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
//        }

//        if (nextButton != null)
//        {
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.onValueChanged.RemoveAllListeners();
//                nextToggle.onValueChanged.AddListener((value) => {
//                    if (value) OnNextClicked();
//                });
//            }

//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.onClick.RemoveAllListeners();
//                nextBtn.onClick.AddListener(OnNextClicked);
//            }
//        }

//        if (optionButtons != null)
//        {
//            for (int i = 0; i < optionButtons.Length; i++)
//            {
//                int optionIndex = i;

//                if (optionButtons[i] != null)
//                {
//                    Toggle optionToggle = optionButtons[i].GetComponentInChildren<Toggle>();
//                    if (optionToggle != null)
//                    {
//                        optionToggle.onValueChanged.RemoveAllListeners();
//                        optionToggle.onValueChanged.AddListener((value) => {
//                            if (value) SelectOption(optionIndex);
//                        });
//                    }

//                    Button optionButton = optionButtons[i].GetComponentInChildren<Button>();
//                    if (optionButton != null)
//                    {
//                        optionButton.onClick.RemoveAllListeners();
//                        optionButton.onClick.AddListener(() => SelectOption(optionIndex));
//                    }
//                }
//            }
//        }

//        if (nextFlagButton != null)
//        {
//            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
//            if (nextFlagToggle != null)
//            {
//                nextFlagToggle.onValueChanged.RemoveAllListeners();
//                nextFlagToggle.onValueChanged.AddListener((value) => {
//                    if (value) OnNextFlagClicked();
//                });
//            }

//            Button nextFlagBtn = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtn != null)
//            {
//                nextFlagBtn.onClick.RemoveAllListeners();
//                nextFlagBtn.onClick.AddListener(OnNextFlagClicked);
//            }
//        }

//        buttonEventsRegistered = true;
//    }

//    public void OnStartButtonClicked()
//    {
//        if (agentIsBusy) return;

//        if (welcomePanel != null)
//            welcomePanel.SetActive(false);

//        inWelcomeScreen = false;

//        if (experimentController != null)
//        {
//            experimentController.StartExperiment();
//        }

//        InitializePanels();
//    }

//    private void HideGamePanels()
//    {
//        foreach (GameObject panel in contentPanels)
//        {
//            if (panel != null)
//                panel.SetActive(false);
//        }
//        if (nextButton != null) nextButton.SetActive(false);
//        if (nextFlagButton != null) nextFlagButton.SetActive(false);
//        if (optionsPanel != null) optionsPanel.SetActive(false);
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
//    }

//    public void ShowFinalSummary()
//    {
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//        {
//            finalSummaryPanel.SetActive(true);
//            UpdateInteractiveElements();

//            if (experimentController != null)
//            {
//                experimentController.OnEnterFinalSummary();
//            }
//        }
//    }

//    public void InitializePanels()
//    {
//        if (dataFlagManager == null || dataFlagManager.quizFlags.Count == 0)
//        {
//            return;
//        }

//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            currentDataFlagIndex = 0;
//        }

//        LoadNextFlagData(currentDataFlagIndex);
//        ShowCurrentContent();
//    }

//    private void LoadNextFlagData(int flagIndex)
//    {
//        if (flagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            return;
//        }

//        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];

//        int flagColorCount = dflag.colors.Count;

//        for (int i = 0; i < colorsUI.Count; i++)
//        {
//            if (i < flagColorCount && i < dflag.colors.Count)
//            {
//                colorsUI[i].gameObject.SetActive(true);
//                colorsUI[i].color = new Color(dflag.colors[i].r, dflag.colors[i].g, dflag.colors[i].b, 1f);
//            }
//            else
//            {
//                colorsUI[i].gameObject.SetActive(false);
//            }
//        }

//        if (flagPatternUI != null) flagPatternUI.sprite = dflag.flagPattern;
//        if (flagDetailsUI != null) flagDetailsUI.sprite = dflag.flagDetails;

//        if (patternDescriptionText != null) patternDescriptionText.text = dflag.patternDescription;
//        if (detailsDescriptionText != null) detailsDescriptionText.text = dflag.detailsDescription;
//        if (factDescriptionText != null) factDescriptionText.text = dflag.factDescription;

//        if (optionsUI.Count >= 4 && dflag.options.Length >= 4)
//        {
//            optionsUI[0].text = dflag.options[0];
//            optionsUI[1].text = dflag.options[1];
//            optionsUI[2].text = dflag.options[2];
//            optionsUI[3].text = dflag.options[3];
//        }
//    }

//    private void ShowCurrentContent()
//    {
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        currentClueIndex = Mathf.Clamp(currentClueIndex, 0, contentPanels.Length - 1);

//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(true);
//        }

//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        agentHasResponded = false;
//        UpdateInteractiveElements();
//    }

//    public void TriggerAgent()
//    {
//        if (agentHasResponded || inWelcomeScreen) return;

//        if (experimentController != null)
//        {
//            experimentController.RecordCluePrompt(totalCluesProvided + 1);
//        }

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;

//            if (!agentHasResponded)
//            {
//                string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//                llmComponent.TextToLLM(message);
//            }

//            agentIsBusy = true;
//            UpdateInteractiveElements();
//        }
//    }

//    private void UpdateInteractiveElements()
//    {
//        if (nextButton != null)
//        {
//            bool shouldBeActive = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
//                                  currentClueIndex < contentPanels.Length - 1;

//            nextButton.SetActive(shouldBeActive);

//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = shouldBeActive;
//            }

//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.interactable = shouldBeActive;
//            }
//        }

//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(shouldOptionsBeVisible);
//        }

//        if (optionButtons != null)
//        {
//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = shouldOptionsBeVisible;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = shouldOptionsBeVisible;
//                    }
//                }
//            }
//        }

//        if (nextFlagButton != null)
//        {
//            bool isCurrentlyActive = nextFlagButton.activeSelf;
//            nextFlagButton.SetActive(isCurrentlyActive);

//            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtnComponent != null)
//            {
//                nextFlagBtnComponent.interactable = !agentIsBusy;
//            }

//            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
//            if (nextFlagToggle != null)
//            {
//                nextFlagToggle.interactable = !agentIsBusy;
//            }
//        }

//        if (startButton != null)
//        {
//            startButton.interactable = !agentIsBusy;
//        }

//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.interactable = !agentIsBusy;
//        }
//    }

//    public void OnAgentFinishedSpeaking()
//    {
//        if (experimentController != null)
//        {
//            experimentController.RecordClueResponse(totalCluesProvided, Time.time);
//        }

//        agentHasResponded = true;
//        agentIsBusy = false;

//        if (inWelcomeScreen) return;

//        UpdateInteractiveElements();

//        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
//        {
//            optionsPanel.SetActive(true);

//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = true;
//                    }
//                }
//            }
//        }

//        Invoke("ForceUpdateElements", 0.2f);
//    }

//    private void ForceUpdateElements()
//    {
//        agentHasResponded = true;
//        agentIsBusy = false;

//        UpdateInteractiveElements();

//        if (nextButton != null && currentClueIndex < contentPanels.Length - 1)
//        {
//            nextButton.SetActive(true);

//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = true;
//            }

//            Button nextBtn = nextButton.GetComponentInChildren<Button>();
//            if (nextBtn != null)
//            {
//                nextBtn.interactable = true;
//            }
//        }

//        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
//        {
//            optionsPanel.SetActive(true);

//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    Toggle toggle = option.GetComponentInChildren<Toggle>();
//                    if (toggle != null)
//                    {
//                        toggle.interactable = true;
//                    }

//                    Button btn = option.GetComponentInChildren<Button>();
//                    if (btn != null)
//                    {
//                        btn.interactable = true;
//                    }
//                }
//            }
//        }
//    }

//    public void OnNextClicked()
//    {
//        if (!agentHasResponded || agentIsBusy || inWelcomeScreen)
//        {
//            return;
//        }

//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        ShowCurrentContent();
//    }

//    public void SelectOption(int clickedOption)
//    {
//        if (correctFeedbackPanel != null && correctFeedbackPanel.activeSelf)
//        {
//            return;
//        }

//        if (incorrectFeedbackPanel != null && incorrectFeedbackPanel.activeSelf)
//        {
//            return;
//        }

//        if (agentIsBusy) return;

//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        if (optionButtons != null)
//        {
//            foreach (GameObject option in optionButtons)
//            {
//                if (option != null)
//                {
//                    option.SetActive(false);
//                }
//            }
//        }

//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(false);
//        }

//        bool wasItCorrectGuess = false;

//        if (currentDataFlagIndex < dataFlagManager.quizFlags.Count)
//        {
//            wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
//        }

//        if (experimentController != null)
//        {
//            experimentController.RecordAnswer(clickedOption, wasItCorrectGuess);
//        }

//        if (wasItCorrectGuess)
//        {
//            if (correctFeedbackPanel != null)
//                correctFeedbackPanel.SetActive(true);

//            if (incorrectFeedbackPanel != null)
//                incorrectFeedbackPanel.SetActive(false);

//            correctAnswers++;
//        }
//        else
//        {
//            if (correctFeedbackPanel != null)
//                correctFeedbackPanel.SetActive(false);

//            if (incorrectFeedbackPanel != null)
//                incorrectFeedbackPanel.SetActive(true);
//        }

//        if (nextFlagButton != null)
//        {
//            nextFlagButton.SetActive(true);
//        }

//        UpdateInteractiveElements();
//    }

//    public void OnNextFlagClicked()
//    {
//        if (agentIsBusy) return;

//        // Complete current trial (one trial per flag)
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentTrial();
//        }

//        // Hide feedback panels
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
//        if (nextFlagButton != null) nextFlagButton.SetActive(false);

//        // Increment flag index
//        currentDataFlagIndex++;
//        totalFlagsCompleted++;

//        // Check if we've completed all flags
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            // Complete the session and show final summary
//            if (experimentController != null)
//            {
//                experimentController.CompleteSession();
//            }

//            ShowFinalSummary();
//            return;
//        }

//        // Reset for next flag
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        agentHasResponded = false;

//        // Start new trial for next flag
//        if (experimentController != null)
//        {
//            experimentController.StartNextTrial();
//        }

//        // Load next flag
//        InitializePanels();
//    }

//    public void SetAgentBusyState(bool isBusy)
//    {
//        if (agentIsBusy != isBusy)
//        {
//            agentIsBusy = isBusy;
//            UpdateInteractiveElements();
//        }
//    }

//    public void ForceNextPanel()
//    {
//        if (inWelcomeScreen) return;

//        agentHasResponded = true;
//        OnNextClicked();
//    }

//    public void OnFinalInteractionButtonClicked()
//    {
//        if (agentIsBusy) return;

//        // End all trials and session
//        if (experimentController != null)
//        {
//            experimentController.EndExperiment();
//        }

//        // Get next scene name
//        if (ParticipantSessionConfig.instance != null)
//        {
//            string nextScene = nextSceneName;
//            if (string.IsNullOrEmpty(nextScene))
//            {
//                nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
//            }

//            if (!string.IsNullOrEmpty(nextScene))
//            {
//                PlayerPrefs.SetString("NextSceneToLoad", nextScene);
//                PlayerPrefs.Save();

//                // Use a simple delay before loading
//                Invoke("LoadNextSceneDirectly", 1.5f);
//            }
//        }
//    }

//    private void LoadNextSceneDirectly()
//    {
//        string sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "");
//        if (!string.IsNullOrEmpty(sceneToLoad))
//        {
//            SceneManager.LoadScene(sceneToLoad);
//        }
//    }

//    private void SetupColorBoxes()
//    {
//        if (colorsUI.Count == 0)
//        {
//            GameObject[] boxes = {
//                GameObject.Find("Box1"),
//                GameObject.Find("Box2"),
//                GameObject.Find("Box3"),
//                GameObject.Find("Box4")
//            };

//            foreach (var box in boxes)
//            {
//                if (box != null)
//                {
//                    Image img = box.GetComponent<Image>();
//                    if (img != null)
//                    {
//                        colorsUI.Add(img);
//                    }
//                }
//            }
//        }
//    }

//    private void OnDestroy()
//    {
//        if (updateCoroutine != null)
//        {
//            StopCoroutine(updateCoroutine);
//            updateCoroutine = null;
//        }
//    }
//}

//#if UNITY_EDITOR
//[CustomEditor(typeof(FlagQuizManager))]
//public class FlagQuizManagerEditor : Editor
//{
//    public override void OnInspectorGUI()
//    {
//        base.OnInspectorGUI();

//        var myScript = target as FlagQuizManager;

//        GUILayout.Space(10);
//        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

//        if (GUILayout.Button("Start Experiment"))
//        {
//            myScript.OnStartButtonClicked();
//        }

//        if (GUILayout.Button("Next Clue"))
//        {
//            myScript.OnNextClicked();
//        }

//        if (myScript.currentClueIndex >= 3)
//        {
//            if (GUILayout.Button("Next Flag"))
//            {
//                myScript.OnNextFlagClicked();
//            }
//        }

//        if (GUILayout.Button("Finish Experiment"))
//        {
//            myScript.OnFinalInteractionButtonClicked();
//        }

//        if (GUILayout.Button("Force UI Update"))
//        {
//            if (myScript.GetType().GetMethod("ForceUpdateElements",
//                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null)
//            {
//                myScript.GetType().GetMethod("ForceUpdateElements",
//                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(myScript, null);
//            }
//        }
//    }
//}
//#endif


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

    //public void OnFinalInteractionButtonClicked()
    //{
    //    if (agentIsBusy) return;

    //    // End all trials and session
    //    if (experimentController != null)
    //    {
    //        experimentController.EndExperiment();
    //    }

    //    // Get next scene name
    //    if (ParticipantSessionConfig.instance != null)
    //    {
    //        string nextScene = nextSceneName;
    //        if (string.IsNullOrEmpty(nextScene))
    //        {
    //            nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
    //        }

    //        if (!string.IsNullOrEmpty(nextScene))
    //        {
    //            PlayerPrefs.SetString("NextSceneToLoad", nextScene);
    //            PlayerPrefs.Save();

    //            // Use a simple delay before loading
    //            Invoke("LoadNextSceneDirectly", 1.5f);
    //        }
    //    }
    //}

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
//Working Script without Randomization

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;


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
//    public List<Image> colorsUI;
//    public Image flagPatternUI;
//    public Image flagDetailsUI;
//    public TMP_Text patternDescriptionText;
//    public TMP_Text detailsDescriptionText;
//    public TMP_Text factDescriptionText;
//    public List<TMP_Text> optionsUI;

//    [Header("UXF Integration")]
//    public ExperimentController experimentController;

//    public int currentClueIndex = 0;
//    public bool agentHasResponded = false;
//    public int totalCluesProvided = 0;
//    private bool agentIsBusy = false;
//    private bool inWelcomeScreen = true;
//    private int correctAnswers = 0;  // Track correct answers
//    private const int MaxFlags = 3;  // Maximum flags per interaction mode

//    private void Start()
//    {
//        // Show welcome panel first
//        welcomePanel.SetActive(true);
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        inWelcomeScreen = true;

//        // Set up the start button
//        if (startButton != null)
//        {
//            startButton.onClick.RemoveAllListeners();
//            startButton.onClick.AddListener(OnStartButtonClicked);
//            //finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
//        }

//        // Set up final next interaction button
//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.onClick.RemoveAllListeners();
//            //finalNextInteractionButton.onClick.AddListener(GoToNextScene);
//            finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
//        }
//        nextSceneName = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
//        Debug.Log("Next scene name: " + nextSceneName);

//        // Initial update of UI interactive states
//        UpdateInteractiveElements();


//        StartCoroutine(PeriodicDataSave());
//    }


//    //UXF
//    public void OnStartButtonClicked()
//    {
//        // Only allow starting if agent is not busy
//        if (agentIsBusy)
//            return;

//        welcomePanel.SetActive(false);
//        inWelcomeScreen = false;

//        // Start the UXF experiment
//        if (experimentController != null)
//        {
//            experimentController.StartExperiment();
//        }

//        InitializePanels();
//    }

//    //private void GoToNextScene()
//    //{
//    //    // Only allow proceeding if agent is not busy
//    //    if (agentIsBusy)
//    //        return;

//    //    Debug.Log("GoToNextScene called, loading: " + nextSceneName);
//    //    if (!string.IsNullOrEmpty(nextSceneName))
//    //    {
//    //        SceneManager.LoadScene(nextSceneName);
//    //    }
//    //    else
//    //    {
//    //        Debug.LogWarning("Next scene name not set!");
//    //    }
//    //}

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
//        }
//    }

//    public void InitializePanels()
//    {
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
//        colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
//        colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
//        colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);
//        flagPatternUI.sprite = dflag.flagPattern;
//        flagDetailsUI.sprite = dflag.flagDetails;
//        patternDescriptionText.text = dflag.patternDescription;
//        detailsDescriptionText.text = dflag.detailsDescription;
//        factDescriptionText.text = dflag.factDescription;

//        optionsUI[0].text = dflag.options[0];
//        optionsUI[1].text = dflag.options[1];
//        optionsUI[2].text = dflag.options[2];
//        optionsUI[3].text = dflag.options[3];
//    }

//    private void ShowCurrentContent()
//    {
//        // First hide everything
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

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


//    //UXF
//    public void TriggerAgent()
//    {
//        if (agentHasResponded || inWelcomeScreen) return;

//        // Record prompt time in UXF
//        if (experimentController != null)
//        {
//            experimentController.RecordCluePrompt(totalCluesProvided + 1);
//        }

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;
//            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//            llmComponent.TextToLLM(message);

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
//        // Handle Next button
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
//        }

//        // Handle options panel and buttons
//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

//        // Control visibility of the entire options panel
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(shouldOptionsBeVisible);
//        }

//        // Control interactability of option buttons
//        foreach (GameObject option in optionButtons)
//        {
//            Toggle toggle = option.GetComponent<Toggle>();
//            if (toggle != null)
//            {
//                toggle.interactable = shouldOptionsBeVisible;
//            }
//        }

//        // Handle Next Flag button
//        if (nextFlagButton != null)
//        {
//            nextFlagButton.SetActive(nextFlagButton.activeSelf); // Keep current active state

//            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtnComponent != null)
//            {
//                nextFlagBtnComponent.interactable = !agentIsBusy;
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


//    //UXF
//    public void OnAgentFinishedSpeaking()
//    {
//        // Record response time in UXF
//        if (experimentController != null)
//        {
//            experimentController.RecordClueResponse(totalCluesProvided, Time.time);
//        }

//        Debug.Log("Agent finished speaking");
//        agentHasResponded = true;
//        agentIsBusy = false;  // Clear the busy flag

//        // Don't continue if we're in welcome screen
//        if (inWelcomeScreen) return;

//        // Update UI interactive states - this will now show the options panel if appropriate
//        UpdateInteractiveElements();
//    }

//    public void OnNextClicked()
//    {
//        if (!agentHasResponded || agentIsBusy || inWelcomeScreen) return;

//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        ShowCurrentContent();
//    }

//    public void SelectOption(int clickedOption)
//    {

//        // Record the selection in UXF
//        if (experimentController != null)
//        {
//            bool isCorrect = (clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption);
//            experimentController.RecordAnswer(clickedOption, isCorrect);
//        }

//        // Only allow selection if agent is not busy
//        if (agentIsBusy)
//            return;

//        Debug.Log("User chose the option " + clickedOption);

//        // Hide options panel
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        // Hide the current content panel
//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(false);
//        }

//        bool wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
//        if (wasItCorrectGuess)
//        {
//            correctFeedbackPanel.SetActive(true);
//            incorrectFeedbackPanel.SetActive(false);
//            correctAnswers++; // Track correct answers
//        }
//        else
//        {
//            correctFeedbackPanel.SetActive(false);
//            incorrectFeedbackPanel.SetActive(true);
//        }

//        // Show next flag button
//        if (nextFlagButton != null)
//        {
//            nextFlagButton.SetActive(true);
//        }

//        // Update interactive states
//        UpdateInteractiveElements();
//    }


//    //Completing UXF Trials
//    public void OnNextFlagClicked()
//    {
//        // Complete the current trial in UXF
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentTrial();
//        }

//        // Only allow proceeding if agent is not busy
//        if (agentIsBusy)
//            return;

//        // Hide feedback panels
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

//        // Increment flag index
//        currentDataFlagIndex++;

//        // Check if we've gone through all flags or reached the maximum of 3
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count || currentDataFlagIndex >= MaxFlags)
//        {
//            // If we've gone through all flags or reached the limit, show final summary
//            ShowFinalSummary();
//            return;
//        }

//        // Otherwise load next flag
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        InitializePanels();
//    }

//    public void SetAgentBusyState(bool isBusy)
//    {
//        // Only take action if the state is changing
//        if (agentIsBusy != isBusy)
//        {
//            agentIsBusy = isBusy;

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



//    //UXF Session
//    // Periodic save coroutine
//    private IEnumerator PeriodicDataSave()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(30f); // Save every 30 seconds

//            if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
//            {
//                Debug.Log("Attempting periodic save");

//                try
//                {
//                    // Store current state
//                    int currentClueIndex = this.currentClueIndex;
//                    int totalCluesProvided = this.totalCluesProvided;
//                    bool agentHasResponded = this.agentHasResponded;
//                    int currentFlagIndex = this.currentDataFlagIndex;

//                    // Create a backup of trial data
//                    Dictionary<string, object> savedResults = new Dictionary<string, object>();
//                    foreach (var key in UXF.Session.instance.CurrentTrial.result.Keys)
//                    {
//                        savedResults[key] = UXF.Session.instance.CurrentTrial.result[key];
//                    }

//                    // End current trial and begin new one
//                    UXF.Session.instance.CurrentTrial.End();
//                    UXF.Session.instance.BeginNextTrial();

//                    // Restore state and trial data
//                    this.currentClueIndex = currentClueIndex;
//                    this.totalCluesProvided = totalCluesProvided;
//                    this.agentHasResponded = agentHasResponded;
//                    this.currentDataFlagIndex = currentFlagIndex;

//                    // Restore saved results to new trial
//                    foreach (var pair in savedResults)
//                    {
//                        UXF.Session.instance.CurrentTrial.result[pair.Key] = pair.Value;
//                    }

//                    Debug.Log("Periodic save completed successfully");
//                }
//                catch (System.Exception e)
//                {
//                    Debug.LogWarning("Periodic save failed: " + e.Message);
//                }
//            }

//            yield return null;
//        }
//    }

//    //Final Data Saving
//    public void OnFinalInteractionButtonClicked()
//    {
//        // Only allow proceeding if agent is not busy
//        if (agentIsBusy)
//            return;

//        // Complete trial if not already ended
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentTrial();
//        }

//        // End session properly
//        if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
//        {
//            Debug.Log("Ending UXF session and saving data...");
//            UXF.Session.instance.End();
//        }

//        // Wait before proceeding to next scene
//        StartCoroutine(LoadNextSceneAfterDelay());
//    }

//    private IEnumerator LoadNextSceneAfterDelay()
//    {
//        // Wait longer on Quest to ensure data is flushed to storage
//        Debug.Log("Waiting before loading next scene...");
//        yield return new WaitForSeconds(1.5f);

//        Debug.Log("Loading next scene: " + nextSceneName);
//        if (!string.IsNullOrEmpty(nextSceneName))
//        {
//            SceneManager.LoadScene(nextSceneName);
//        }
//        else
//        {
//            Debug.LogWarning("Next scene name not set!");
//        }
//    }



//}


//#if UNITY_EDITOR

//[CustomEditor(typeof(FlagQuizManager))]
//public class FlagQuizManagerEditor : Editor
//{
//    public override void OnInspectorGUI()
//    {
//        // Draw default inspector after button...
//        base.OnInspectorGUI();

//        var myScript = target as FlagQuizManager;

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
//    }
//}

//#endif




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
//    public List<Image> colorsUI;
//    public Image flagPatternUI;
//    public Image flagDetailsUI;
//    public TMP_Text patternDescriptionText;
//    public TMP_Text detailsDescriptionText;
//    public TMP_Text factDescriptionText;
//    public List<TMP_Text> optionsUI;

//    [Header("UXF Integration")]
//    public ExperimentController experimentController;

//    public int currentClueIndex = 0;
//    public bool agentHasResponded = false;
//    public int totalCluesProvided = 0;
//    private bool agentIsBusy = false;
//    private bool inWelcomeScreen = true;
//    private int correctAnswers = 0;  // Track correct answers
//    private const int MaxFlags = 3;  // Maximum flags per interaction mode
//    private bool buttonEventsRegistered = false;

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

//    private void Start()
//    {

//        // Direct connection to speech events - critical for button visibility
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null && llmComponent.ttsOpenAI != null)
//        {
//            // Clean up any existing connection first
//            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//            // Add our direct connection
//            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//        }

//        Debug.Log("FlagQuizManager Start called");

//        // Auto-assign ExperimentController if needed
//        if (experimentController == null)
//        {
//            experimentController = FindObjectOfType<ExperimentController>();
//            Debug.Log("Auto-assigned ExperimentController: " + (experimentController != null));
//        }

//        // Show welcome panel first
//        if (welcomePanel != null)
//            welcomePanel.SetActive(true);

//        HideGamePanels();

//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

//        inWelcomeScreen = true;

//        // Set up button events
//        SetupButtonEvents();

//        // Get next scene name from ParticipantSessionConfig if available
//        // Just get the next scene name
//        if (ParticipantSessionConfig.instance != null)
//        {
//            // This is just informational - we'll get the actual next scene when needed
//            string nextInSequence = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
//            Debug.Log("Next scene in sequence: " + nextInSequence);
//        }
//        else
//        {
//            Debug.LogWarning("ParticipantSessionConfig.instance is null - scene transitions may not work correctly");
//        }

//        // Initial update of UI interactive states
//        UpdateInteractiveElements();
//        StartCoroutine(PeriodicDataSave());
//    }

//    // Added method to expose agent busy state
//    public bool GetAgentBusyState()
//    {
//        return agentIsBusy;
//    }

//    private void SetupButtonEvents()
//    {
//        if (buttonEventsRegistered) return;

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
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.onValueChanged.RemoveAllListeners();
//                nextToggle.onValueChanged.AddListener((value) => {
//                    if (value) OnNextClicked();
//                });
//                Debug.Log("Next button toggle event registered");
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
//                    Toggle optionToggle = optionButtons[i].GetComponent<Toggle>();
//                    if (optionToggle != null)
//                    {
//                        optionToggle.onValueChanged.RemoveAllListeners();
//                        optionToggle.onValueChanged.AddListener((value) => {
//                            if (value) SelectOption(optionIndex);
//                        });
//                    }

//                    Button optionButton = optionButtons[i].GetComponent<Button>();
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

//        // Start the UXF experiment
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
//        }
//    }

//    public void InitializePanels()
//    {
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

//        colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
//        colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
//        colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);

//        flagPatternUI.sprite = dflag.flagPattern;
//        flagDetailsUI.sprite = dflag.flagDetails;

//        patternDescriptionText.text = dflag.patternDescription;
//        detailsDescriptionText.text = dflag.detailsDescription;
//        factDescriptionText.text = dflag.factDescription;

//        optionsUI[0].text = dflag.options[0];
//        optionsUI[1].text = dflag.options[1];
//        optionsUI[2].text = dflag.options[2];
//        optionsUI[3].text = dflag.options[3];
//    }

//    private void ShowCurrentContent()
//    {
//        // First hide everything
//        HideGamePanels();
//        if (finalSummaryPanel != null)
//            finalSummaryPanel.SetActive(false);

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

//        // Record prompt time in UXF
//        if (experimentController != null)
//        {
//            experimentController.RecordCluePrompt(totalCluesProvided + 1);
//        }

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;
//            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//            llmComponent.TextToLLM(message);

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
//        // Log current state for debugging
//        Debug.Log($"UpdateInteractiveElements - clueIndex: {currentClueIndex}, " +
//                  $"inWelcome: {inWelcomeScreen}, agentResponded: {agentHasResponded}, " +
//                  $"agentBusy: {agentIsBusy}");

//        // Handle Next button
//        if (nextButton != null)
//        {
//            bool shouldBeActive = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
//                                  currentClueIndex < contentPanels.Length - 1;

//            nextButton.SetActive(shouldBeActive);
//            Debug.Log($"Next button visibility set to: {shouldBeActive}");

//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = shouldBeActive;
//            }
//        }

//        // Handle options panel and buttons
//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

//        // Control visibility of the entire options panel
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(shouldOptionsBeVisible);
//            Debug.Log($"Options panel visibility set to: {shouldOptionsBeVisible}");
//        }

//        // Control interactability of option buttons
//        foreach (GameObject option in optionButtons)
//        {
//            Toggle toggle = option.GetComponent<Toggle>();
//            if (toggle != null)
//            {
//                toggle.interactable = shouldOptionsBeVisible;
//            }
//        }

//        // Handle Next Flag button
//        if (nextFlagButton != null)
//        {
//            nextFlagButton.SetActive(nextFlagButton.activeSelf); // Keep current active state

//            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
//            if (nextFlagBtnComponent != null)
//            {
//                nextFlagBtnComponent.interactable = !agentIsBusy;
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
//        // Record response time in UXF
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
//                Toggle toggle = option.GetComponent<Toggle>();
//                if (toggle != null)
//                {
//                    toggle.interactable = true;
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
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = true;
//            }
//        }

//        // Explicitly force visibility of options if on last clue
//        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
//        {
//            optionsPanel.SetActive(true);

//            foreach (GameObject option in optionButtons)
//            {
//                Toggle toggle = option.GetComponent<Toggle>();
//                if (toggle != null)
//                {
//                    toggle.interactable = true;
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

//        // Record the selection in UXF
//        if (experimentController != null)
//        {
//            bool isCorrect = (clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption);
//            experimentController.RecordAnswer(clickedOption, isCorrect);
//        }

//        // Only allow selection if agent is not busy
//        if (agentIsBusy)
//            return;

//        Debug.Log("User chose the option " + clickedOption);

//        // Hide options panel
//        if (optionsPanel != null)
//        {
//            optionsPanel.SetActive(false);
//        }

//        // Hide the current content panel
//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(false);
//        }

//        bool wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
//        if (wasItCorrectGuess)
//        {
//            correctFeedbackPanel.SetActive(true);
//            incorrectFeedbackPanel.SetActive(false);
//            correctAnswers++; // Track correct answers
//        }
//        else
//        {
//            correctFeedbackPanel.SetActive(false);
//            incorrectFeedbackPanel.SetActive(true);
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

//        // Complete the current trial in UXF
//        if (experimentController != null)
//        {
//            experimentController.CompleteCurrentTrial();
//        }

//        // Only allow proceeding if agent is not busy
//        if (agentIsBusy)
//            return;

//        // Hide feedback panels
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

//        // Increment flag index
//        currentDataFlagIndex++;

//        // Check if we've gone through all flags or reached the maximum of 3
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count || currentDataFlagIndex >= MaxFlags)
//        {
//            // If we've gone through all flags or reached the limit, show final summary
//            ShowFinalSummary();
//            return;
//        }

//        // Otherwise load next flag
//        currentClueIndex = 0;
//        totalCluesProvided = 0;
//        InitializePanels();
//    }

//    public void SetAgentBusyState(bool isBusy)
//    {
//        // Only take action if the state is changing
//        if (agentIsBusy != isBusy)
//        {
//            agentIsBusy = isBusy;
//            Debug.Log("Agent busy state changed to: " + isBusy);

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
//                Debug.Log("Attempting periodic save");

//                try
//                {
//                    // Store current state
//                    int currentClueIndex = this.currentClueIndex;
//                    int totalCluesProvided = this.totalCluesProvided;
//                    bool agentHasResponded = this.agentHasResponded;
//                    int currentFlagIndex = this.currentDataFlagIndex;

//                    // Create a backup of trial data
//                    Dictionary<string, object> savedResults = new Dictionary<string, object>();
//                    foreach (var key in UXF.Session.instance.CurrentTrial.result.Keys)
//                    {
//                        savedResults[key] = UXF.Session.instance.CurrentTrial.result[key];
//                    }

//                    // End current trial and begin new one
//                    UXF.Session.instance.CurrentTrial.End();
//                    UXF.Session.instance.BeginNextTrial();

//                    // Restore state and trial data
//                    this.currentClueIndex = currentClueIndex;
//                    this.totalCluesProvided = totalCluesProvided;
//                    this.agentHasResponded = agentHasResponded;
//                    this.currentDataFlagIndex = currentFlagIndex;

//                    // Restore saved results to new trial
//                    foreach (var pair in savedResults)
//                    {
//                        UXF.Session.instance.CurrentTrial.result[pair.Key] = pair.Value;
//                    }

//                    Debug.Log("Periodic save completed successfully");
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
//            string nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();

//            if (!string.IsNullOrEmpty(nextScene))
//            {
//                // Store scene name for delayed loading
//                PlayerPrefs.SetString("NextSceneToLoad", nextScene);
//                PlayerPrefs.Save();

//                // Use direct method call for reliability
//                Invoke("LoadNextSceneDirectly", 1.5f);
//            }
//        }
//    }

//    // Add this new method for direct scene loading
//    private void LoadNextSceneDirectly()
//    {
//        string sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "");
//        if (!string.IsNullOrEmpty(sceneToLoad))
//        {
//            SceneManager.LoadScene(sceneToLoad);
//        }
//    }

//    // New method to load specific scene
//    private IEnumerator LoadSpecificSceneAfterDelay(string sceneName)
//    {
//        // Wait longer on Quest to ensure data is flushed to storage
//        Debug.Log("Waiting before loading scene: " + sceneName);
//        yield return new WaitForSeconds(1.5f);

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
//}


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
    [SerializeField] private string nextSceneName; // Will be overridden by ParticipantSessionConfig

    [Header("Options")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject[] optionButtons;

    [Header("Feedback")]
    [SerializeField] private GameObject correctFeedbackPanel;
    [SerializeField] private GameObject incorrectFeedbackPanel;

    [Header("Dynamic UI from DataFlag")]
    public DataFlagManager dataFlagManager;
    public int currentDataFlagIndex = 0;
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
    private int correctAnswers = 0;  // Track correct answers
    private const int MaxFlags = 3;  // Maximum flags per interaction mode
    private bool buttonEventsRegistered = false;
    private bool forceEventReconnect = true; // Force reconnect events on scene load
    private Coroutine updateCoroutine;

    // Backup of current trial results for periodic saving
    private Dictionary<string, object> backupResults = new Dictionary<string, object>();

    private void Awake()
    {
        // Fix multiple EventSystems if present
        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystems.Length > 1)
        {
            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");
            for (int i = 1; i < eventSystems.Length; i++)
            {
                eventSystems[i].enabled = false;
            }
        }
    }

    private void Start()
    {
        Debug.Log("FlagQuizManager Start called");

        // Auto-assign ExperimentController if needed
        if (experimentController == null)
        {
            experimentController = FindObjectOfType<ExperimentController>();
            Debug.Log("Auto-assigned ExperimentController: " + (experimentController != null));
        }

        // Direct connection to speech events - critical for button visibility
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            // Clean up any existing connection first to avoid duplicates
            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
            // Add our direct connection
            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
            Debug.Log("Connected to TTS speech completion event");
        }

        // Show welcome panel first
        if (welcomePanel != null)
            welcomePanel.SetActive(true);

        HideGamePanels();

        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

        inWelcomeScreen = true;

        // Set up button events
        SetupButtonEvents();

        // Get next scene name from ParticipantSessionConfig if available
        if (ParticipantSessionConfig.instance != null)
        {
            // This is just informational - we'll get the actual next scene when needed
            string nextInSequence = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
            nextSceneName = nextInSequence; // Store this for later use
            Debug.Log("Next scene in sequence: " + nextInSequence);
        }
        else
        {
            Debug.LogWarning("ParticipantSessionConfig.instance is null - scene transitions may not work correctly");
        }

        // Initial update of UI interactive states
        UpdateInteractiveElements();

        // Start periodic data save
        StartCoroutine(PeriodicDataSave());

        // Start periodic UI update to ensure buttons appear correctly
        updateCoroutine = StartCoroutine(PeriodicUIUpdate());
    }

    private IEnumerator PeriodicUIUpdate()
    {
        while (true)
        {
            // Wait a bit before checking
            yield return new WaitForSeconds(0.5f);

            // Check for key UI states that might be incorrect
            bool shouldShowNext = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
                                 currentClueIndex < contentPanels.Length - 1;

            bool shouldShowOptions = currentClueIndex == contentPanels.Length - 1 &&
                                    agentHasResponded && !agentIsBusy;

            // Verify next button visibility
            if (nextButton != null && shouldShowNext && !nextButton.activeSelf)
            {
                if (debugMode) Debug.Log("Periodic update: Forcing next button to show");
                nextButton.SetActive(true);

                Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
                if (nextToggle != null)
                {
                    nextToggle.interactable = true;
                }
            }

            // Verify options panel visibility
            if (optionsPanel != null && shouldShowOptions && !optionsPanel.activeSelf)
            {
                if (debugMode) Debug.Log("Periodic update: Forcing options panel to show");
                optionsPanel.SetActive(true);

                // Also make sure option buttons are interactable
                foreach (GameObject option in optionButtons)
                {
                    Toggle toggle = option.GetComponent<Toggle>();
                    if (toggle != null)
                    {
                        toggle.interactable = true;
                    }
                }
            }
        }
    }

    // Added method to expose agent busy state
    public bool GetAgentBusyState()
    {
        return agentIsBusy;
    }

    private void SetupButtonEvents()
    {
        if (!forceEventReconnect && buttonEventsRegistered) return;

        // Set up the start button
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(OnStartButtonClicked);
            Debug.Log("Start button event registered");
        }

        // Set up final next interaction button
        if (finalNextInteractionButton != null)
        {
            finalNextInteractionButton.onClick.RemoveAllListeners();
            finalNextInteractionButton.onClick.AddListener(OnFinalInteractionButtonClicked);
            Debug.Log("Final next interaction button event registered");
        }

        // Handle any Toggle in nextButton
        if (nextButton != null)
        {
            // Try Toggle first
            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.onValueChanged.RemoveAllListeners();
                nextToggle.onValueChanged.AddListener((value) => {
                    if (value) OnNextClicked();
                });
                Debug.Log("Next button toggle event registered");
            }

            // Additionally try Button
            Button nextBtn = nextButton.GetComponentInChildren<Button>();
            if (nextBtn != null)
            {
                nextBtn.onClick.RemoveAllListeners();
                nextBtn.onClick.AddListener(OnNextClicked);
                Debug.Log("Next button click event registered");
            }
        }

        // Handle option buttons
        if (optionButtons != null)
        {
            for (int i = 0; i < optionButtons.Length; i++)
            {
                int optionIndex = i; // Capture for lambda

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

        // Handle next flag button
        if (nextFlagButton != null)
        {
            // Try for toggle
            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
            if (nextFlagToggle != null)
            {
                nextFlagToggle.onValueChanged.RemoveAllListeners();
                nextFlagToggle.onValueChanged.AddListener((value) => {
                    if (value) OnNextFlagClicked();
                });
            }

            // Also check for button
            Button nextFlagBtn = nextFlagButton.GetComponentInChildren<Button>();
            if (nextFlagBtn != null)
            {
                nextFlagBtn.onClick.RemoveAllListeners();
                nextFlagBtn.onClick.AddListener(OnNextFlagClicked);
            }
        }

        buttonEventsRegistered = true;
    }

    public void OnStartButtonClicked()
    {
        // Only allow starting if agent is not busy
        if (agentIsBusy)
            return;

        Debug.Log("Start button clicked");

        if (welcomePanel != null)
            welcomePanel.SetActive(false);

        inWelcomeScreen = false;

        // Start the UXF experiment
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
            // Ensure the final button state is correct
            UpdateInteractiveElements();

            // Notify experiment controller we're in summary
            if (experimentController != null)
            {
                experimentController.OnEnterFinalSummary();
            }
        }
    }

    public void InitializePanels()
    {
        // Verify we have flag data
        if (dataFlagManager == null || dataFlagManager.quizFlags.Count == 0)
        {
            Debug.LogError("No data flags available!");
            return;
        }

        // Verify we're not out of bounds
        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
        {
            Debug.LogWarning("Flag index out of bounds, resetting to 0");
            currentDataFlagIndex = 0;
        }

        LoadNextFlagData(currentDataFlagIndex);
        ShowCurrentContent();
    }

    private void LoadNextFlagData(int flagIndex)
    {
        if (flagIndex >= dataFlagManager.quizFlags.Count)
        {
            Debug.LogWarning("Flag index out of bounds: " + flagIndex);
            return;
        }

        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];

        // Check color array bounds
        if (colorsUI.Count >= 3 && dflag.colors.Count >= 3)
        {
            colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
            colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
            colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);
        }
        else
        {
            Debug.LogWarning("Color array size mismatch: UI=" + colorsUI.Count + ", Data=" + dflag.colors.Count);
        }

        // Apply sprites
        if (flagPatternUI != null) flagPatternUI.sprite = dflag.flagPattern;
        if (flagDetailsUI != null) flagDetailsUI.sprite = dflag.flagDetails;

        // Apply text descriptions
        if (patternDescriptionText != null) patternDescriptionText.text = dflag.patternDescription;
        if (detailsDescriptionText != null) detailsDescriptionText.text = dflag.detailsDescription;
        if (factDescriptionText != null) factDescriptionText.text = dflag.factDescription;

        // Apply option text if we have enough options
        if (optionsUI.Count >= 4 && dflag.options.Length >= 4)
        {
            optionsUI[0].text = dflag.options[0];
            optionsUI[1].text = dflag.options[1];
            optionsUI[2].text = dflag.options[2];
            optionsUI[3].text = dflag.options[3];
        }
        else
        {
            Debug.LogWarning("Options array size mismatch");
        }
    }

    private void ShowCurrentContent()
    {
        // First hide everything
        HideGamePanels();
        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

        // Clamp the clue index to valid range
        currentClueIndex = Mathf.Clamp(currentClueIndex, 0, contentPanels.Length - 1);

        // Then show only what needs to be shown
        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(true);
        }

        // Always ensure options panel is hidden initially - it will be shown only after agent responds
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        agentHasResponded = false;

        // Update interactive elements after changing content
        UpdateInteractiveElements();
    }

    public void TriggerAgent()
    {
        if (agentHasResponded || inWelcomeScreen) return;

        // Record prompt time in UXF
        if (experimentController != null)
        {
            experimentController.RecordCluePrompt(totalCluesProvided + 1);
        }

        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null)
        {
            totalCluesProvided++;

            // Only send the message if we haven't responded yet
            if (!agentHasResponded)
            {
                string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
                llmComponent.TextToLLM(message);
            }

            // Set the agent busy flag
            agentIsBusy = true;

            // Update UI interactive states
            UpdateInteractiveElements();
        }
        else
        {
            Debug.LogError("LLM component not found");
        }
    }

    // Central method to update all interactive UI elements based on agent state
    private void UpdateInteractiveElements()
    {
        if (debugMode)
        {
            Debug.Log($"UpdateInteractiveElements - clueIndex: {currentClueIndex}, " +
                    $"inWelcome: {inWelcomeScreen}, agentResponded: {agentHasResponded}, " +
                    $"agentBusy: {agentIsBusy}");
        }

        // Handle Next button
        if (nextButton != null)
        {
            bool shouldBeActive = !inWelcomeScreen && agentHasResponded && !agentIsBusy &&
                                  currentClueIndex < contentPanels.Length - 1;

            nextButton.SetActive(shouldBeActive);

            if (debugMode)
                Debug.Log($"Next button visibility set to: {shouldBeActive}");

            // Make both Toggle and Button components interactable if present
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

        // Handle options panel and buttons
        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

        // Control visibility of the entire options panel
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(shouldOptionsBeVisible);
            if (debugMode)
                Debug.Log($"Options panel visibility set to: {shouldOptionsBeVisible}");
        }

        // Control interactability of option buttons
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

        // Handle Next Flag button
        if (nextFlagButton != null)
        {
            // Only keep current state, don't change visibility here
            bool isCurrentlyActive = nextFlagButton.activeSelf;
            nextFlagButton.SetActive(isCurrentlyActive);

            // Make both Button and Toggle interactable if present
            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
            if (nextFlagBtnComponent != null)
            {
                nextFlagBtnComponent.interactable = !agentIsBusy;
            }

            Toggle nextFlagToggle = nextFlagButton.GetComponentInChildren<Toggle>();
            if (nextFlagToggle != null)
            {
                nextFlagToggle.interactable = !agentIsBusy;
            }
        }

        // Handle Start button
        if (startButton != null)
        {
            startButton.interactable = !agentIsBusy;
        }

        // Handle Final Next Interaction button
        if (finalNextInteractionButton != null)
        {
            finalNextInteractionButton.interactable = !agentIsBusy;
        }
    }

    public void OnAgentFinishedSpeaking()
    {
        // Record response time in UXF
        if (experimentController != null)
        {
            experimentController.RecordClueResponse(totalCluesProvided, Time.time);
        }

        // Force agent state update
        agentHasResponded = true;
        agentIsBusy = false;

        // Don't continue if we're in welcome screen
        if (inWelcomeScreen) return;

        // Update UI elements immediately
        UpdateInteractiveElements();

        // CRITICAL: Always check if this is the last clue and force options if needed
        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
        {
            optionsPanel.SetActive(true);

            // Also make sure option buttons are interactable
            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    // Try both Toggle and Button components
                    Toggle toggle = option.GetComponentInChildren<Toggle>();
                    if (toggle != null)
                    {
                        toggle.interactable = true;
                    }

                    Button btn = option.GetComponentInChildren<Button>();
                    if (btn != null)
                    {
                        btn.interactable = true;
                    }
                }
            }
        }

        // Force another update after a short delay
        Invoke("ForceUpdateElements", 0.2f);
    }

    // Added method to force UI update
    private void ForceUpdateElements()
    {
        // Force agent state
        agentHasResponded = true;
        agentIsBusy = false;

        // Update all elements
        UpdateInteractiveElements();

        // Explicitly force visibility of Next button
        if (nextButton != null && currentClueIndex < contentPanels.Length - 1)
        {
            nextButton.SetActive(true);

            // Make both Toggle and Button components interactable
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

        // Explicitly force visibility of options if on last clue
        if (currentClueIndex == contentPanels.Length - 1 && optionsPanel != null)
        {
            optionsPanel.SetActive(true);

            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    // Try both Toggle and Button components
                    Toggle toggle = option.GetComponentInChildren<Toggle>();
                    if (toggle != null)
                    {
                        toggle.interactable = true;
                    }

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
        Debug.Log("OnNextClicked called");

        if (!agentHasResponded || agentIsBusy || inWelcomeScreen)
        {
            Debug.Log("Cannot proceed: agentHasResponded=" + agentHasResponded +
                     ", agentIsBusy=" + agentIsBusy +
                     ", inWelcomeScreen=" + inWelcomeScreen);
            return;
        }

        currentClueIndex++;
        if (currentClueIndex >= contentPanels.Length)
        {
            currentClueIndex = contentPanels.Length - 1;
        }

        Debug.Log("Moving to clue index: " + currentClueIndex);
        ShowCurrentContent();
    }



    public void SelectOption(int clickedOption)
    {
        Debug.Log("Selected option: " + clickedOption);

        // If we're already showing feedback, don't allow further selections
        if (correctFeedbackPanel != null && correctFeedbackPanel.activeSelf)
        {
            Debug.Log("Ignoring option selection - already showing feedback");
            return;
        }

        if (incorrectFeedbackPanel != null && incorrectFeedbackPanel.activeSelf)
        {
            Debug.Log("Ignoring option selection - already showing feedback");
            return;
        }

        // Record the selection in UXF
        if (experimentController != null)
        {
            bool isCorrect = false;

            // Verify index bounds before accessing data
            if (currentDataFlagIndex < dataFlagManager.quizFlags.Count)
            {
                isCorrect = (clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption);
                experimentController.RecordAnswer(clickedOption, isCorrect);
            }
            else
            {
                Debug.LogError("Flag index out of bounds: " + currentDataFlagIndex);
                experimentController.RecordAnswer(clickedOption, false);
            }
        }

        // Only allow selection if agent is not busy
        if (agentIsBusy)
            return;

        Debug.Log("User chose the option " + clickedOption);

        // Hide options panel ONLY AFTER selection is confirmed
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        // Also disable individual option buttons for extra safety
        if (optionButtons != null)
        {
            foreach (GameObject option in optionButtons)
            {
                if (option != null)
                {
                    option.SetActive(false); // Completely hide each option button
                }
            }
        }

        // Hide the current content panel
        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(false);
        }

        bool wasItCorrectGuess = false;

        // Verify index bounds before accessing data
        if (currentDataFlagIndex < dataFlagManager.quizFlags.Count)
        {
            wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
        }

        if (wasItCorrectGuess)
        {
            if (correctFeedbackPanel != null)
                correctFeedbackPanel.SetActive(true);

            if (incorrectFeedbackPanel != null)
                incorrectFeedbackPanel.SetActive(false);

            correctAnswers++; // Track correct answers
        }
        else
        {
            if (correctFeedbackPanel != null)
                correctFeedbackPanel.SetActive(false);

            if (incorrectFeedbackPanel != null)
                incorrectFeedbackPanel.SetActive(true);
        }

        // Show next flag button
        if (nextFlagButton != null)
        {
            nextFlagButton.SetActive(true);
        }

        // Update interactive states
        UpdateInteractiveElements();
    }

    public void OnNextFlagClicked()
    {
        Debug.Log("Next flag button clicked");

        // Complete the current trial in UXF
        if (experimentController != null)
        {
            experimentController.CompleteCurrentTrial();
        }

        // Only allow proceeding if agent is not busy
        if (agentIsBusy)
            return;

        // Hide feedback panels
        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

        // Increment flag index
        currentDataFlagIndex++;

        // Check if we've gone through all flags or reached the maximum of 3
        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count || currentDataFlagIndex >= MaxFlags)
        {
            // If we've gone through all flags or reached the limit, show final summary
            ShowFinalSummary();
            return;
        }

        // Otherwise load next flag
        currentClueIndex = 0;
        totalCluesProvided = 0;
        InitializePanels();
    }

    public void SetAgentBusyState(bool isBusy)
    {
        // Only take action if the state is changing
        if (agentIsBusy != isBusy)
        {
            agentIsBusy = isBusy;
            if (debugMode)
                Debug.Log("Agent busy state changed to: " + isBusy);

            // Update all UI interactive states
            UpdateInteractiveElements();
        }
    }

    public void ForceNextPanel()
    {
        if (inWelcomeScreen) return;

        Debug.Log("ForceNextPanel called - bypassing agent check");
        agentHasResponded = true;
        OnNextClicked();
    }

    private IEnumerator PeriodicDataSave()
    {
        while (true)
        {
            yield return new WaitForSeconds(30f); // Save every 30 seconds

            if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
            {
                if (debugMode)
                    Debug.Log("Attempting periodic save");

                try
                {
                    // Store current state
                    backupResults.Clear();
                    int currentClueIndex = this.currentClueIndex;
                    int totalCluesProvided = this.totalCluesProvided;
                    bool agentHasResponded = this.agentHasResponded;
                    int currentFlagIndex = this.currentDataFlagIndex;

                    // Create a backup of trial data
                    foreach (var key in UXF.Session.instance.CurrentTrial.result.Keys)
                    {
                        backupResults[key] = UXF.Session.instance.CurrentTrial.result[key];
                    }

                    // Don't end current trial if we're in the middle of something important
                    if (!agentIsBusy && !inWelcomeScreen)
                    {
                        // End current trial and begin new one to force a save
                        UXF.Session.instance.CurrentTrial.End();
                        UXF.Session.instance.BeginNextTrial();

                        // Restore state and trial data
                        this.currentClueIndex = currentClueIndex;
                        this.totalCluesProvided = totalCluesProvided;
                        this.agentHasResponded = agentHasResponded;
                        this.currentDataFlagIndex = currentFlagIndex;

                        // Restore saved results to new trial
                        foreach (var pair in backupResults)
                        {
                            UXF.Session.instance.CurrentTrial.result[pair.Key] = pair.Value;
                        }

                        if (debugMode)
                            Debug.Log("Periodic save completed successfully");
                    }
                    else
                    {
                        if (debugMode)
                            Debug.Log("Skipped periodic save due to active interaction");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("Periodic save failed: " + e.Message);
                }
            }

            yield return null;
        }
    }

    public void OnFinalInteractionButtonClicked()
    {
        // Only allow proceeding if agent is not busy
        if (agentIsBusy)
            return;

        // Complete trial if not already ended
        if (experimentController != null)
        {
            experimentController.CompleteCurrentTrial();
        }

        // End session properly
        if (UXF.Session.instance != null && UXF.Session.instance.hasInitialised)
        {
            UXF.Session.instance.End();
        }

        // Get next scene name directly from ParticipantSessionConfig
        if (ParticipantSessionConfig.instance != null)
        {
            string nextScene = nextSceneName;
            if (string.IsNullOrEmpty(nextScene))
            {
                nextScene = ParticipantSessionConfig.instance.GetNameNextSceneInSequence();
            }

            if (!string.IsNullOrEmpty(nextScene))
            {
                Debug.Log("Loading next scene: " + nextScene);

                // Store scene name for delayed loading
                PlayerPrefs.SetString("NextSceneToLoad", nextScene);
                PlayerPrefs.Save();

                // Use direct method call for reliability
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

    // Add this new method for direct scene loading
    private void LoadNextSceneDirectly()
    {
        string sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "");
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.Log("Directly loading scene: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("NextSceneToLoad is empty in PlayerPrefs!");
        }
    }

    // For better reliability, we'll use a coroutine-based approach as a fallback
    private IEnumerator LoadSpecificSceneAfterDelay(string sceneName, float delay = 1.5f)
    {
        // Wait longer on Quest to ensure data is flushed to storage
        Debug.Log("Waiting before loading scene: " + sceneName);
        yield return new WaitForSeconds(delay);

        if (!string.IsNullOrEmpty(sceneName))
        {
            Debug.Log("Loading scene: " + sceneName);
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("No scene name provided!");
        }
    }

    private void OnDestroy()
    {
        // Clean up the coroutine if active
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
        // Draw default inspector first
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

        // Only show Next Flag button if we're on the last clue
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
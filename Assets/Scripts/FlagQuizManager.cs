
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;

//public class FlagQuizManager : MonoBehaviour
//{
//    [Header("Content Panels")]
//    [SerializeField] private GameObject[] contentPanels;
//    [SerializeField] private GameObject welcomePanel;

//    [Header("Navigation")]
//    [SerializeField] private GameObject nextButton;
//    [SerializeField] private GameObject nextFlagButton;
//    [SerializeField] private Button startButton;
//    [SerializeField] private string nextSceneName;

//    [Header("Options")]
//    [SerializeField] private GameObject optionsPanel;
//    [SerializeField] private GameObject[] optionButtons;

//    [Header("Feedback")]
//    [SerializeField] private GameObject correctFeedbackPanel;
//    [SerializeField] private GameObject incorrectFeedbackPanel;
//    [SerializeField] private Button nextInteractionButtonCorrect;
//    [SerializeField] private Button nextInteractionButtonIncorrect;


//    [Header("Dynamic UI from DataFlag")]
//    public DataFlagManager dataFlagManager;
//    public int currentDataFlagIndex = 0;
//    public List<Image> colorsUI;
//    public Image flagPatternUI;
//    public Image flagDetailsUI;
//    public List<TMP_Text> optionsUI;


//    private int currentClueIndex = 0;
//    private bool agentHasResponded = false;
//    private int totalCluesProvided = 0;
//    private bool agentIsSpeaking = false;

//    private void Start()
//    {
//        //InitializePanels();

//        welcomePanel.SetActive(true);
//        HideGamePanels();


//        // Set up the start button
//        if (startButton != null)
//        {
//            startButton.onClick.AddListener(OnStartButtonClicked);
//        }

//        // Set up next interaction buttons on feedback panels
//        if (nextInteractionButtonCorrect != null)
//        {
//            nextInteractionButtonCorrect.onClick.AddListener(GoToNextScene);
//        }

//        if (nextInteractionButtonIncorrect != null)
//        {
//            nextInteractionButtonIncorrect.onClick.AddListener(GoToNextScene);
//        }
//    }

//    private void OnStartButtonClicked()
//    {
//        welcomePanel.SetActive(false);
//        InitializePanels();
//    }

//    private void GoToNextScene()
//    {
//        if (!string.IsNullOrEmpty(nextSceneName))
//        {
//            SceneManager.LoadScene(nextSceneName);
//        }
//        else
//        {
//            Debug.LogWarning("Next scene name not set!");
//        }
//    }


//    //private void HideAllPanels()
//    //{
//    //    // Hide content panels
//    //    foreach (GameObject panel in contentPanels)
//    //    {
//    //        if (panel != null)
//    //            panel.SetActive(false);
//    //    }

//    //    // Hide other UI elements
//    //    if (optionsPanel != null) optionsPanel.SetActive(false);
//    //    if (nextButton != null) nextButton.SetActive(false);
//    //    if (nextFlagButton != null) nextFlagButton.SetActive(false);
//    //    if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//    //    if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
//    //    if (welcomePanel != null) welcomePanel.SetActive(false);
//    //    if (summaryPanel != null) summaryPanel.SetActive(false);
//    //}



//    private void HideGamePanels()
//    {
//        foreach (GameObject panel in contentPanels)
//        {
//            if (panel != null)
//                panel.SetActive(false);
//        }

//        nextButton.SetActive(false);
//        nextFlagButton.SetActive(false);
//        optionsPanel.SetActive(false);
//        correctFeedbackPanel.SetActive(false);
//        incorrectFeedbackPanel.SetActive(false);
//    }

//    private void InitializePanels()
//    {
//        LoadNextFlagData(currentDataFlagIndex);
//        ShowCurrentContent();
//        nextButton.SetActive(false);
//        nextFlagButton.SetActive(false);
//        optionsPanel.SetActive(false);
//        correctFeedbackPanel.SetActive(false);
//        incorrectFeedbackPanel.SetActive(false);
//    }

//    private void LoadNextFlagData(int flagIndex)
//    {
//        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];
//        colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
//        colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
//        colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);
//        flagPatternUI.sprite = dflag.flagPattern;
//        flagDetailsUI.sprite = dflag.flagDetails;
//        optionsUI[0].text = dflag.options[0];
//        optionsUI[1].text = dflag.options[1];
//        optionsUI[2].text = dflag.options[2];
//        optionsUI[3].text = dflag.options[3];
//    }


//    //private void OnStartButtonClicked()
//    //{
//    //    // Hide welcome panel
//    //    if (welcomePanel != null)
//    //    {
//    //        welcomePanel.SetActive(false);
//    //    }

//    //    // Start the game
//    //    ShowCurrentContent();
//    //}



//    private void ShowCurrentContent()
//    {
//        foreach (GameObject panel in contentPanels)
//        {
//            if (panel != null)
//                panel.SetActive(false);
//        }

//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(true);
//        }

//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

//        if (optionsPanel != null)
//            optionsPanel.SetActive(isLastClue);

//        agentHasResponded = false;


//        if (nextButton != null) nextButton.SetActive(false);
//        if (nextFlagButton != null) nextFlagButton.SetActive(false);

//    }

//    public void TriggerAgent()
//    {
//        if (agentHasResponded) return;

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;
//            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//            llmComponent.TextToLLM(message);

//            // Set the speaking flag
//            agentIsSpeaking = true;

//            // Disable next button while agent is speaking
//            DisableNextButton();
//        }
//        else
//        {
//            Debug.LogError("LLM component not found");
//        }
//    }

//    private void DisableNextButton()
//    {
//        if (nextButton != null)
//        {
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = false;
//            }
//        }
//    }

//    private void EnableNextButton()
//    {
//        if (nextButton != null && agentHasResponded)
//        {
//            nextButton.SetActive(true);
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = true;
//            }
//        }
//    }

//    public void OnAgentFinishedSpeaking()
//    {
//        Debug.Log("Agent finished speaking");
//        agentHasResponded = true;
//        agentIsSpeaking = false;  // Clear the speaking flag


//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

//        if (isLastClue)
//        {

//            foreach (GameObject option in optionButtons)
//            {
//                Toggle toggle = option.GetComponent<Toggle>();
//                if (toggle != null)
//                {
//                    toggle.interactable = true;
//                }
//            }

//        }
//        else
//        {
//            //if (nextButton != null)
//            //    nextButton.SetActive(true);
//            EnableNextButton();  // Use the new method to enable the button
//        }
//    }

//    public void OnNextClicked()
//    {
//        if (!agentHasResponded || agentIsSpeaking) return;

//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        ShowCurrentContent();
//    }



//    public void SelectOption(int clickedOption)
//    {
//        Debug.Log("User chose the option" + clickedOption);

//        bool wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
//        if (wasItCorrectGuess)
//        {
//            correctFeedbackPanel.SetActive(true);
//            incorrectFeedbackPanel.SetActive(false);
//        }
//        else
//        {
//            correctFeedbackPanel.SetActive(false);
//            incorrectFeedbackPanel.SetActive(true);
//        }

//        // Show next flag button if we're not using the next interaction button
//        if (currentDataFlagIndex < dataFlagManager.quizFlags.Count - 1 &&
//            (nextInteractionButtonCorrect == null || nextInteractionButtonIncorrect == null))
//        {
//            if (nextFlagButton != null)
//            {
//                nextFlagButton.SetActive(true);
//            }
//        }
//    }


//    public void OnNextFlagClicked()
//    {
//        // Increment flag index
//        currentDataFlagIndex++;

//        // Check if we've gone through all flags
//        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
//        {
//            // If we've gone through all flags, go to next scene
//            GoToNextScene();
//            return;
//        }

//        // Otherwise load next flag
//        currentClueIndex = 0;
//        InitializePanels();

//    }


//    //private void OnNextInteractionClicked()
//    //{
//    //    // Load the next scene
//    //    //UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);

//    //    SceneManager.LoadScene(nextSceneName);
//    //}


//    public void SetAgentBusyState(bool isBusy)
//    {
//        // Only take action if the state is changing
//        if (agentIsSpeaking != isBusy)
//        {
//            agentIsSpeaking = isBusy;

//            // If agent is busy (speaking or processing), disable the next button
//            if (isBusy)
//            {
//                DisableNextButton();
//            }
//            // If finished and has responded, enable the next button
//            else if (agentHasResponded)
//            {
//                bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//                if (!isLastClue)
//                {
//                    EnableNextButton();
//                }
//            }
//        }
//    }



//    public void ForceNextPanel()
//    {
//        Debug.Log("ForceNextPanel called - bypassing agent check");
//        agentHasResponded = true;
//        OnNextClicked();
//    }
//}





//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;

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


//    private int currentClueIndex = 0;
//    private bool agentHasResponded = false;
//    private int totalCluesProvided = 0;
//    private bool agentIsSpeaking = false;
//    private bool inWelcomeScreen = true;
//    private int correctAnswers = 0;  // Add this to track correct answers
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
//        }

//        // Set up final next interaction button
//        if (finalNextInteractionButton != null)
//        {
//            finalNextInteractionButton.onClick.RemoveAllListeners();
//            finalNextInteractionButton.onClick.AddListener(GoToNextScene);
//        }

//        Debug.Log("Next scene name: " + nextSceneName);
//    }

//    private void OnStartButtonClicked()
//    {
//        welcomePanel.SetActive(false);
//        inWelcomeScreen = false;
//        InitializePanels();
//    }

//    private void GoToNextScene()
//    {
//        Debug.Log("GoToNextScene called, loading: " + nextSceneName);
//        if (!string.IsNullOrEmpty(nextSceneName))
//        {
//            SceneManager.LoadScene(nextSceneName);
//        }
//        else
//        {
//            Debug.LogWarning("Next scene name not set!");
//        }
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

//    private void ShowFinalSummary()
//    {
//        HideGamePanels();

//        if (finalSummaryPanel != null)
//        {
//            finalSummaryPanel.SetActive(true);

//        }
//    }

//    private void InitializePanels()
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

//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//        if (optionsPanel != null && isLastClue)
//            optionsPanel.SetActive(true);

//        agentHasResponded = false;
//    }

//    public void TriggerAgent()
//    {
//        if (agentHasResponded || inWelcomeScreen) return;

//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null)
//        {
//            totalCluesProvided++;
//            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
//            llmComponent.TextToLLM(message);

//            // Set the speaking flag
//            agentIsSpeaking = true;

//            // Disable next button while agent is speaking
//            DisableNextButton();
//        }
//        else
//        {
//            Debug.LogError("LLM component not found");
//        }
//    }

//    private void DisableNextButton()
//    {
//        if (nextButton != null)
//        {
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = false;
//            }
//        }
//    }

//    private void EnableNextButton()
//    {
//        if (nextButton != null && agentHasResponded && !inWelcomeScreen)
//        {
//            nextButton.SetActive(true);
//            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
//            if (nextToggle != null)
//            {
//                nextToggle.interactable = true;
//            }
//        }
//    }

//    public void OnAgentFinishedSpeaking()
//    {
//        Debug.Log("Agent finished speaking");
//        agentHasResponded = true;
//        agentIsSpeaking = false;  // Clear the speaking flag

//        // Don't continue if we're in welcome screen
//        if (inWelcomeScreen) return;

//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

//        if (isLastClue)
//        {
//            foreach (GameObject option in optionButtons)
//            {
//                Toggle toggle = option.GetComponent<Toggle>();
//                if (toggle != null)
//                {
//                    toggle.interactable = true;
//                }
//            }
//        }
//        else
//        {
//            EnableNextButton();
//        }
//    }

//    public void OnNextClicked()
//    {
//        if (!agentHasResponded || agentIsSpeaking || inWelcomeScreen) return;

//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        ShowCurrentContent();
//    }

//    public void SelectOption(int clickedOption)
//    {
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
//    }

//    public void OnNextFlagClicked()
//    {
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
//        if (agentIsSpeaking != isBusy)
//        {
//            agentIsSpeaking = isBusy;

//            // If agent is busy (speaking or processing), disable the next button
//            if (isBusy)
//            {
//                DisableNextButton();
//            }
//            // If finished and has responded, enable the next button
//            else if (agentHasResponded && !inWelcomeScreen)
//            {
//                bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
//                if (!isLastClue)
//                {
//                    EnableNextButton();
//                }
//            }
//        }
//    }

//    public void ForceNextPanel()
//    {
//        if (inWelcomeScreen) return;

//        Debug.Log("ForceNextPanel called - bypassing agent check");
//        agentHasResponded = true;
//        OnNextClicked();
//    }
//}

//new new

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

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
    public List<Image> colorsUI;
    public Image flagPatternUI;
    public Image flagDetailsUI;
    public TMP_Text patternDescriptionText;
    public TMP_Text detailsDescriptionText;
    public TMP_Text factDescriptionText;
    public List<TMP_Text> optionsUI;

    [Header("UXF Integration")]
    public ExperimentController experimentController;

    public int currentClueIndex = 0;
    public bool agentHasResponded = false;
    public int totalCluesProvided = 0;
    private bool agentIsBusy = false;
    private bool inWelcomeScreen = true;
    private int correctAnswers = 0;  // Track correct answers
    private const int MaxFlags = 3;  // Maximum flags per interaction mode

    private void Start()
    {
        // Show welcome panel first
        welcomePanel.SetActive(true);
        HideGamePanels();
        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

        inWelcomeScreen = true;

        // Set up the start button
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(OnStartButtonClicked);
        }

        // Set up final next interaction button
        if (finalNextInteractionButton != null)
        {
            finalNextInteractionButton.onClick.RemoveAllListeners();
            finalNextInteractionButton.onClick.AddListener(GoToNextScene);
        }

        Debug.Log("Next scene name: " + nextSceneName);

        // Initial update of UI interactive states
        UpdateInteractiveElements();
    }

    private void OnStartButtonClicked()
    {
        // Only allow starting if agent is not busy
        if (agentIsBusy)
            return;

        welcomePanel.SetActive(false);
        inWelcomeScreen = false;
        InitializePanels();
    }

    private void GoToNextScene()
    {
        // Only allow proceeding if agent is not busy
        if (agentIsBusy)
            return;

        Debug.Log("GoToNextScene called, loading: " + nextSceneName);
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name not set!");
        }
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
        }
    }

    public void InitializePanels()
    {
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
        colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
        colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
        colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);
        flagPatternUI.sprite = dflag.flagPattern;
        flagDetailsUI.sprite = dflag.flagDetails;
        patternDescriptionText.text = dflag.patternDescription;
        detailsDescriptionText.text = dflag.detailsDescription;
        factDescriptionText.text = dflag.factDescription;

        optionsUI[0].text = dflag.options[0];
        optionsUI[1].text = dflag.options[1];
        optionsUI[2].text = dflag.options[2];
        optionsUI[3].text = dflag.options[3];
    }

    private void ShowCurrentContent()
    {
        // First hide everything
        HideGamePanels();
        if (finalSummaryPanel != null)
            finalSummaryPanel.SetActive(false);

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
            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
            llmComponent.TextToLLM(message);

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
        // Handle Next button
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
        }

        // Handle options panel and buttons
        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
        bool shouldOptionsBeVisible = isLastClue && agentHasResponded && !agentIsBusy;

        // Control visibility of the entire options panel
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(shouldOptionsBeVisible);
        }

        // Control interactability of option buttons
        foreach (GameObject option in optionButtons)
        {
            Toggle toggle = option.GetComponent<Toggle>();
            if (toggle != null)
            {
                toggle.interactable = shouldOptionsBeVisible;
            }
        }

        // Handle Next Flag button
        if (nextFlagButton != null)
        {
            nextFlagButton.SetActive(nextFlagButton.activeSelf); // Keep current active state

            Button nextFlagBtnComponent = nextFlagButton.GetComponentInChildren<Button>();
            if (nextFlagBtnComponent != null)
            {
                nextFlagBtnComponent.interactable = !agentIsBusy;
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

        Debug.Log("Agent finished speaking");
        agentHasResponded = true;
        agentIsBusy = false;  // Clear the busy flag

        // Don't continue if we're in welcome screen
        if (inWelcomeScreen) return;

        // Update UI interactive states - this will now show the options panel if appropriate
        UpdateInteractiveElements();
    }

    public void OnNextClicked()
    {
        if (!agentHasResponded || agentIsBusy || inWelcomeScreen) return;

        currentClueIndex++;
        if (currentClueIndex >= contentPanels.Length)
        {
            currentClueIndex = contentPanels.Length - 1;
        }

        ShowCurrentContent();
    }

    public void SelectOption(int clickedOption)
    {

        // Record the selection in UXF
        if (experimentController != null)
        {
            bool isCorrect = (clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption);
            experimentController.RecordAnswer(clickedOption, isCorrect);
        }

        // Only allow selection if agent is not busy
        if (agentIsBusy)
            return;

        Debug.Log("User chose the option " + clickedOption);

        // Hide options panel
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        // Hide the current content panel
        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(false);
        }

        bool wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
        if (wasItCorrectGuess)
        {
            correctFeedbackPanel.SetActive(true);
            incorrectFeedbackPanel.SetActive(false);
            correctAnswers++; // Track correct answers
        }
        else
        {
            correctFeedbackPanel.SetActive(false);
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
}
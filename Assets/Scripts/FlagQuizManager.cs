
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlagQuizManager : MonoBehaviour
{
    [Header("Content Panels")]
    [SerializeField] private GameObject[] contentPanels;

    [Header("Navigation")]
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject nextFlagButton;
    //[SerializeField] private GameObject doneButton;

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
    public List<TMP_Text> optionsUI;

    private int currentClueIndex = 0;
    private bool agentHasResponded = false;
    private GameObject selectedOption = null;
    private int totalCluesProvided = 0;
    private bool isProcessingOptionSelection = false; // Flag to prevent recursion

    private void Start()
    {
        InitializePanels();
    }

    private void InitializePanels()
    {
        LoadNextFlagData(currentDataFlagIndex);
        ShowCurrentContent();
        nextButton.SetActive(false);
        nextFlagButton.SetActive(false);
        //doneButton.SetActive(false);
        optionsPanel.SetActive(false);

        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
    }

    private void LoadNextFlagData(int flagIndex)
    {
        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];

        colorsUI[0].color = dflag.colors[0]; // new Color(dflag.colors[0].red, dflag.colors[0].green, dflag.colors[0].blue);
        colorsUI[1].color = dflag.colors[1];
        colorsUI[2].color = dflag.colors[2];

        flagPatternUI.sprite = dflag.flagPattern;
        flagDetailsUI.sprite = dflag.flagDetails;

        optionsUI[0].text = dflag.options[0];
        optionsUI[1].text = dflag.options[1];
        optionsUI[2].text = dflag.options[2];
        optionsUI[3].text = dflag.options[3];
    }

    private void ShowCurrentContent()
    {
        foreach (GameObject panel in contentPanels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(true);
        }

        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

        if (optionsPanel != null)
            optionsPanel.SetActive(isLastClue);

        agentHasResponded = false;

        // TODO: Put a text showing the agent status (like in the sphere's color)

        if (nextButton != null) nextButton.SetActive(false);
        if (nextFlagButton != null) nextFlagButton.SetActive(false);
        //if (doneButton != null) doneButton.SetActive(false);

        // Reset selection state when moving to a new panel
        selectedOption = null;
    }

    public void TriggerAgent()
    {
        if (agentHasResponded) return;

        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null)
        {
            totalCluesProvided++;
            string message = "The user is describing a flag. This is clue number " + totalCluesProvided;
            llmComponent.TextToLLM(message);
        }
        else
        {
            Debug.LogError("LLM component not found");
        }
    }

    public void OnAgentFinishedSpeaking()
    {
        Debug.Log("Agent finished speaking");
        agentHasResponded = true;

        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

        if (isLastClue)
        {
            //if (doneButton != null)
            //{
            //    doneButton.SetActive(true);
            //    Toggle doneToggle = doneButton.GetComponentInChildren<Toggle>();
            //    if (doneToggle != null)
            //    {
            //        doneToggle.interactable = (selectedOption != null);
            //    }
            //}

            
            foreach (GameObject option in optionButtons)
            {
                Toggle toggle = option.GetComponent<Toggle>();
                if (toggle != null)
                {
                    toggle.interactable = true;
                }
            }

        }
        else
        {
            if (nextButton != null)
                nextButton.SetActive(true);
        }
    }

    public void OnNextClicked()
    {
        if (!agentHasResponded) return;

        currentClueIndex++;
        if (currentClueIndex >= contentPanels.Length)
        {
            currentClueIndex = contentPanels.Length - 1;
        }

        ShowCurrentContent();
    }

    //public void OnDoneClicked()
    //{


    //    ////////////
    //    if (selectedOption == null)
    //    {
    //        Debug.LogWarning("OnDoneClicked called but no option selected");
    //        return;
    //    }

    //    Debug.Log("OnDoneClicked called with selected option: " + selectedOption.name);

    //    bool isCorrect = selectedOption.GetComponent<CorrectAnswerMarker>() != null;

    //    if (isCorrect)
    //    {
    //        Debug.Log("Correct answer!");
    //        if (correctFeedbackPanel != null)
    //            correctFeedbackPanel.SetActive(true);
    //    }
    //    else
    //    {
    //        Debug.Log("Incorrect answer!");
    //        if (incorrectFeedbackPanel != null)
    //            incorrectFeedbackPanel.SetActive(true);
    //    }

    //    if (optionsPanel != null)
    //        optionsPanel.SetActive(false);

    //    if (doneButton != null)
    //        doneButton.SetActive(false);

    //    StartCoroutine(ResetAfterDelay(3.0f));
    //}

    public void SelectOption(int clickedOption)
    {
        Debug.Log("User chose the option" + clickedOption);

        bool wasItCorrectGuess = clickedOption == dataFlagManager.quizFlags[currentDataFlagIndex].correctOption;
        if (wasItCorrectGuess)
        {
            correctFeedbackPanel.SetActive(true);
            incorrectFeedbackPanel.SetActive(false);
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
    }


    //public void OnNextFlagClicked()
    //{
    //    // First, hide both feedback panels
    //    if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
    //    if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

    //    // Increment flag index
    //    currentDataFlagIndex++;

    //    // Check if we've gone through all flags
    //    if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
    //    {
    //        // Reset or end
    //        currentDataFlagIndex = 0;
    //        Debug.Log("Completed all flags, starting over");
    //    }

    //    LoadNextFlagData(currentDataFlagIndex);
    //    ResetGame();
    //}

    public void OnNextFlagClicked()
    {
        // Increment flag index
        currentDataFlagIndex++;

        // Check if we've gone through all flags
        if (currentDataFlagIndex >= dataFlagManager.quizFlags.Count)
        {
            currentDataFlagIndex = 0;
        }

        currentClueIndex = 0;

        InitializePanels();

        // Reset game state without calling ShowCurrentContent
        //ResetGameForNextFlag();
    }

    private void ResetGameForNextFlag()
    {
        // Reset state variables
        currentClueIndex = 0;
        totalCluesProvided = 0;
        agentHasResponded = false;

        // Hide feedback panels again (to be extra safe)
        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

        // Reset option toggles
        foreach (GameObject option in optionButtons)
        {
            if (option != null)
            {
                Toggle toggle = option.GetComponent<Toggle>();
                if (toggle != null)
                {
                    toggle.isOn = false;
                    toggle.interactable = true;
                }
            }
        }

        // Manually handle content panels without calling ShowCurrentContent
        foreach (GameObject panel in contentPanels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
        {
            contentPanels[currentClueIndex].SetActive(true);
        }

        // Hide all navigation and options
        optionsPanel.SetActive(false);
        nextButton.SetActive(false);
        nextFlagButton.SetActive(false);
    }


    //public void SelectOption(GameObject option)
    //{
    //    // Prevent recursion
    //    if (isProcessingOptionSelection) return;
    //    isProcessingOptionSelection = true;

    //    Debug.Log("Option selected: " + option.name);

    //    if (selectedOption != null && selectedOption != option)
    //    {
    //        // Just update visuals, don't modify toggle state with listeners
    //        UpdateButtonVisuals(selectedOption, false);

    //        // Manually set the toggle state without triggering events
    //        Toggle previousToggle = selectedOption.GetComponent<Toggle>();
    //        if (previousToggle != null)
    //        {
    //            bool oldState = previousToggle.isOn;
    //            previousToggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.Off);
    //            previousToggle.isOn = false;
    //            previousToggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
    //        }
    //    }

    //    selectedOption = option;

    //    // Update visuals
    //    UpdateButtonVisuals(selectedOption, true);

    //    // Ensure toggle is on
    //    Toggle toggle = selectedOption.GetComponent<Toggle>();
    //    if (toggle != null && !toggle.isOn)
    //    {
    //        toggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.Off);
    //        toggle.isOn = true;
    //        toggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
    //    }

    //    // Activate and enable the Done button when an option is selected
    //    if (doneButton != null)
    //    {
    //        doneButton.SetActive(true);
    //        Toggle doneToggle = doneButton.GetComponentInChildren<Toggle>();
    //        if (doneToggle != null)
    //        {
    //            doneToggle.interactable = true;
    //        }
    //    }

    //    isProcessingOptionSelection = false;
    //}


    //private void UpdateButtonVisuals(GameObject button, bool selected)
    //{
    //    if (button == null) return;

    //    // Update visuals
    //    Image[] images = button.GetComponentsInChildren<Image>();
    //    foreach (Image img in images)
    //    {
    //        if (img.transform == button.transform) continue;
    //        img.color = selected ? new Color(0.2f, 0.8f, 0.2f) : Color.white;
    //    }

    //    TextMeshProUGUI[] texts = button.GetComponentsInChildren<TextMeshProUGUI>();
    //    foreach (TextMeshProUGUI text in texts)
    //    {
    //        text.color = selected ? Color.white : Color.black;
    //    }
    //}

    private IEnumerator ResetAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

        ResetGame();
    }



    private void ResetGame()
    {
        currentClueIndex = 0;
        totalCluesProvided = 0;
        agentHasResponded = false;

        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

        // Reset option toggles
        foreach (GameObject option in optionButtons)
        {
            if (option != null)
            {
                Toggle toggle = option.GetComponent<Toggle>();
                if (toggle != null)
                {
                    toggle.isOn = false;
                    toggle.interactable = true;
                }
            }
        }
        ShowCurrentContent();
    }


    public void ForceNextPanel()
    {
        Debug.Log("ForceNextPanel called - bypassing agent check");
        agentHasResponded = true;
        OnNextClicked();
    }
}




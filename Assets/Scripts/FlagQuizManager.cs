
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
    //private GameObject selectedOption = null;
    private int totalCluesProvided = 0;
    //private bool isProcessingOptionSelection = false; // Flag to prevent recursion

    private bool agentIsSpeaking = false;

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
        optionsPanel.SetActive(false);

        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
    }

    private void LoadNextFlagData(int flagIndex)
    {
        DataFlagManager.DataFlag dflag = dataFlagManager.quizFlags[flagIndex];



        colorsUI[0].color = new Color(dflag.colors[0].r, dflag.colors[0].g, dflag.colors[0].b, 1f);
        colorsUI[1].color = new Color(dflag.colors[1].r, dflag.colors[1].g, dflag.colors[1].b, 1f);
        colorsUI[2].color = new Color(dflag.colors[2].r, dflag.colors[2].g, dflag.colors[2].b, 1f);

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


        if (nextButton != null) nextButton.SetActive(false);
        if (nextFlagButton != null) nextFlagButton.SetActive(false);

        //// Reset selection state when moving to a new panel
        //selectedOption = null;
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

            // Set the speaking flag
            agentIsSpeaking = true;

            // Disable next button while agent is speaking
            DisableNextButton();
        }
        else
        {
            Debug.LogError("LLM component not found");
        }
    }

    private void DisableNextButton()
    {
        if (nextButton != null)
        {
            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.interactable = false;
            }
        }
    }

    private void EnableNextButton()
    {
        if (nextButton != null && agentHasResponded)
        {
            nextButton.SetActive(true);
            Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
            if (nextToggle != null)
            {
                nextToggle.interactable = true;
            }
        }
    }

    public void OnAgentFinishedSpeaking()
    {
        Debug.Log("Agent finished speaking");
        agentHasResponded = true;
        agentIsSpeaking = false;  // Clear the speaking flag


        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

        if (isLastClue)
        {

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
            //if (nextButton != null)
            //    nextButton.SetActive(true);
            EnableNextButton();  // Use the new method to enable the button
        }
    }

    public void OnNextClicked()
    {
        if (!agentHasResponded || agentIsSpeaking) return;

        currentClueIndex++;
        if (currentClueIndex >= contentPanels.Length)
        {
            currentClueIndex = contentPanels.Length - 1;
        }

        ShowCurrentContent();
    }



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


    }


    //public void SetAgentSpeakingState(bool isSpeaking)
    //{
    //    // Only take action if the state is changing
    //    if (agentIsSpeaking != isSpeaking)
    //    {
    //        agentIsSpeaking = isSpeaking;

    //        // If starting to speak, disable the next button
    //        if (isSpeaking)
    //        {
    //            DisableNextButton();
    //        }
    //        // If finished speaking and has responded, enable the next button
    //        else if (agentHasResponded)
    //        {
    //            bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
    //            if (!isLastClue)
    //            {
    //                EnableNextButton();
    //            }
    //        }
    //    }
    //}

    public void SetAgentBusyState(bool isBusy)
    {
        // Only take action if the state is changing
        if (agentIsSpeaking != isBusy)
        {
            agentIsSpeaking = isBusy;

            // If agent is busy (speaking or processing), disable the next button
            if (isBusy)
            {
                DisableNextButton();
            }
            // If finished and has responded, enable the next button
            else if (agentHasResponded)
            {
                bool isLastClue = (currentClueIndex == contentPanels.Length - 1);
                if (!isLastClue)
                {
                    EnableNextButton();
                }
            }
        }
    }


    //private void ResetGame()
    //{
    //    currentClueIndex = 0;
    //    totalCluesProvided = 0;
    //    agentHasResponded = false;

    //    if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
    //    if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

    //    // Reset option toggles
    //    foreach (GameObject option in optionButtons)
    //    {
    //        if (option != null)
    //        {
    //            Toggle toggle = option.GetComponent<Toggle>();
    //            if (toggle != null)
    //            {
    //                toggle.isOn = false;
    //                toggle.interactable = true;
    //            }
    //        }
    //    }
    //    ShowCurrentContent();
    //}


    public void ForceNextPanel()
    {
        Debug.Log("ForceNextPanel called - bypassing agent check");
        agentHasResponded = true;
        OnNextClicked();
    }
}




//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;
////using System.Diagnostics;

//public class FlagQuizManager : MonoBehaviour
//{
//    [Header("Content Panels")]
//    [SerializeField] private GameObject[] contentPanels; // Content-1, Content-2, etc.

//    [Header("Navigation")]
//    [SerializeField] private GameObject nextButton;
//    [SerializeField] private GameObject doneButton;

//    [Header("Options")]
//    [SerializeField] private GameObject optionsPanel;
//    [SerializeField] private GameObject[] optionButtons; // TextTileButton elements

//    [Header("Feedback")]
//    [SerializeField] private GameObject correctFeedbackPanel;
//    [SerializeField] private GameObject incorrectFeedbackPanel;

//    [Header("Clue Data")]
//    [SerializeField] private string[] cluePrompts; // Prompts to send to agent for each clue

//    private int currentClueIndex = 0;
//    private bool agentHasResponded = false;
//    private GameObject selectedOption = null;

//    private void Start()
//    {
//        // Initialize UI state
//        ShowCurrentContent();
//        nextButton.SetActive(false);
//        doneButton.SetActive(false);
//        optionsPanel.SetActive(false);

//        // Hide feedback panels if assigned
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

//        // Connect events
//        Button nextBtn = nextButton.GetComponent<Button>();
//        if (nextBtn != null) nextBtn.onClick.AddListener(OnNextClicked);

//        Button doneBtn = doneButton.GetComponent<Button>();
//        if (doneBtn != null) doneBtn.onClick.AddListener(OnDoneClicked);

//        // Setup option buttons
//        SetupOptionButtons();
//    }

//    private void ShowCurrentContent()
//    {
//        // Hide all content panels
//        foreach (GameObject panel in contentPanels)
//        {
//            if (panel != null)
//                panel.SetActive(false);
//        }

//        // Show current panel
//        if (currentClueIndex < contentPanels.Length && contentPanels[currentClueIndex] != null)
//        {
//            contentPanels[currentClueIndex].SetActive(true);
//        }

//        // Update navigation buttons
//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

//        // Options only appear on last clue
//        if (optionsPanel != null)
//            optionsPanel.SetActive(isLastClue);

//        // Reset agent response flag
//        agentHasResponded = false;

//        // Hide navigation buttons until agent responds
//        if (nextButton != null) nextButton.SetActive(false);
//        if (doneButton != null) doneButton.SetActive(false);
//    }

//    public void TriggerAgent()
//    {
//        // Don't allow triggering again if already responded
//        if (agentHasResponded) return;

//        // Find LLM component if needed
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();

//        if (llmComponent != null && currentClueIndex < cluePrompts.Length)
//        {
//            string prompt = BuildAgentPrompt();
//            llmComponent.TextToLLM(prompt);
//        }
//        else
//        {
//            Debug.LogError("LLM component not found or clue index out of range");
//        }
//    }

//    private string BuildAgentPrompt()
//    {
//        string prompt = "You are an intelligent assistant helping the user guess a country based on its flag design. ";
//        prompt += "The user will tell you one clue at a time. Your job is to list 3-5 countries that match the clue. ";
//        prompt += "Do NOT guess the country until the 5th clue.\n\n";

//        prompt += "Important rules:\n";
//        prompt += "- Never say the final answer before clue 5.\n";
//        prompt += "- After clue 1, list up to 5 countries that have those colors.\n";
//        prompt += "- After clue 2, reduce the number based on pattern.\n";
//        prompt += "- After clue 3, reduce again if symbol is mentioned.\n";
//        prompt += "- Only after the final clue, guess one country.\n";
//        prompt += "- Be short and helpful.\n\n";

//        prompt += "Current clue: " + cluePrompts[currentClueIndex] + "\n";
//        prompt += "This is clue number " + (currentClueIndex + 1) + " out of " + cluePrompts.Length + ".\n\n";

//        if (currentClueIndex > 0)
//        {
//            prompt += "Previous clues:\n";
//            for (int i = 0; i < currentClueIndex; i++)
//            {
//                prompt += "- " + cluePrompts[i] + "\n";
//            }
//            prompt += "\n";
//        }

//        if (currentClueIndex == contentPanels.Length - 1)
//        {
//            prompt += "This is the final clue. Based on all the clues, confidently guess which country's flag is being described and briefly explain your reasoning.";
//        }
//        else
//        {
//            prompt += "Based on the clues so far, list 3-5 countries whose flags might match these descriptions.";
//        }

//        return prompt;
//    }

//    // Called from STT_Input_Controller when agent finishes speaking
//    public void OnAgentFinishedSpeaking()
//    {
//        agentHasResponded = true;

//        // Show appropriate navigation button
//        bool isLastClue = (currentClueIndex == contentPanels.Length - 1);

//        if (isLastClue)
//        {
//            // Show Done button and enable options
//            if (doneButton != null)
//            {
//                doneButton.SetActive(true);

//                // Make Done button inactive until an option is selected
//                Button doneBtn = doneButton.GetComponent<Button>();
//                if (doneBtn != null) doneBtn.interactable = false;
//            }
//        }
//        else
//        {
//            // Show Next button
//            if (nextButton != null)
//                nextButton.SetActive(true);
//        }
//    }

//    public void OnNextClicked()
//    {
//        // Only proceed if agent has responded
//        if (!agentHasResponded) return;

//        // Move to next clue
//        currentClueIndex++;
//        if (currentClueIndex >= contentPanels.Length)
//        {
//            currentClueIndex = contentPanels.Length - 1;
//        }

//        // Update UI
//        ShowCurrentContent();
//    }

//    public void OnDoneClicked()
//    {
//        // Only proceed if an option is selected
//        if (selectedOption == null) return;

//        // Check if correct answer using the CorrectAnswerMarker component
//        bool isCorrect = selectedOption.GetComponent<CorrectAnswerMarker>() != null;

//        // Show feedback
//        if (isCorrect)
//        {
//            Debug.Log("Correct answer!");
//            if (correctFeedbackPanel != null)
//                correctFeedbackPanel.SetActive(true);
//        }
//        else
//        {
//            Debug.Log("Incorrect answer!");
//            if (incorrectFeedbackPanel != null)
//                incorrectFeedbackPanel.SetActive(true);
//        }

//        // Hide options panel
//        if (optionsPanel != null)
//            optionsPanel.SetActive(false);

//        // Hide done button
//        if (doneButton != null)
//            doneButton.SetActive(false);

//        // Optionally reset after delay
//        StartCoroutine(ResetAfterDelay(3.0f));
//    }

//    private void SetupOptionButtons()
//    {
//        for (int i = 0; i < optionButtons.Length; i++)
//        {
//            GameObject button = optionButtons[i];
//            if (button != null)
//            {
//                // Add click event to each option button
//                Button btn = button.GetComponent<Button>();
//                if (btn != null)
//                {
//                    int index = i; // Capture for lambda
//                    btn.onClick.AddListener(() => OnOptionSelected(optionButtons[index]));
//                }
//            }
//        }
//    }

//    private void OnOptionSelected(GameObject option)
//    {
//        // Deselect previously selected option (visual feedback)
//        if (selectedOption != null)
//        {
//            // Reset visual state of previous selection
//            // For example, change background color or highlight state
//            SetButtonSelected(selectedOption, false);
//        }

//        // Set new selection
//        selectedOption = option;

//        // Visual feedback for selection
//        SetButtonSelected(selectedOption, true);

//        // Enable Done button
//        if (doneButton != null)
//        {
//            Button doneBtn = doneButton.GetComponent<Button>();
//            if (doneBtn != null) doneBtn.interactable = true;
//        }
//    }

//    private void SetButtonSelected(GameObject button, bool selected)
//    {
//        // Try to find visual elements to modify (works with Meta's UI)
//        // This depends on the exact structure of the TextTileButton

//        // Method 1: Try to find an Image component to change color
//        Image[] images = button.GetComponentsInChildren<Image>();
//        foreach (Image img in images)
//        {
//            // Skip the first image which is usually the base
//            if (img.transform == button.transform) continue;

//            // Change highlight color
//            if (selected)
//                img.color = new Color(0.2f, 0.8f, 0.2f); // Green highlight
//            else
//                img.color = Color.white; // Default
//        }

//        // Method 2: Try to find a Text/TMP component to change color
//        TextMeshProUGUI[] texts = button.GetComponentsInChildren<TextMeshProUGUI>();
//        foreach (TextMeshProUGUI text in texts)
//        {
//            if (selected)
//                text.color = Color.white; // White text on green
//            else
//                text.color = Color.black; // Default
//        }
//    }

//    private IEnumerator ResetAfterDelay(float delay)
//    {
//        yield return new WaitForSeconds(delay);

//        // Hide feedback panels
//        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
//        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);

//        // Reset for next question
//        ResetGame();
//    }

//    private void ResetGame()
//    {
//        // Reset state
//        currentClueIndex = 0;
//        agentHasResponded = false;
//        selectedOption = null;

//        // Reset option visuals
//        foreach (GameObject option in optionButtons)
//        {
//            if (option != null)
//                SetButtonSelected(option, false);
//        }

//        // Show first clue
//        ShowCurrentContent();
//    }

//    public void SelectOption(GameObject option)
//    {
//        OnOptionSelected(option);
//    }

//    public void ForceNextPanel()
//    {
//        Debug.Log("ForceNextPanel called - bypassing agent check");
//        // Force agent responded to true
//        agentHasResponded = true;
//        // Call next clicked directly
//        OnNextClicked();
//    }

//    private void Update()
//    {
//        // Debug key - press N to force panel change
//        if (Input.GetKeyDown(KeyCode.N))
//        {
//            Debug.Log("N key pressed - forcing next panel");
//            ForceNextPanel();
//        }
//    }

//}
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
    [SerializeField] private GameObject doneButton;

    [Header("Options")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject[] optionButtons;

    [Header("Feedback")]
    [SerializeField] private GameObject correctFeedbackPanel;
    [SerializeField] private GameObject incorrectFeedbackPanel;

    private int currentClueIndex = 0;
    private bool agentHasResponded = false;
    private GameObject selectedOption = null;
    private int totalCluesProvided = 0;
    private bool isProcessingOptionSelection = false; // Flag to prevent recursion

    private void Start()
    {
        ShowCurrentContent();
        nextButton.SetActive(false);
        doneButton.SetActive(false);
        optionsPanel.SetActive(false);

        if (correctFeedbackPanel != null) correctFeedbackPanel.SetActive(false);
        if (incorrectFeedbackPanel != null) incorrectFeedbackPanel.SetActive(false);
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
        if (doneButton != null) doneButton.SetActive(false);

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
            if (doneButton != null)
            {
                doneButton.SetActive(true);
                Toggle doneToggle = doneButton.GetComponentInChildren<Toggle>();
                if (doneToggle != null)
                {
                    doneToggle.interactable = (selectedOption != null);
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

    public void OnDoneClicked()
    {
        if (selectedOption == null)
        {
            Debug.LogWarning("OnDoneClicked called but no option selected");
            return;
        }

        Debug.Log("OnDoneClicked called with selected option: " + selectedOption.name);

        bool isCorrect = selectedOption.GetComponent<CorrectAnswerMarker>() != null;

        if (isCorrect)
        {
            Debug.Log("Correct answer!");
            if (correctFeedbackPanel != null)
                correctFeedbackPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Incorrect answer!");
            if (incorrectFeedbackPanel != null)
                incorrectFeedbackPanel.SetActive(true);
        }

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (doneButton != null)
            doneButton.SetActive(false);

        StartCoroutine(ResetAfterDelay(3.0f));
    }

    public void SelectOption(GameObject option)
    {
        // Prevent recursion
        if (isProcessingOptionSelection) return;
        isProcessingOptionSelection = true;

        Debug.Log("Option selected: " + option.name);

        if (selectedOption != null && selectedOption != option)
        {
            // Just update visuals, don't modify toggle state with listeners
            UpdateButtonVisuals(selectedOption, false);

            // Manually set the toggle state without triggering events
            Toggle previousToggle = selectedOption.GetComponent<Toggle>();
            if (previousToggle != null)
            {
                bool oldState = previousToggle.isOn;
                previousToggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.Off);
                previousToggle.isOn = false;
                previousToggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
            }
        }

        selectedOption = option;

        // Update visuals
        UpdateButtonVisuals(selectedOption, true);

        // Ensure toggle is on
        Toggle toggle = selectedOption.GetComponent<Toggle>();
        if (toggle != null && !toggle.isOn)
        {
            toggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.Off);
            toggle.isOn = true;
            toggle.onValueChanged.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
        }

        // Activate and enable the Done button when an option is selected
        if (doneButton != null)
        {
            doneButton.SetActive(true);
            Toggle doneToggle = doneButton.GetComponentInChildren<Toggle>();
            if (doneToggle != null)
            {
                doneToggle.interactable = true;
            }
        }

        isProcessingOptionSelection = false;
    }

    // Separate method just for updating visuals without touching toggle state
    private void UpdateButtonVisuals(GameObject button, bool selected)
    {
        if (button == null) return;

        // Update visuals
        Image[] images = button.GetComponentsInChildren<Image>();
        foreach (Image img in images)
        {
            if (img.transform == button.transform) continue;
            img.color = selected ? new Color(0.2f, 0.8f, 0.2f) : Color.white;
        }

        TextMeshProUGUI[] texts = button.GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI text in texts)
        {
            text.color = selected ? Color.white : Color.black;
        }
    }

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
        selectedOption = null;

        foreach (GameObject option in optionButtons)
        {
            if (option != null)
                UpdateButtonVisuals(option, false);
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
using UnityEngine;
using UnityEngine.UI;

public class AgentResponseDebugger : MonoBehaviour
{
    public FlagQuizManager flagQuizManager;
    public GameObject nextButton;

    void Start()
    {
        if (flagQuizManager == null)
            flagQuizManager = FindObjectOfType<FlagQuizManager>();

        // Find TTS component and add direct listener
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentSpeechCompleted;
            Debug.Log("Added direct speech completion listener");
        }
    }

    private void OnAgentSpeechCompleted()
    {
        Debug.Log("Agent finished speaking (direct listener)");

        // Force the agent response state
        if (flagQuizManager != null)
        {
            flagQuizManager.agentHasResponded = true;
            flagQuizManager.SetAgentBusyState(false);

            // Force an update of UI elements
            Invoke("ForceUpdateUI", 0.1f);
        }
    }

    private void ForceUpdateUI()
    {
        // Debug current state
        Debug.Log($"UI Update - ClueIndex: {flagQuizManager.currentClueIndex}, " +
                  $"AgentResponded: {flagQuizManager.agentHasResponded}, " +
                  $"AgentBusy: {flagQuizManager.GetAgentBusyState()}");

        // Force next button to show if needed
        if (flagQuizManager.currentClueIndex < 3 &&
            flagQuizManager.agentHasResponded &&
            !flagQuizManager.GetAgentBusyState())
        {
            if (nextButton != null)
            {
                nextButton.SetActive(true);
                Toggle nextToggle = nextButton.GetComponentInChildren<Toggle>();
                if (nextToggle != null)
                {
                    nextToggle.interactable = true;
                }
                Debug.Log("Forced next button to appear");
            }
        }
    }

    void OnDestroy()
    {
        // Clean up event listener
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentSpeechCompleted;
        }
    }
}
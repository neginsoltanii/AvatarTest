// ================================
// AvatarConversationManager.cs
// ================================
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarConversationManager : MonoBehaviour
{
    [SerializeField] private STT_OpenAI sttComponent;
    [SerializeField] private LLM_OpenAI llmComponent;
    [SerializeField] private TTS_OpenAI ttsComponent;
    [SerializeField] private Renderer avatarRenderer;

    private void Start()
    {
        if (sttComponent == null) sttComponent = GetComponent<STT_OpenAI>();
        if (llmComponent == null) llmComponent = GetComponent<LLM_OpenAI>();
        if (ttsComponent == null) ttsComponent = GetComponent<TTS_OpenAI>();
        if (avatarRenderer == null) avatarRenderer = GetComponent<Renderer>();

        if (llmComponent != null)
        {
            llmComponent.OnLLMResponseReceived += HandleLLMResponse;
            llmComponent.OnLLMError += HandleLLMError;

            if (ttsComponent != null)
            {
                llmComponent.ttsOpenAI = ttsComponent;
                ttsComponent.OnSpeechCompleted += HandleSpeechCompleted;

                //if (sttComponent != null)
                //{
                //    ttsComponent.OnSpeechCompleted -= sttComponent.HandleSpeechCompleted;
                //    ttsComponent.OnSpeechCompleted += sttComponent.HandleSpeechCompleted;
                //}
            }
        }

        Debug.Log("Avatar Conversation Manager initialized");
    }

    private void HandleLLMResponse(string response)
    {
        Debug.Log("LLM response handled by manager");
    }

    private void HandleLLMError(string error)
    {
        Debug.LogError("LLM error handled by manager: " + error);
        sttComponent?.HandleLLMError(error);
    }

    private void HandleSpeechCompleted()
    {
        Debug.Log("Speech completed, ready for new input");
        //sttComponent?.HandleLLMResponse("done");

        sttComponent?.HandleSpeechCompleted();
    }

    private void OnDestroy()
    {
        if (llmComponent != null)
        {
            llmComponent.OnLLMResponseReceived -= HandleLLMResponse;
            llmComponent.OnLLMError -= HandleLLMError;
        }
        if (ttsComponent != null)
        {
            ttsComponent.OnSpeechCompleted -= HandleSpeechCompleted;
            if (sttComponent != null)
                ttsComponent.OnSpeechCompleted -= sttComponent.HandleSpeechCompleted;
        }
    }
}


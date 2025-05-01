
//using TMPro;
//using UnityEngine;


//public interface I_STT
//{
//    void HandleLLMResponse(string response);
//    void HandleLLMError(string error);
//    void HandleSpeechCompleted();
//}


//public abstract class STT_OpenAI : MonoBehaviour, I_STT
//{
//    [Header("Common STT Settings")]
//    [SerializeField] protected LLM_OpenAI llmOpenAI;
//    [SerializeField] protected Renderer avatarRenderer;
//    [SerializeField] protected Color defaultColor = Color.white;
//    [SerializeField] protected Color recordingColor = Color.green;
//    [SerializeField] protected Color processingColor = Color.yellow;
//    //[SerializeField] protected TMPro.TextMeshPro stateText;
//    [SerializeField] protected TextMeshProUGUI stateText;

//    protected AI_WAV wavObject;
//    protected AudioSource audioSource;

//    protected enum ConversationState { Ready, Recording, Processing }
//    protected ConversationState currentState = ConversationState.Ready;

//    protected virtual void Start()
//    {
//        wavObject = GetComponent<AI_WAV>();
//        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
//        UpdateVisualState();

//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived += HandleLLMResponse;
//            llmOpenAI.OnLLMError += HandleLLMError;

//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted += HandleSpeechCompleted;
//            }
//        }
//    }

//    public void HandleLLMResponse(string response)
//    {
//        if (stateText != null)
//        {
//            stateText.text = "Responding...";
//        }
//    }

//    public void HandleLLMError(string error)
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    public void HandleSpeechCompleted()
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    protected void UpdateVisualState()
//    {
//        if (avatarRenderer?.material != null)
//        {
//            avatarRenderer.material.color = currentState switch
//            {
//                ConversationState.Recording => recordingColor,
//                ConversationState.Processing => processingColor,
//                _ => defaultColor
//            };
//        }

//        if (stateText != null)
//        {
//            stateText.text = currentState switch
//            {
//                ConversationState.Recording => "Listening...",
//                ConversationState.Processing => "Processing...",
//                _ => "Ready"
//            };
//        }
//    }

//    [System.Serializable]
//    public class SpeechToTextData { public string text; }
//}


//NEW
//using TMPro;
//using UnityEngine;

//public interface I_STT
//{
//    void HandleLLMResponse(string response);
//    void HandleLLMError(string error);
//    void HandleSpeechCompleted();
//}

//public abstract class STT_OpenAI : MonoBehaviour, I_STT
//{
//    [Header("Common STT Settings")]
//    [SerializeField] protected LLM_OpenAI llmOpenAI;
//    [SerializeField] protected Renderer avatarRenderer;
//    [SerializeField] protected Color defaultColor = Color.white;
//    [SerializeField] protected Color recordingColor = Color.green;
//    [SerializeField] protected Color processingColor = Color.yellow;
//    [SerializeField] protected TextMeshProUGUI stateText;

//    protected AI_WAV wavObject;
//    protected AudioSource audioSource;

//    protected enum ConversationState { Ready, Recording, Processing }
//    protected ConversationState currentState = ConversationState.Ready;

//    // Returns whether the agent is currently in a busy state
//    public bool IsAgentBusy()
//    {
//        return currentState != ConversationState.Ready ||
//               (llmOpenAI != null && llmOpenAI.IsProcessing) ||
//               (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);
//    }

//    protected virtual void Start()
//    {
//        wavObject = GetComponent<AI_WAV>();
//        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

//        UpdateVisualState();

//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived += HandleLLMResponse;
//            llmOpenAI.OnLLMError += HandleLLMError;

//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted += HandleSpeechCompleted;
//            }
//        }
//    }

//    public virtual void HandleLLMResponse(string response)
//    {
//        if (stateText != null)
//        {
//            stateText.text = "Responding...";
//        }
//    }

//    public virtual void HandleLLMError(string error)
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    public virtual void HandleSpeechCompleted()
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    protected virtual void UpdateVisualState()
//    {
//        if (avatarRenderer?.material != null)
//        {
//            avatarRenderer.material.color = currentState switch
//            {
//                ConversationState.Recording => recordingColor,
//                ConversationState.Processing => processingColor,
//                _ => defaultColor
//            };
//        }

//        if (stateText != null)
//        {
//            stateText.text = currentState switch
//            {
//                ConversationState.Recording => "Listening...",
//                ConversationState.Processing => "Processing...",
//                _ => "Ready"
//            };
//        }
//    }

//    protected virtual void OnDestroy()
//    {
//        // Unsubscribe from events
//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived -= HandleLLMResponse;
//            llmOpenAI.OnLLMError -= HandleLLMError;

//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted -= HandleSpeechCompleted;
//            }
//        }
//    }

//    [System.Serializable]
//    public class SpeechToTextData { public string text; }
//}


//using TMPro;
//using UnityEngine;
//public interface I_STT
//{
//    void HandleLLMResponse(string response);
//    void HandleLLMError(string error);
//    void HandleSpeechCompleted();
//}
//public abstract class STT_OpenAI : MonoBehaviour, I_STT
//{
//    [Header("Common STT Settings")]
//    [SerializeField] protected LLM_OpenAI llmOpenAI;
//    [SerializeField] protected Renderer avatarRenderer;
//    [SerializeField] protected Color defaultColor = Color.white;
//    [SerializeField] protected Color recordingColor = Color.green;
//    [SerializeField] protected Color processingColor = Color.yellow;
//    [SerializeField] protected TextMeshProUGUI stateText;
//    protected AI_WAV wavObject;
//    protected AudioSource audioSource;
//    protected enum ConversationState { Ready, Recording, Processing }
//    protected ConversationState currentState = ConversationState.Ready;
//    // Returns whether the agent is currently in a busy state
//    public bool IsAgentBusy()
//    {
//        return currentState != ConversationState.Ready ||
//               (llmOpenAI != null && llmOpenAI.IsProcessing) ||
//               (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);
//    }
//    protected virtual void Start()
//    {
//        wavObject = GetComponent<AI_WAV>();
//        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
//        UpdateVisualState();
//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived += HandleLLMResponse;
//            llmOpenAI.OnLLMError += HandleLLMError;
//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted += HandleSpeechCompleted;
//            }
//        }
//    }
//    public virtual void HandleLLMResponse(string response)
//    {
//        if (stateText != null)
//        {
//            stateText.text = "Responding...";
//        }
//    }
//    public virtual void HandleLLMError(string error)
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }
//    public virtual void HandleSpeechCompleted()
//    {
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }
//    protected virtual void UpdateVisualState()
//    {
//        if (avatarRenderer?.material != null)
//        {
//            avatarRenderer.material.color = currentState switch
//            {
//                ConversationState.Recording => recordingColor,
//                ConversationState.Processing => processingColor,
//                _ => defaultColor
//            };
//        }
//        if (stateText != null)
//        {
//            stateText.text = currentState switch
//            {
//                ConversationState.Recording => "Listening...",
//                ConversationState.Processing => "Processing...",
//                _ => "Ready"
//            };
//        }
//    }
//    protected virtual void OnDestroy()
//    {
//        // Unsubscribe from events
//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived -= HandleLLMResponse;
//            llmOpenAI.OnLLMError -= HandleLLMError;
//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted -= HandleSpeechCompleted;
//            }
//        }
//    }
//    [System.Serializable]
//    public class SpeechToTextData { public string text; }
//}


using TMPro;
using UnityEngine;

public interface I_STT
{
    void HandleLLMResponse(string response);
    void HandleLLMError(string error);
    void HandleSpeechCompleted();
}

public abstract class STT_OpenAI : MonoBehaviour, I_STT
{
    [Header("Common STT Settings")]
    [SerializeField] protected LLM_OpenAI llmOpenAI;
    [SerializeField] protected Renderer avatarRenderer;
    [SerializeField] protected Color defaultColor = Color.white;
    [SerializeField] protected Color recordingColor = Color.green;
    [SerializeField] protected Color processingColor = Color.yellow;
    [SerializeField] protected TextMeshProUGUI stateText;

    protected AI_WAV wavObject;
    protected AudioSource audioSource;

    protected enum ConversationState { Ready, Recording, Processing }
    protected ConversationState currentState = ConversationState.Ready;

    // Returns whether the agent is currently in a busy state
    public bool IsAgentBusy()
    {
        return currentState != ConversationState.Ready ||
               (llmOpenAI != null && llmOpenAI.IsProcessing) ||
               (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);
    }

    protected virtual void Start()
    {
        wavObject = GetComponent<AI_WAV>();
        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

        UpdateVisualState();

        if (llmOpenAI != null)
        {
            llmOpenAI.OnLLMResponseReceived += HandleLLMResponse;
            llmOpenAI.OnLLMError += HandleLLMError;

            if (llmOpenAI.ttsOpenAI != null)
            {
                llmOpenAI.ttsOpenAI.OnSpeechCompleted += HandleSpeechCompleted;
            }
        }
    }

    public virtual void HandleLLMResponse(string response)
    {
        if (stateText != null)
        {
            stateText.text = "Responding...";
        }
    }

    public virtual void HandleLLMError(string error)
    {
        currentState = ConversationState.Ready;
        UpdateVisualState();
    }

    public virtual void HandleSpeechCompleted()
    {
        currentState = ConversationState.Ready;
        UpdateVisualState();
    }

    protected virtual void UpdateVisualState()
    {
        if (avatarRenderer?.material != null)
        {
            avatarRenderer.material.color = currentState switch
            {
                ConversationState.Recording => recordingColor,
                ConversationState.Processing => processingColor,
                _ => defaultColor
            };
        }

        if (stateText != null)
        {
            stateText.text = currentState switch
            {
                ConversationState.Recording => "Listening...",
                ConversationState.Processing => "Processing...",
                _ => "Ready"
            };
        }
    }

    protected virtual void OnDestroy()
    {
        // Unsubscribe from events
        if (llmOpenAI != null)
        {
            llmOpenAI.OnLLMResponseReceived -= HandleLLMResponse;
            llmOpenAI.OnLLMError -= HandleLLMError;

            if (llmOpenAI.ttsOpenAI != null)
            {
                llmOpenAI.ttsOpenAI.OnSpeechCompleted -= HandleSpeechCompleted;
            }
        }
    }

    [System.Serializable]
    public class SpeechToTextData { public string text; }
}
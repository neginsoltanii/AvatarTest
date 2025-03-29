//// ================================
//// STT_OpenAI.cs
//// ================================
//using System;
//using System.Collections;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_OpenAI : MonoBehaviour
//{
//    [SerializeField] private string OPENAI_API_KEY;
//    const string STT_API_URI = "https://api.openai.com/v1/audio/transcriptions";

//    [SerializeField] private LLM_OpenAI llmOpenAI;
//    [SerializeField] private Renderer avatarRenderer;
//    [SerializeField] private TextMesh sttStateText;
//    [SerializeField] private Color defaultColor = Color.white;
//    [SerializeField] private Color recordingColor = Color.green;
//    [SerializeField] private Color processingColor = Color.yellow;

//    private AI_WAV wavObject;
//    private bool isRecording = false;

//    private enum ConversationState { Ready, Recording, Processing }
//    private ConversationState currentState = ConversationState.Ready;

//    private void Start()
//    {
//        wavObject = GetComponent<AI_WAV>();

//        if (llmOpenAI == null) llmOpenAI = GetComponent<LLM_OpenAI>();

//        if (llmOpenAI != null)
//        {
//            llmOpenAI.OnLLMResponseReceived += HandleLLMResponse;
//            llmOpenAI.OnLLMError += HandleLLMError;

//            if (llmOpenAI.ttsOpenAI != null)
//            {
//                llmOpenAI.ttsOpenAI.OnSpeechCompleted += HandleSpeechCompleted;
//            }
//        }

//        if (avatarRenderer == null)
//            avatarRenderer = GetComponent<Renderer>();

//        UpdateVisualState();
//    }

//    private void Update()
//    {
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            switch (currentState)
//            {
//                case ConversationState.Ready:
//                    StartSpeaking(); break;
//                case ConversationState.Recording:
//                    StopSpeaking(); break;
//                case ConversationState.Processing:
//                    Debug.Log("Still processing speech, please wait...");
//                    break;
//            }
//        }
//    }

//    private void StartSpeaking()
//    {
//        AudioSource aud = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
//        Debug.Log("Start recording");
//        aud.clip = Microphone.Start(null, false, 30, 16000);

//        currentState = ConversationState.Recording;
//        isRecording = true;
//        UpdateVisualState();
//    }

//    private void StopSpeaking()
//    {
//        Debug.Log("Stopping recording");
//        Microphone.End(null);

//        AudioSource aud = GetComponent<AudioSource>();
//        wavObject.ConvertClipToWav(aud.clip);

//        currentState = ConversationState.Processing;
//        isRecording = false;
//        UpdateVisualState();

//        StartCoroutine(STT());
//    }

//    IEnumerator STT()
//    {
//        WWWForm form = new WWWForm();
//        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
//        form.AddField("model", "whisper-1");

//        UnityWebRequest request = UnityWebRequest.Post(STT_API_URI, form);
//        request.SetRequestHeader("Authorization", "Bearer " + OPENAI_API_KEY);

//        yield return request.SendWebRequest();

//        if (request.result == UnityWebRequest.Result.Success)
//        {
//            var responseText = request.downloadHandler.text;
//            var sttResponse = JsonUtility.FromJson<SpeechToTextData>(responseText);

//            Debug.Log("Transcribed text: " + sttResponse.text);

//            if (llmOpenAI != null && !string.IsNullOrEmpty(sttResponse.text))
//            {
//                llmOpenAI.TextToLLM(sttResponse.text);
//            }
//            else
//            {
//                currentState = ConversationState.Ready;
//                UpdateVisualState();
//            }
//        }
//        else
//        {
//            Debug.LogError("OpenAI STT API Request failed: " + request.error);
//            Debug.LogError("Response: " + request.downloadHandler.text);
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//        }
//    }

//    [Serializable]
//    public class SpeechToTextData
//    {
//        public string text;
//    }

//    public void HandleLLMResponse(string response)
//    {
//        Debug.Log("LLM response received, waiting for TTS completion");
//        if (llmOpenAI.ttsOpenAI == null)
//        {
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//        }
//    }

//    public void HandleSpeechCompleted()
//    {
//        Debug.Log("✅ [STT] TTS completed, resetting to Ready state");
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    public void HandleLLMError(string error)
//    {
//        Debug.LogError("LLM error: " + error);
//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    private void UpdateVisualState()
//    {
//        if (avatarRenderer != null && avatarRenderer.material != null)
//        {
//            avatarRenderer.material.color = currentState switch
//            {
//                ConversationState.Recording => recordingColor,
//                ConversationState.Processing => processingColor,
//                _ => defaultColor
//            };
//        }

//        if (sttStateText != null)
//        {
//            sttStateText.text = $"STT: {currentState}";
//        }
//    }
//}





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

    protected AI_WAV wavObject;
    protected AudioSource audioSource;

    protected enum ConversationState { Ready, Recording, Processing }
    protected ConversationState currentState = ConversationState.Ready;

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

    public void HandleLLMResponse(string response) { }
    public void HandleLLMError(string error) { currentState = ConversationState.Ready; UpdateVisualState(); }
    public void HandleSpeechCompleted() { currentState = ConversationState.Ready; UpdateVisualState(); }

    protected void UpdateVisualState()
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
    }

    [System.Serializable]
    public class SpeechToTextData { public string text; }
}

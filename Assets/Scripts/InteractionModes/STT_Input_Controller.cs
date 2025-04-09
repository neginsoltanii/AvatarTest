//using UnityEngine;
//using UnityEngine.XR;
//using UnityEngine.Networking;
//using System.Collections;

//public class STT_Input_Controller : STT_OpenAI
//{
//    private bool wasButtonPressedLastFrame = false;

//    private void Update()
//    {
//        bool isBPressed = false;
//        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

//        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out isBPressed))
//        {
//            // Detect fresh press
//            if (isBPressed && !wasButtonPressedLastFrame)
//            {
//                if (currentState == ConversationState.Ready)
//                {
//                    StartSpeaking();
//                }
//                else if (currentState == ConversationState.Recording)
//                {
//                    StopSpeaking();
//                }
//            }

//            wasButtonPressedLastFrame = isBPressed;
//        }
//        else
//        {
//            wasButtonPressedLastFrame = false;
//        }
//    }

//    private void StartSpeaking()
//    {
//        audioSource.clip = Microphone.Start(null, false, 30, 16000);
//        currentState = ConversationState.Recording;
//        UpdateVisualState();
//    }

//    private void StopSpeaking()
//    {
//        Microphone.End(null);
//        wavObject.ConvertClipToWav(audioSource.clip);
//        currentState = ConversationState.Processing;
//        UpdateVisualState();
//        StartCoroutine(UploadAndTranscribe());
//    }

//    private IEnumerator UploadAndTranscribe()
//    {
//        WWWForm form = new WWWForm();
//        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
//        form.AddField("model", "whisper-1");

//        using UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form);
//        req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

//        yield return req.SendWebRequest();

//        if (req.result == UnityWebRequest.Result.Success)
//        {
//            var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);
//            if (!string.IsNullOrEmpty(stt.text)) llmOpenAI.TextToLLM(stt.text);
//        }

//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }
//}


using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Networking;
using System.Collections;

public class STT_Input_Controller : STT_OpenAI
{
    [SerializeField] private FlagQuizManager flagQuizManager; // Reference to our quiz manager
    private bool wasButtonPressedLastFrame = false;
    private bool isInQuizMode = true; // Flag to determine if we're in quiz or casual conversation mode

    protected override void Start()
    {
        base.Start(); // Call the base class Start method

        // Connect to TTS events for knowing when agent finishes speaking
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }
    }

    private void Update()
    {
        bool isBPressed = false;
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out isBPressed))
        {
            // Detect fresh press
            if (isBPressed && !wasButtonPressedLastFrame)
            {
                if (currentState == ConversationState.Ready)
                {
                    StartSpeaking();
                }
                else if (currentState == ConversationState.Recording)
                {
                    StopSpeaking();
                }
            }

            wasButtonPressedLastFrame = isBPressed;
        }
        else
        {
            wasButtonPressedLastFrame = false;
        }
    }

    private void StartSpeaking()
    {
        audioSource.clip = Microphone.Start(null, false, 30, 16000);
        currentState = ConversationState.Recording;
        UpdateVisualState();
    }

    private void StopSpeaking()
    {
        Microphone.End(null);
        wavObject.ConvertClipToWav(audioSource.clip);
        currentState = ConversationState.Processing;
        UpdateVisualState();
        StartCoroutine(UploadAndTranscribe());
    }

    private IEnumerator UploadAndTranscribe()
    {
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
        form.AddField("model", "whisper-1");

        using UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form);
        req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);

            if (!string.IsNullOrEmpty(stt.text))
            {
                // Log transcribed text
                Debug.Log("Transcribed: " + stt.text);

                // Always send the transcribed text directly to LLM
                llmOpenAI.TextToLLM(stt.text);

                // Optionally notify the quiz manager that the agent has been triggered
                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.TriggerAgent();
                }
            }
        }
        else
        {
            Debug.LogError("STT API Request failed: " + req.error);
        }

        currentState = ConversationState.Ready;
        UpdateVisualState();
    }

    // This handles the agent finishing speech
    private void OnAgentFinishedSpeaking()
    {
        // Notify the flag quiz manager that the agent has finished speaking
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
    }

    // Add method to toggle between quiz mode and casual conversation mode
    public void ToggleQuizMode(bool quizMode)
    {
        isInQuizMode = quizMode;
        Debug.Log("Quiz mode set to: " + isInQuizMode);
    }

    private void OnDestroy()
    {
        // Clean up event subscription
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
        }
    }
}
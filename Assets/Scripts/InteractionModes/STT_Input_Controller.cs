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

    private void Start()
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

                // Option 1: Let the quiz manager handle the agent triggering
                if (flagQuizManager != null)
                {
                    flagQuizManager.TriggerAgent();
                }
                // Option 2: Send the transcribed text directly to LLM (keeping original behavior)
                else
                {
                    llmOpenAI.TextToLLM(stt.text);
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

    // This handles the agent finishing speech without overriding
    private void OnAgentFinishedSpeaking()
    {
        // Notify the flag quiz manager that the agent has finished speaking
        if (flagQuizManager != null)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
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
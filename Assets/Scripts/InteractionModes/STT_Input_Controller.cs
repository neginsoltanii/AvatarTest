
//using UnityEngine;
//using UnityEngine.XR;
//using UnityEngine.Networking;
//using System.Collections;

//public class STT_Input_Controller : STT_OpenAI
//{
//    [SerializeField] private FlagQuizManager flagQuizManager; // Reference to our quiz manager
//    private bool wasButtonPressedLastFrame = false;
//    private bool isInQuizMode = true; // Flag to determine if we're in quiz or casual conversation mode

//    protected override void Start()
//    {
//        base.Start(); // Call the base class Start method

//        // Connect to TTS events for knowing when agent finishes speaking
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//        }
//    }

//    private void Update()
//    {
//        bool isBPressed = false;
//        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

//        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out isBPressed))
//        {
//            // Detect fresh press
//            if (isBPressed && !wasButtonPressedLastFrame)
//            {
//                // Only allow starting to speak if the agent is ready
//                // (not processing, not speaking, and in Ready state)
//                bool agentIsBusy = currentState == ConversationState.Processing ||
//                                  (llmOpenAI != null && llmOpenAI.IsProcessing) ||
//                                  (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);

//                if (currentState == ConversationState.Ready && !agentIsBusy)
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

//        //// Check if TTS is speaking and update FlagQuizManager
//        //if (flagQuizManager != null && isInQuizMode && llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        //{
//        //    bool isSpeaking = llmOpenAI.ttsOpenAI.IsSpeaking;
//        //    flagQuizManager.SetAgentSpeakingState(isSpeaking);

//        //    // Update state text if speaking
//        //    if (isSpeaking && stateText != null)
//        //    {
//        //        stateText.text = "Speaking...";
//        //    }
//        //}

//        // Check if agent is busy and update FlagQuizManager
//        if (flagQuizManager != null && isInQuizMode && llmOpenAI != null)
//        {
//            // Combined check for any busy state (processing or speaking)
//            bool isBusy = currentState == ConversationState.Processing ||
//                          llmOpenAI.IsProcessing ||
//                          (llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);

//            // Update the flag quiz manager with the busy state
//            flagQuizManager.SetAgentBusyState(isBusy);

//            // Update state text based on the specific state
//            if (stateText != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
//            {
//                stateText.text = "Speaking...";
//            }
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

//        // Notify the flag quiz manager that the agent is processing
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.SetAgentBusyState(true);
//        }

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

//            if (!string.IsNullOrEmpty(stt.text))
//            {
//                // Log transcribed text
//                Debug.Log("Transcribed: " + stt.text);

//                // Always send the transcribed text directly to LLM
//                llmOpenAI.TextToLLM(stt.text);

//                // Optionally notify the quiz manager that the agent has been triggered
//                if (flagQuizManager != null && isInQuizMode)
//                {
//                    flagQuizManager.TriggerAgent();
//                }
//            }
//        }
//        else
//        {
//            Debug.LogError("STT API Request failed: " + req.error);
//        }

//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//    }

//    // This handles the agent finishing speech
//    private void OnAgentFinishedSpeaking()
//    {
//        // Notify the flag quiz manager that the agent has finished speaking
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            //flagQuizManager.SetAgentSpeakingState(false);
//            flagQuizManager.OnAgentFinishedSpeaking();
//        }
//    }

//    // Add method to toggle between quiz mode and casual conversation mode
//    public void ToggleQuizMode(bool quizMode)
//    {
//        isInQuizMode = quizMode;
//        Debug.Log("Quiz mode set to: " + isInQuizMode);
//    }

//    private void OnDestroy()
//    {
//        // Clean up event subscription
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//        }
//    }
//}


//All panels should be correctly handle the agent busy state
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Networking;
using System.Collections;

public class STT_Input_Controller : STT_OpenAI
{
    [SerializeField] private FlagQuizManager flagQuizManager; // Reference to our quiz manager
    private bool wasButtonPressedLastFrame = false;
    private bool isInQuizMode = true; // Flag to determine if we're in quiz or casual conversation mode

    // Added state tracking
    private bool isProcessingInput = false;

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
                // Only allow starting to speak if the agent is ready
                if (currentState == ConversationState.Ready && !IsAgentBusy())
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

        // Check if agent is busy and update FlagQuizManager
        if (flagQuizManager != null && isInQuizMode)
        {
            bool isBusy = IsAgentBusy() || isProcessingInput;
            flagQuizManager.SetAgentBusyState(isBusy);

            // Update state text if speaking
            if (stateText != null && llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
            {
                stateText.text = "Speaking...";
            }
        }
    }

    private void StartSpeaking()
    {
        audioSource.clip = Microphone.Start(null, false, 30, 16000);
        currentState = ConversationState.Recording;
        isProcessingInput = true;

        UpdateVisualState();

        // Notify the flag quiz manager that the agent is busy
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }
    }

    private void StopSpeaking()
    {
        Microphone.End(null);
        wavObject.ConvertClipToWav(audioSource.clip);
        currentState = ConversationState.Processing;

        UpdateVisualState();

        // Notify the flag quiz manager that the agent is processing
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }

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
            // If there's an error, make sure we reset the processing state
            isProcessingInput = false;

            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(false);
            }
        }

        currentState = ConversationState.Ready;
        UpdateVisualState();
    }

    // Override base handler to ensure we track when LLM responds
    public override void HandleLLMResponse(string response)
    {
        base.HandleLLMResponse(response);

        // LLM has responded, but speech will follow
        // We keep isProcessingInput true until speech is complete

        // Make sure the flag quiz manager knows we're busy
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }
    }

    // Override base handler to ensure we track when errors occur
    public override void HandleLLMError(string error)
    {
        base.HandleLLMError(error);
        isProcessingInput = false;

        // Make sure to update the quiz manager
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(false);
        }
    }

    // Override base handler to properly track when speech is completed
    public override void HandleSpeechCompleted()
    {
        base.HandleSpeechCompleted();
        isProcessingInput = false;

        // Let the quiz manager know we're done with the entire process
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(false);
        }
    }

    // This handles the agent finishing speech
    private void OnAgentFinishedSpeaking()
    {
        isProcessingInput = false;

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

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // Clean up event subscription
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
        }
    }

    protected override void UpdateVisualState()
    {
        base.UpdateVisualState();

        // Additional notification to flag quiz manager after visual state update
        if (flagQuizManager != null && isInQuizMode)
        {
            bool isBusy = IsAgentBusy() || isProcessingInput;
            flagQuizManager.SetAgentBusyState(isBusy);
        }
    }
}
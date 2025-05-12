
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Networking;
using System.Collections;

public class STT_Input_Controller : STT_OpenAI
{
    [SerializeField] private FlagQuizManager flagQuizManager; 
    private bool wasButtonPressedLastFrame = false;

    // Added state tracking
    private bool isProcessingInput = false;

    protected override void Start()
    {
        base.Start();

        // For knowing when agent finishes speaking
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

        // Record activation start in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationStart();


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

        // Record activation end in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationEnd();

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

    //private IEnumerator UploadAndTranscribe()
    //{
    //    WWWForm form = new WWWForm();
    //    form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
    //    form.AddField("model", "whisper-1");

    //    using UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form);
    //    req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

    //    yield return req.SendWebRequest();

    //    if (req.result == UnityWebRequest.Result.Success)
    //    {
    //        var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);

    //        if (!string.IsNullOrEmpty(stt.text))
    //        {
    //            // Log transcribed text
    //            Debug.Log("Transcribed: " + stt.text);

    //            // Always send the transcribed text directly to LLM
    //            llmOpenAI.TextToLLM(stt.text);

    //            // Optionally notify the quiz manager that the agent has been triggered
    //            if (flagQuizManager != null && isInQuizMode)
    //            {
    //                flagQuizManager.TriggerAgent();
    //            }
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogError("STT API Request failed: " + req.error);
    //        // If there's an error, make sure we reset the processing state
    //        isProcessingInput = false;

    //        if (flagQuizManager != null && isInQuizMode)
    //        {
    //            flagQuizManager.SetAgentBusyState(false);
    //        }
    //    }

    //    currentState = ConversationState.Ready;
    //    UpdateVisualState();
    //}

    private IEnumerator UploadAndTranscribe()
    {
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
        form.AddField("model", "whisper-1");

        using (UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
        {
            req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);

                if (!string.IsNullOrEmpty(stt.text))
                {
                    // Log transcribed text
                    Debug.Log("Transcribed: " + stt.text);

                    // Record transcription in experiment controller
                    //if (experimentController != null)
                    //    experimentController.RecordTranscribedSpeech(stt.text);

                    // Get current clue number from FlagQuizManager
                    int currentClue = flagQuizManager != null ? flagQuizManager.currentClueIndex + 1 : 1;

                    // Record transcription with clue number
                    if (experimentController != null)
                        experimentController.RecordTranscribedSpeech(stt.text, currentClue);

                    // Send the transcribed text to LLM
                    llmOpenAI.TextToLLM(stt.text);

                    // Notify the quiz manager that the agent has been triggered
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
    }

    //// Override base handler to ensure we track when LLM responds
    //public override void HandleLLMResponse(string response)
    //{
    //    base.HandleLLMResponse(response);

    //    // To ensure the flag quiz manager knows we're busy
    //    if (flagQuizManager != null && isInQuizMode)
    //    {
    //        flagQuizManager.SetAgentBusyState(true);
    //    }
    //}

    public override void HandleLLMResponse(string response)
    {
        base.HandleLLMResponse(response);

        // Get current clue number from FlagQuizManager
        int currentClue = flagQuizManager != null ? flagQuizManager.currentClueIndex + 1 : 1;

        // Record LLM response with clue number
        if (experimentController != null)
            experimentController.RecordLLMResponse(response, currentClue);
        // To ensure the flag quiz manager knows we're busy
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
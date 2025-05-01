using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_EyeGaze : STT_OpenAI
{
    [Header("Eye Gaze Settings")]
    [SerializeField] private float gazeActivationTime = 1.0f; // Time to look before recording starts
    [SerializeField] private float silenceThreshold = 3.0f; // Seconds of silence before ending recording
    [SerializeField] private float cooldownAfterResponse = 3.0f; // Time after response before accepting new gaze
    [SerializeField] private float initialSilenceGrace = 0.5f; // Grace period after starting recording
    [SerializeField] private float audioThreshold = 0.01f; // Sound level threshold to detect speech

    [Header("Flag Quiz Integration")]
    [SerializeField] private FlagQuizManager flagQuizManager; // Reference to quiz manager
    [SerializeField] private bool isInQuizMode = true; // Flag for quiz mode

    // Visual feedback for debugging without console
    [SerializeField] private GameObject gazeTimerIndicator;
    [SerializeField] private GameObject silenceIndicator;
    [SerializeField] private GameObject stateIndicator;

    // Private state variables
    private bool isLookingAtAvatar = false;
    private float gazeTimer = 0f;
    private float silenceTimer = 0f;
    private float cooldownTimer = 0f;
    private float recordingTimer = 0f; // Track how long we've been recording
    private bool isCoolingDown = false;
    private float[] micSampleBuffer = new float[64]; // For detecting audio levels

    // Added state tracking for quiz integration
    private bool isProcessingInput = false;

    protected override void Start()
    {
        base.Start();

        // Make sure avatar has required components
        if (avatarRenderer != null)
        {
            GameObject avatarObject = avatarRenderer.gameObject;

            // Add EyeInteractable if needed
            if (avatarObject.GetComponent<EyeInteractable>() == null)
            {
                avatarObject.AddComponent<EyeInteractable>();
                Debug.Log("Added EyeInteractable component to avatar");
            }

            // Add Rigidbody if needed
            if (avatarObject.GetComponent<Rigidbody>() == null)
            {
                Rigidbody rb = avatarObject.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
                Debug.Log("Added Rigidbody component to avatar");
            }

            // Add Collider if needed
            if (avatarObject.GetComponent<Collider>() == null)
            {
                if (avatarObject.name.ToLower().Contains("sphere"))
                {
                    avatarObject.AddComponent<SphereCollider>();
                    Debug.Log("Added SphereCollider to avatar");
                }
                else
                {
                    avatarObject.AddComponent<BoxCollider>();
                    Debug.Log("Added BoxCollider to avatar");
                }
            }
        }

        // Create visual indicators for debugging
        CreateVisualIndicators();

        // Subscribe to the speech completed event
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }
    }

    private void CreateVisualIndicators()
    {
        // Create gaze timer indicator
        if (gazeTimerIndicator == null)
        {
            gazeTimerIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gazeTimerIndicator.name = "GazeTimerIndicator";
            gazeTimerIndicator.transform.position = new Vector3(0.3f, 1.5f, 0.5f);
            gazeTimerIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
            gazeTimerIndicator.GetComponent<Collider>().enabled = false;
            gazeTimerIndicator.GetComponent<Renderer>().material.color = Color.yellow;
        }

        // Create silence indicator
        if (silenceIndicator == null)
        {
            silenceIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            silenceIndicator.name = "SilenceIndicator";
            silenceIndicator.transform.position = new Vector3(0.3f, 1.7f, 0.5f);
            silenceIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
            silenceIndicator.GetComponent<Collider>().enabled = false;
            silenceIndicator.GetComponent<Renderer>().material.color = Color.red;
        }

        // Create state indicator
        if (stateIndicator == null)
        {
            stateIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            stateIndicator.name = "StateIndicator";
            stateIndicator.transform.position = new Vector3(-0.3f, 1.5f, 0.5f);
            stateIndicator.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            stateIndicator.GetComponent<Collider>().enabled = false;

            // Use state colors from STT_OpenAI
            UpdateStateIndicator();
        }
    }

    private void Update()
    {
        // Update the flag quiz manager with current agent state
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

        // Handle cooldown after response finished
        if (isCoolingDown)
        {
            cooldownTimer += Time.deltaTime;
            UpdateCooldownIndicator();

            if (cooldownTimer >= cooldownAfterResponse)
            {
                isCoolingDown = false;
                cooldownTimer = 0f;
            }
            return;
        }

        // Skip if we're processing or avatar is speaking
        if (currentState == ConversationState.Processing ||
            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            // Reset gaze timer when avatar is unavailable
            if (gazeTimer > 0) gazeTimer = 0f;

            // Update visual indicators
            UpdateGazeTimerIndicator();
            UpdateStateIndicator();
            return;
        }

        // Check if recording is active - monitor for silence
        if (currentState == ConversationState.Recording)
        {
            recordingTimer += Time.deltaTime; // Increment recording timer

            // Only check for silence after initial grace period
            if (recordingTimer > initialSilenceGrace)
            {
                CheckForSilence();
            }

            UpdateSilenceIndicator();
        }

        // Check if looking at avatar
        if (avatarRenderer != null)
        {
            EyeInteractable interactable = avatarRenderer.gameObject.GetComponent<EyeInteractable>();
            if (interactable != null)
            {
                if (interactable.IsHovered)
                {
                    // Looking at avatar
                    if (!isLookingAtAvatar)
                    {
                        isLookingAtAvatar = true;
                        gazeTimer = 0f;
                    }

                    // Accumulate gaze time
                    gazeTimer += Time.deltaTime;

                    // Only start recording if agent isn't busy and we're in the Ready state
                    if (currentState == ConversationState.Ready && !IsAgentBusy() && gazeTimer >= gazeActivationTime)
                    {
                        StartSpeaking();
                    }
                }
                else
                {
                    // Looking away
                    if (isLookingAtAvatar)
                    {
                        isLookingAtAvatar = false;
                        gazeTimer = 0f;

                        // No longer automatically stop recording when looking away
                    }
                }
            }
            else
            {
                Debug.LogWarning("Avatar does not have EyeInteractable component attached!");
            }
        }

        // Update visual indicators
        UpdateGazeTimerIndicator();
        UpdateStateIndicator();
    }

    private void CheckForSilence()
    {
        if (!Microphone.IsRecording(null)) return;

        // Get current audio levels
        audioSource.GetOutputData(micSampleBuffer, 0);

        // Calculate RMS (root mean square) audio level
        float rms = 0f;
        for (int i = 0; i < micSampleBuffer.Length; i++)
        {
            rms += micSampleBuffer[i] * micSampleBuffer[i];
        }
        rms = Mathf.Sqrt(rms / micSampleBuffer.Length);

        // Use audio threshold to detect silence
        if (rms < audioThreshold)
        {
            silenceTimer += Time.deltaTime;

            // Show silence detection working
            if (silenceIndicator != null)
            {
                float height = Mathf.Clamp01(silenceTimer / silenceThreshold) * 0.2f;
                silenceIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);

                Renderer renderer = silenceIndicator.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.Lerp(Color.red, Color.white, silenceTimer / silenceThreshold);
                }
            }

            // Stop recording after sustained silence
            if (silenceTimer >= silenceThreshold)
            {
                StopSpeaking();
            }
        }
        else
        {
            // Reset silence timer when sound is detected
            silenceTimer = 0f;

            // Reset silence indicator
            if (silenceIndicator != null)
            {
                silenceIndicator.transform.localScale = new Vector3(0.02f, 0f, 0.02f);
            }
        }
    }

    private void UpdateGazeTimerIndicator()
    {
        if (gazeTimerIndicator == null) return;

        // Only show when in Ready state
        if (currentState != ConversationState.Ready)
        {
            gazeTimerIndicator.SetActive(false);
            return;
        }

        gazeTimerIndicator.SetActive(true);

        // Scale height based on gaze timer
        float normalizedTimer = Mathf.Clamp01(gazeTimer / gazeActivationTime);
        float height = normalizedTimer * 0.2f; // Max height of 0.2 units

        gazeTimerIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);

        // Change color based on progress
        Renderer renderer = gazeTimerIndicator.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.Lerp(Color.yellow, Color.green, normalizedTimer);
        }
    }

    private void UpdateSilenceIndicator()
    {
        if (silenceIndicator == null) return;

        // Only show when recording
        silenceIndicator.SetActive(currentState == ConversationState.Recording);
    }

    private void UpdateCooldownIndicator()
    {
        if (stateIndicator == null) return;

        // Pulse the indicator during cooldown
        if (isCoolingDown)
        {
            float pulse = Mathf.PingPong(Time.time * 3, 1);
            stateIndicator.transform.localScale = Vector3.one * (0.05f + pulse * 0.05f);

            Renderer renderer = stateIndicator.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.Lerp(Color.blue, Color.cyan, pulse);
            }
        }
        else
        {
            stateIndicator.transform.localScale = Vector3.one * 0.1f;
        }
    }

    private void UpdateStateIndicator()
    {
        if (stateIndicator == null) return;

        Renderer renderer = stateIndicator.GetComponent<Renderer>();
        if (renderer == null) return;

        // Use STT_OpenAI color states
        switch (currentState)
        {
            case ConversationState.Ready:
                renderer.material.color = defaultColor;
                break;
            case ConversationState.Recording:
                renderer.material.color = recordingColor;
                break;
            case ConversationState.Processing:
                renderer.material.color = processingColor;
                break;
        }

        // If avatar is speaking, use blue
        if (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
        {
            renderer.material.color = Color.blue;
        }
    }

    private void StartSpeaking()
    {
        if (currentState != ConversationState.Ready) return;

        // Reset timers before starting
        silenceTimer = 0f;
        recordingTimer = 0f;

        // Set processing flag for flag quiz manager
        isProcessingInput = true;

        // Notify the flag quiz manager that the agent is busy
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }

        // Start recording
        audioSource.clip = Microphone.Start(null, false, 30, 16000);
        currentState = ConversationState.Recording;
        UpdateVisualState();
    }

    private void StopSpeaking()
    {
        if (currentState != ConversationState.Recording) return;

        Microphone.End(null);

        if (audioSource.clip != null && audioSource.clip.length > 0)
        {
            // Check if we recorded long enough to be valid
            if (recordingTimer > 0.5f)
            {
                wavObject.ConvertClipToWav(audioSource.clip);
                currentState = ConversationState.Processing;
                UpdateVisualState();

                // Notify the flag quiz manager that we're processing
                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.SetAgentBusyState(true);
                }

                StartCoroutine(UploadAndTranscribe());
            }
            else
            {
                // Too short, just reset
                currentState = ConversationState.Ready;
                isProcessingInput = false;
                UpdateVisualState();

                // Notify the flag quiz manager that we're no longer busy
                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.SetAgentBusyState(false);
                }
            }
        }
        else
        {
            currentState = ConversationState.Ready;
            isProcessingInput = false;
            UpdateVisualState();

            // Notify the flag quiz manager that we're no longer busy
            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(false);
            }
        }

        // Reset timers
        silenceTimer = 0f;
        recordingTimer = 0f;
    }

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
                    Debug.Log("Transcribed: " + stt.text);

                    // Send to LLM
                    llmOpenAI.TextToLLM(stt.text);

                    // Notify the flag quiz manager that the agent has been triggered
                    if (flagQuizManager != null && isInQuizMode)
                    {
                        flagQuizManager.TriggerAgent();
                    }
                }
                else
                {
                    Debug.LogWarning("Empty transcription result");
                    currentState = ConversationState.Ready;
                    isProcessingInput = false;
                    UpdateVisualState();

                    // Notify the flag quiz manager that we're no longer busy
                    if (flagQuizManager != null && isInQuizMode)
                    {
                        flagQuizManager.SetAgentBusyState(false);
                    }
                }
            }
            else
            {
                Debug.LogError("STT API Request failed: " + req.error);
                currentState = ConversationState.Ready;
                isProcessingInput = false;
                UpdateVisualState();

                // Notify the flag quiz manager that we're no longer busy
                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.SetAgentBusyState(false);
                }
            }
        }
    }

    // Override base handler to ensure we track when LLM responds
    public override void HandleLLMResponse(string response)
    {
        base.HandleLLMResponse(response);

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

    // Handle when agent finishes speaking
    private void OnAgentFinishedSpeaking()
    {
        isProcessingInput = false;

        // Start cooldown period
        isCoolingDown = true;
        cooldownTimer = 0f;

        // Notify the flag quiz manager that the agent has finished speaking
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
    }

    // Add method to toggle quiz mode
    public void ToggleQuizMode(bool quizMode)
    {
        isInQuizMode = quizMode;
        Debug.Log("Quiz mode set to: " + isInQuizMode);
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

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // Unsubscribe from events
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
        }

        // Clean up visual indicators
        if (gazeTimerIndicator != null) Destroy(gazeTimerIndicator);
        if (silenceIndicator != null) Destroy(silenceIndicator);
        if (stateIndicator != null) Destroy(stateIndicator);
    }
}




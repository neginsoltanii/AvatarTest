
//using System.Collections;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_Input_VoiceActivation : STT_OpenAI
//{
//    [Header("Voice Activation Settings")]
//    [SerializeField] private float activationDbThreshold = -40f; // dB threshold for voice activation
//    [SerializeField] private float maxRecordingTime = 30.0f;

//    [Header("Speech Detection Settings")]
//    [SerializeField] private float speechStartTimeout = 5.0f;
//    [SerializeField] private float speechDbThreshold = -40f; // dB threshold for speech detection

//    [Header("Silence Detection Settings")]
//    [SerializeField] private float silenceDbThreshold = -50f; // dB threshold for silence
//    [SerializeField] private float silenceDuration = 2.0f; // How long silence before stopping
//    [SerializeField] private int sampleWindow = 128; // Sample window for volume detection

//    [Header("Debug")]
//    [SerializeField] private bool showDebugLogs = true;

//    [Header("Flag Quiz Integration")]
//    [SerializeField] private FlagQuizManager flagQuizManager;
//    //[SerializeField] private bool isInQuizMode = true;

//    // State variables
//    private bool isListeningForVoice = false;
//    private bool isProcessingInput = false;
//    private float silenceTimer = 0f;
//    private float recordingTimer = 0f;
//    private float speechStartTimer = 0f;
//    private AudioClip listeningClip;

//    // Speech detection state
//    private bool speechDetected = false;
//    private float lastVolumeDb = -100f;
//    private Coroutine recordingCoroutine;

//    protected override void Start()
//    {
//        base.Start();
//        StartListeningForVoice();

//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//        }
//    }

//    private void Update()
//    {
//        // Update flag quiz manager state
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            bool isBusy = IsAgentBusy() || isProcessingInput;
//            flagQuizManager.SetAgentBusyState(isBusy);

//            if (stateText != null && llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
//            {
//                stateText.text = "Speaking...";
//            }
//        }

//        // Skip if processing or avatar is speaking
//        if (currentState == ConversationState.Processing ||
//            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
//        {
//            if (isListeningForVoice)
//                StopListeningForVoice();
//            return;
//        }

//        // Start listening if not already listening
//        if (!isListeningForVoice && currentState == ConversationState.Ready)
//        {
//            StartListeningForVoice();
//        }

//        // Check for voice activation
//        if (isListeningForVoice && currentState == ConversationState.Ready)
//        {
//            CheckForVoiceActivation();
//        }
//    }

//    private float GetMicrophoneVolumeDb(AudioClip clip)
//    {
//        if (clip == null) return -100f;

//        float levelMax = 0;
//        float[] waveData = new float[sampleWindow];

//        int micPosition = Microphone.GetPosition(null) - (sampleWindow + 1);
//        if (micPosition < 0) return -100f;

//        clip.GetData(waveData, micPosition);

//        // Getting a peak on the samples
//        for (int i = 0; i < sampleWindow; i++)
//        {
//            float wavePeak = waveData[i] * waveData[i];
//            if (levelMax < wavePeak)
//            {
//                levelMax = wavePeak;
//            }
//        }

//        // Convert to decibels
//        float db = 20 * Mathf.Log10(Mathf.Sqrt(levelMax));

//        return float.IsNegativeInfinity(db) ? -100f : db;
//    }

//    private IEnumerator RecordingCoroutine()
//    {
//        // Wait a frame to ensure microphone has started
//        yield return new WaitForSeconds(0.1f);

//        while (currentState == ConversationState.Recording)
//        {
//            recordingTimer += Time.deltaTime;
//            speechStartTimer += Time.deltaTime;

//            // Check max recording time
//            if (recordingTimer >= maxRecordingTime)
//            {
//                if (showDebugLogs) Debug.Log("Max recording time reached - stopping recording");
//                StopRecording();
//                yield break;
//            }

//            // Get current volume in dB
//            lastVolumeDb = GetMicrophoneVolumeDb(audioSource.clip);

//            if (showDebugLogs && Time.frameCount % 10 == 0) // Log every 10 frames
//            {
//                Debug.Log($"Volume: {lastVolumeDb:F1} dB, Speech: {speechDetected}, SilenceTimer: {silenceTimer:F2}");
//            }

//            // Check for speech
//            if (lastVolumeDb > speechDbThreshold)
//            {
//                if (!speechDetected)
//                {
//                    if (showDebugLogs) Debug.Log($"Speech detected at {lastVolumeDb:F1} dB");
//                    speechDetected = true;
//                }
//                silenceTimer = 0f; // Reset silence timer when speech detected
//            }
//            else if (lastVolumeDb < silenceDbThreshold && speechDetected)
//            {
//                // Silence detected after speech
//                silenceTimer += Time.deltaTime;

//                if (silenceTimer >= silenceDuration)
//                {
//                    if (showDebugLogs) Debug.Log($"Silence threshold reached after {recordingTimer:F1}s of recording");
//                    StopRecording();
//                    yield break;
//                }
//            }

//            // Check for speech start timeout
//            if (!speechDetected && speechStartTimer >= speechStartTimeout)
//            {
//                if (showDebugLogs) Debug.Log("Speech start timeout reached - stopping recording");
//                StopRecording();
//                yield break;
//            }

//            yield return null;
//        }
//    }

//    private void StartListeningForVoice()
//    {
//        if (isListeningForVoice) return;

//        listeningClip = Microphone.Start(null, true, 10, 44100);
//        isListeningForVoice = true;
//        if (showDebugLogs) Debug.Log("Started listening for voice activation");
//    }

//    private void StopListeningForVoice()
//    {
//        if (!isListeningForVoice) return;

//        if (Microphone.IsRecording(null) && currentState != ConversationState.Recording)
//            Microphone.End(null);

//        isListeningForVoice = false;
//        if (showDebugLogs) Debug.Log("Stopped listening for voice");
//    }

//    private void CheckForVoiceActivation()
//    {
//        if (!isListeningForVoice || listeningClip == null) return;

//        float volumeDb = GetMicrophoneVolumeDb(listeningClip);

//        if (showDebugLogs && Time.frameCount % 60 == 0)
//        {
//            Debug.Log($"Listening volume: {volumeDb:F1} dB (activation threshold: {activationDbThreshold:F1} dB)");
//        }

//        if (volumeDb > activationDbThreshold && currentState == ConversationState.Ready)
//        {
//            StopListeningForVoice();
//            StartRecording();
//        }
//    }

//    private void StartRecording()
//    {
//        if (currentState != ConversationState.Ready) return;

//        // Reset all timers and states
//        silenceTimer = 0f;
//        recordingTimer = 0f;
//        speechStartTimer = 0f;
//        speechDetected = false;
//        lastVolumeDb = -100f;

//        isProcessingInput = true;

//        // Notify the flag quiz manager that the agent is busy
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.SetAgentBusyState(true);
//        }

//        // Start the microphone
//        audioSource.clip = Microphone.Start(null, true, (int)maxRecordingTime, 44100);
//        currentState = ConversationState.Recording;
//        UpdateVisualState();

//        // Start the recording coroutine
//        if (recordingCoroutine != null)
//        {
//            StopCoroutine(recordingCoroutine);
//        }
//        recordingCoroutine = StartCoroutine(RecordingCoroutine());

//        if (showDebugLogs) Debug.Log("Started recording - voice detected");
//    }

//    private void StopRecording()
//    {
//        if (currentState != ConversationState.Recording) return;

//        // Stop the recording coroutine
//        if (recordingCoroutine != null)
//        {
//            StopCoroutine(recordingCoroutine);
//            recordingCoroutine = null;
//        }

//        Microphone.End(null);

//        if (audioSource.clip != null && audioSource.clip.length > 0)
//        {
//            if (showDebugLogs) Debug.Log($"Stopping recording after {recordingTimer:F1}s");

//            wavObject.ConvertClipToWav(audioSource.clip);
//            currentState = ConversationState.Processing;
//            UpdateVisualState();

//            // Notify the flag quiz manager that we're processing
//            if (flagQuizManager != null && isInQuizMode)
//            {
//                flagQuizManager.SetAgentBusyState(true);
//            }

//            StartCoroutine(ProcessAudio());
//        }
//        else
//        {
//            if (showDebugLogs) Debug.Log("No audio recorded");
//            currentState = ConversationState.Ready;
//            isProcessingInput = false;
//            UpdateVisualState();

//            // Notify the flag quiz manager that we're no longer busy
//            if (flagQuizManager != null && isInQuizMode)
//            {
//                flagQuizManager.SetAgentBusyState(false);
//            }

//            StartListeningForVoice();
//        }

//        // Reset timers
//        silenceTimer = 0f;
//        recordingTimer = 0f;
//        speechStartTimer = 0f;
//        speechDetected = false;
//    }

//    private IEnumerator ProcessAudio()
//    {
//        WWWForm form = new WWWForm();
//        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
//        form.AddField("model", "whisper-1");

//        using (UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
//        {
//            req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

//            yield return req.SendWebRequest();

//            if (req.result == UnityWebRequest.Result.Success)
//            {
//                var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);

//                if (!string.IsNullOrEmpty(stt.text))
//                {
//                    if (showDebugLogs) Debug.Log("Transcribed: " + stt.text);

//                    // Send to LLM
//                    llmOpenAI.TextToLLM(stt.text);

//                    // Notify the flag quiz manager that the agent has been triggered
//                    if (flagQuizManager != null && isInQuizMode)
//                    {
//                        flagQuizManager.TriggerAgent();
//                    }
//                }
//                else
//                {
//                    if (showDebugLogs) Debug.LogWarning("Empty transcription result");
//                    currentState = ConversationState.Ready;
//                    isProcessingInput = false;
//                    UpdateVisualState();

//                    // Notify the flag quiz manager that we're no longer busy
//                    if (flagQuizManager != null && isInQuizMode)
//                    {
//                        flagQuizManager.SetAgentBusyState(false);
//                    }

//                    StartListeningForVoice();
//                }
//            }
//            else
//            {
//                Debug.LogError("Error in STT request: " + req.error);
//                currentState = ConversationState.Ready;
//                isProcessingInput = false;
//                UpdateVisualState();

//                // Notify the flag quiz manager that we're no longer busy
//                if (flagQuizManager != null && isInQuizMode)
//                {
//                    flagQuizManager.SetAgentBusyState(false);
//                }

//                StartListeningForVoice();
//            }
//        }

//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//        StartListeningForVoice();
//    }

//    // Override base handler to ensure we track when LLM responds
//    public override void HandleLLMResponse(string response)
//    {
//        base.HandleLLMResponse(response);

//        // Make sure the flag quiz manager knows we're busy
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.SetAgentBusyState(true);
//        }
//    }

//    // Override base handler to ensure we track when errors occur
//    public override void HandleLLMError(string error)
//    {
//        base.HandleLLMError(error);
//        isProcessingInput = false;

//        // Make sure to update the quiz manager
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.SetAgentBusyState(false);
//        }
//    }

//    // Override base handler to properly track when speech is completed
//    public override void HandleSpeechCompleted()
//    {
//        base.HandleSpeechCompleted();
//        isProcessingInput = false;

//        // Let the quiz manager know we're done with the entire process
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.SetAgentBusyState(false);
//        }
//    }

//    private void OnAgentFinishedSpeaking()
//    {
//        isProcessingInput = false;

//        // Notify the flag quiz manager that the agent has finished speaking
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            flagQuizManager.OnAgentFinishedSpeaking();
//        }

//        // Voice activated doesn't use cooldown, just restart listening
//        StartListeningForVoice();
//    }

//    // Add method to toggle between quiz mode and casual conversation mode
//    //public void ToggleQuizMode(bool quizMode)
//    //{
//    //    isInQuizMode = quizMode;
//    //    if (showDebugLogs) Debug.Log("Quiz mode set to: " + isInQuizMode);
//    //}

//    protected override void UpdateVisualState()
//    {
//        base.UpdateVisualState();

//        // Additional notification to flag quiz manager after visual state update
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            bool isBusy = IsAgentBusy() || isProcessingInput;
//            flagQuizManager.SetAgentBusyState(isBusy);
//        }
//    }

//    protected override void OnDestroy()
//    {
//        base.OnDestroy();

//        if (recordingCoroutine != null)
//        {
//            StopCoroutine(recordingCoroutine);
//        }

//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//        }

//        if (Microphone.IsRecording(null))
//            Microphone.End(null);
//    }
//}


using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_VoiceActivation : STT_OpenAI
{
    [Header("Voice Activation Settings")]
    [SerializeField] private float activationDbThreshold = -40f; // dB threshold for voice activation
    [SerializeField] private float maxRecordingTime = 30.0f;

    [Header("Speech Detection Settings")]
    [SerializeField] private float speechStartTimeout = 5.0f;
    [SerializeField] private float speechDbThreshold = -40f; // dB threshold for speech detection

    [Header("Silence Detection Settings")]
    [SerializeField] private float silenceDbThreshold = -50f; // dB threshold for silence
    [SerializeField] private float silenceDuration = 2.0f; // How long silence before stopping
    [SerializeField] private int sampleWindow = 128; // Sample window for volume detection

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    [Header("Flag Quiz Integration")]
    [SerializeField] private FlagQuizManager flagQuizManager;

    // State variables
    private bool isListeningForVoice = false;
    private bool isProcessingInput = false;
    private float silenceTimer = 0f;
    private float recordingTimer = 0f;
    private float speechStartTimer = 0f;
    private AudioClip listeningClip;

    // Speech detection state
    private bool speechDetected = false;
    private float lastVolumeDb = -100f;
    private Coroutine recordingCoroutine;

    // Cooldown timer to prevent interruption
    private float cooldownTimer = 0f;
    private float cooldownDuration = 0.5f; // Short cooldown after agent finishes speaking

    protected override void Start()
    {
        base.Start();

        // Initially start listening if we're not busy
        if (!IsAgentBusy())
        {
            StartListeningForVoice();
        }

        // Connect to speech completion event
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }
    }

    private void Update()
    {
        // Update flag quiz manager state
        if (flagQuizManager != null && isInQuizMode)
        {
            bool isBusy = IsAgentBusy() || isProcessingInput;
            flagQuizManager.SetAgentBusyState(isBusy);

            if (stateText != null && llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
            {
                stateText.text = "Speaking...";
            }
        }

        // Handle cooldown after speech completion
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        // Check if agent is busy (processing or speaking)
        bool agentIsBusy = currentState == ConversationState.Processing ||
            (llmOpenAI?.IsProcessing ?? false) ||
            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);

        // Skip if processing or avatar is speaking
        if (agentIsBusy)
        {
            if (isListeningForVoice)
            {
                if (showDebugLogs) Debug.Log("Agent is busy, stopping voice listening");
                StopListeningForVoice();
            }
            return;
        }

        // Start listening if not already listening and agent is not busy
        if (!isListeningForVoice && currentState == ConversationState.Ready && !agentIsBusy)
        {
            if (showDebugLogs) Debug.Log("Agent is ready, starting voice listening");
            StartListeningForVoice();
        }

        // Check for voice activation
        if (isListeningForVoice && currentState == ConversationState.Ready && !agentIsBusy)
        {
            CheckForVoiceActivation();
        }
    }

    private float GetMicrophoneVolumeDb(AudioClip clip)
    {
        if (clip == null) return -100f;

        float levelMax = 0;
        float[] waveData = new float[sampleWindow];

        int micPosition = Microphone.GetPosition(null) - (sampleWindow + 1);
        if (micPosition < 0) return -100f;

        clip.GetData(waveData, micPosition);

        // Getting a peak on the samples
        for (int i = 0; i < sampleWindow; i++)
        {
            float wavePeak = waveData[i] * waveData[i];
            if (levelMax < wavePeak)
            {
                levelMax = wavePeak;
            }
        }

        // Convert to decibels
        float db = 20 * Mathf.Log10(Mathf.Sqrt(levelMax));

        return float.IsNegativeInfinity(db) ? -100f : db;
    }

    private IEnumerator RecordingCoroutine()
    {
        // Wait a frame to ensure microphone has started
        yield return new WaitForSeconds(0.1f);

        while (currentState == ConversationState.Recording)
        {
            recordingTimer += Time.deltaTime;
            speechStartTimer += Time.deltaTime;

            // Check max recording time
            if (recordingTimer >= maxRecordingTime)
            {
                if (showDebugLogs) Debug.Log("Max recording time reached - stopping recording");
                StopRecording();
                yield break;
            }

            // Get current volume in dB
            lastVolumeDb = GetMicrophoneVolumeDb(audioSource.clip);

            if (showDebugLogs && Time.frameCount % 10 == 0) // Log every 10 frames
            {
                Debug.Log($"Volume: {lastVolumeDb:F1} dB, Speech: {speechDetected}, SilenceTimer: {silenceTimer:F2}");
            }

            // Check for speech
            if (lastVolumeDb > speechDbThreshold)
            {
                if (!speechDetected)
                {
                    if (showDebugLogs) Debug.Log($"Speech detected at {lastVolumeDb:F1} dB");
                    speechDetected = true;
                }
                silenceTimer = 0f; // Reset silence timer when speech detected
            }
            else if (lastVolumeDb < silenceDbThreshold && speechDetected)
            {
                // Silence detected after speech
                silenceTimer += Time.deltaTime;

                if (silenceTimer >= silenceDuration)
                {
                    if (showDebugLogs) Debug.Log($"Silence threshold reached after {recordingTimer:F1}s of recording");
                    StopRecording();
                    yield break;
                }
            }

            // Check for speech start timeout
            if (!speechDetected && speechStartTimer >= speechStartTimeout)
            {
                if (showDebugLogs) Debug.Log("Speech start timeout reached - stopping recording");
                StopRecording();
                yield break;
            }

            yield return null;
        }
    }

    private void StartListeningForVoice()
    {
        if (isListeningForVoice) return;

        // Double-check that agent is not busy
        if (IsAgentBusy() || (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (showDebugLogs) Debug.Log("Cannot start listening - agent is busy");
            return;
        }

        listeningClip = Microphone.Start(null, true, 10, 44100);
        isListeningForVoice = true;
        if (showDebugLogs) Debug.Log("Started listening for voice activation");
    }

    private void StopListeningForVoice()
    {
        if (!isListeningForVoice) return;

        if (Microphone.IsRecording(null) && currentState != ConversationState.Recording)
            Microphone.End(null);

        isListeningForVoice = false;
        if (showDebugLogs) Debug.Log("Stopped listening for voice");
    }

    private void CheckForVoiceActivation()
    {
        if (!isListeningForVoice || listeningClip == null) return;

        // Double-check agent busy state
        if (IsAgentBusy() || (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (showDebugLogs) Debug.Log("Cannot check for activation - agent is busy");
            StopListeningForVoice();
            return;
        }

        float volumeDb = GetMicrophoneVolumeDb(listeningClip);

        if (showDebugLogs && Time.frameCount % 60 == 0)
        {
            Debug.Log($"Listening volume: {volumeDb:F1} dB (activation threshold: {activationDbThreshold:F1} dB)");
        }

        if (volumeDb > activationDbThreshold && currentState == ConversationState.Ready)
        {
            StopListeningForVoice();
            StartRecording();
        }
    }

    private void StartRecording()
    {
        if (currentState != ConversationState.Ready) return;

        // Final check to ensure agent is not busy
        if (IsAgentBusy() || (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (showDebugLogs) Debug.Log("Cannot start recording - agent is busy");
            return;
        }

        // Reset all timers and states
        silenceTimer = 0f;
        recordingTimer = 0f;
        speechStartTimer = 0f;
        speechDetected = false;
        lastVolumeDb = -100f;

        isProcessingInput = true;

        // Record activation start in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationStart();

        // Notify the flag quiz manager that the agent is busy
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }

        // Start the microphone
        audioSource.clip = Microphone.Start(null, true, (int)maxRecordingTime, 44100);
        currentState = ConversationState.Recording;
        UpdateVisualState();

        // Start the recording coroutine
        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
        }
        recordingCoroutine = StartCoroutine(RecordingCoroutine());

        if (showDebugLogs) Debug.Log("Started recording - voice detected");
    }

    private void StopRecording()
    {
        if (currentState != ConversationState.Recording) return;

        // Stop the recording coroutine
        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
            recordingCoroutine = null;
        }

        // Record activation end in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationEnd();


        Microphone.End(null);

        if (audioSource.clip != null && audioSource.clip.length > 0)
        {
            if (showDebugLogs) Debug.Log($"Stopping recording after {recordingTimer:F1}s");

            wavObject.ConvertClipToWav(audioSource.clip);
            currentState = ConversationState.Processing;
            UpdateVisualState();

            // Notify the flag quiz manager that we're processing
            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(true);
            }

            StartCoroutine(ProcessAudio());
        }
        else
        {
            if (showDebugLogs) Debug.Log("No audio recorded");
            currentState = ConversationState.Ready;
            isProcessingInput = false;
            UpdateVisualState();

            // Notify the flag quiz manager that we're no longer busy
            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(false);
            }

            // Only restart listening if we're not busy
            if (!IsAgentBusy() && !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
            {
                StartListeningForVoice();
            }
        }

        // Reset timers
        silenceTimer = 0f;
        recordingTimer = 0f;
        speechStartTimer = 0f;
        speechDetected = false;
    }

    private IEnumerator ProcessAudio()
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
                    if (showDebugLogs) Debug.Log("Transcribed: " + stt.text);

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
                    if (showDebugLogs) Debug.LogWarning("Empty transcription result");
                    currentState = ConversationState.Ready;
                    isProcessingInput = false;
                    UpdateVisualState();

                    // Notify the flag quiz manager that we're no longer busy
                    if (flagQuizManager != null && isInQuizMode)
                    {
                        flagQuizManager.SetAgentBusyState(false);
                    }

                    // Only restart listening if we're not busy
                    if (!IsAgentBusy() && !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
                    {
                        StartListeningForVoice();
                    }
                }
            }
            else
            {
                Debug.LogError("Error in STT request: " + req.error);
                currentState = ConversationState.Ready;
                isProcessingInput = false;
                UpdateVisualState();

                // Notify the flag quiz manager that we're no longer busy
                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.SetAgentBusyState(false);
                }

                // Only restart listening if we're not busy
                if (!IsAgentBusy() && !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
                {
                    StartListeningForVoice();
                }
            }
        }

        currentState = ConversationState.Ready;
        UpdateVisualState();

        // Do NOT automatically start listening - we'll start after the agent finishes speaking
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

        // Make sure we're not listening while agent is talking
        if (isListeningForVoice)
        {
            StopListeningForVoice();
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

        // Only restart listening if we're not busy
        if (!IsAgentBusy() && !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            StartListeningForVoice();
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

    private void OnAgentFinishedSpeaking()
    {
        isProcessingInput = false;

        // Notify the flag quiz manager that the agent has finished speaking
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }

        // Set a short cooldown before resuming listening
        cooldownTimer = cooldownDuration;

        // Start listening after cooldown ends (handled in Update)
    }

    // Add method to toggle between quiz mode and casual conversation mode
    //public void ToggleQuizMode(bool quizMode)
    //{
    //    isInQuizMode = quizMode;
    //    if (showDebugLogs) Debug.Log("Quiz mode set to: " + isInQuizMode);
    //}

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

        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
        }

        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
        }

        if (Microphone.IsRecording(null))
            Microphone.End(null);
    }
}
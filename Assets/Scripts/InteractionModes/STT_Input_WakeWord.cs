

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_Input_WakeWord : STT_OpenAI
//{
//    [Header("Wake Word Settings")]
//    [SerializeField] private string primaryWakeWord = "mochi";
//    [SerializeField] private bool useMultipleWakeWords = true;
//    [SerializeField]
//    private List<string> wakeWordVariations = new List<string>()
//    {
//        "mochi",
//        "moochi",
//        "muchi",
//        "hey mochi",
//        "hey moochi",
//        "hi mochi"
//    }; // Add variations here

//    [SerializeField] private float wakeWordCheckInterval = 2.0f;
//    [SerializeField] private float delayAfterWakeWord = 0.2f;

//    [Header("Speech Detection Settings")]
//    [SerializeField] private float speechStartTimeout = 5.0f;
//    [SerializeField] private float speechDbThreshold = -40f; // dB threshold for speech detection

//    [Header("Silence Detection Settings")]
//    [SerializeField] private float silenceDbThreshold = -50f; // dB threshold for silence
//    [SerializeField] private float silenceDuration = 2.0f; // How long silence before stopping
//    [SerializeField] private int sampleWindow = 128; // Sample window for volume detection
//    [SerializeField] private float minimumRecordingLength = 1.5f;
//    [SerializeField] private float maxRecordingTime = 60.0f;

//    [Header("System Settings")]
//    [SerializeField] private float cooldownAfterResponse = 1.0f;

//    [Header("Flag Quiz Integration")]
//    [SerializeField] private FlagQuizManager flagQuizManager;
//    //[SerializeField] private bool isInQuizMode = true;

//    [Header("Debug")]
//    [SerializeField] private bool verboseLogging = false;

//    // Private state variables
//    private bool isListeningForWakeWord = false;
//    private bool isCoolingDown = false;
//    private bool waitingToStartRecording = false;
//    private bool isProcessingInput = false;

//    private float silenceTimer = 0f;
//    private float cooldownTimer = 0f;
//    private float recordingTimer = 0f;
//    private float speechStartTimer = 0f;
//    private float wakeWordDetectedTime = -1f;
//    private float wakeWordLastCheckTime = 0f;

//    // Speech detection state
//    private bool speechDetected = false;
//    private float lastVolumeDb = -100f;
//    private Coroutine recordingCoroutine;

//    private AudioClip wakeWordListeningClip;
//    private int lastSamplePosition = 0;

//    protected override void Start()
//    {
//        base.Start();

//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
//        }

//        // Ensure we have at least the primary wake word if the variations list is empty
//        if (wakeWordVariations.Count == 0 || !useMultipleWakeWords)
//        {
//            wakeWordVariations = new List<string>() { primaryWakeWord.ToLower() };
//        }
//        else
//        {
//            // Convert all wake words to lowercase for case-insensitive matching
//            for (int i = 0; i < wakeWordVariations.Count; i++)
//            {
//                wakeWordVariations[i] = wakeWordVariations[i].ToLower();
//            }

//            // Make sure the primary wake word is in the list
//            if (!wakeWordVariations.Contains(primaryWakeWord.ToLower()))
//            {
//                wakeWordVariations.Add(primaryWakeWord.ToLower());
//            }
//        }

//        if (verboseLogging)
//        {
//            Debug.Log($"Wake word variations ({wakeWordVariations.Count}): {string.Join(", ", wakeWordVariations)}");
//        }

//        StartListeningForWakeWord();
//    }

//    private void Update()
//    {
//        // Handle cooldown
//        if (isCoolingDown)
//        {
//            cooldownTimer += Time.deltaTime;
//            if (cooldownTimer >= cooldownAfterResponse)
//            {
//                isCoolingDown = false;
//                cooldownTimer = 0f;
//                StartListeningForWakeWord();
//            }
//            return;
//        }

//        // Check agent busy state
//        bool agentIsBusy = currentState == ConversationState.Processing ||
//                           (llmOpenAI != null && llmOpenAI.IsProcessing) ||
//                           (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);

//        // Update FlagQuizManager state
//        if (flagQuizManager != null && isInQuizMode)
//        {
//            bool isBusy = agentIsBusy || isProcessingInput;
//            flagQuizManager.SetAgentBusyState(isBusy);

//            // Update state text if speaking
//            if (stateText != null && llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
//            {
//                stateText.text = "Speaking...";
//            }
//        }

//        if (agentIsBusy)
//        {
//            if (isListeningForWakeWord) StopListeningForWakeWord();
//            return;
//        }

//        // Handle waiting to start recording after wake word
//        if (waitingToStartRecording && Time.time - wakeWordDetectedTime >= delayAfterWakeWord)
//        {
//            waitingToStartRecording = false;
//            StartRecording();
//        }

//        // Check for wake word periodically
//        if (isListeningForWakeWord && Time.time - wakeWordLastCheckTime >= wakeWordCheckInterval)
//        {
//            wakeWordLastCheckTime = Time.time;
//            CheckForWakeWord();
//        }
//    }

//    private float GetMicrophoneVolumeDb()
//    {
//        float levelMax = 0;
//        float[] waveData = new float[sampleWindow];

//        if (audioSource.clip == null) return -100f;

//        int micPosition = Microphone.GetPosition(null) - (sampleWindow + 1);
//        if (micPosition < 0) return -100f;

//        audioSource.clip.GetData(waveData, micPosition);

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
//            if (recordingTimer > maxRecordingTime)
//            {
//                if (verboseLogging) Debug.Log("Max recording time reached - stopping recording");
//                StopRecording();
//                yield break;
//            }

//            // Get current volume in dB
//            lastVolumeDb = GetMicrophoneVolumeDb();

//            if (verboseLogging && Time.frameCount % 10 == 0) // Log every 10 frames
//            {
//                Debug.Log($"Volume: {lastVolumeDb:F1} dB, Speech: {speechDetected}, SilenceTimer: {silenceTimer:F2}");
//            }

//            // Check for speech
//            if (lastVolumeDb > speechDbThreshold)
//            {
//                if (!speechDetected)
//                {
//                    if (verboseLogging) Debug.Log($"Speech detected at {lastVolumeDb:F1} dB");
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
//                    if (verboseLogging) Debug.Log($"Silence threshold reached after {recordingTimer:F1}s of recording");
//                    StopRecording();
//                    yield break;
//                }
//            }

//            // Check for speech start timeout
//            if (!speechDetected && speechStartTimer >= speechStartTimeout)
//            {
//                if (verboseLogging) Debug.Log("Speech start timeout reached - stopping recording");
//                StopRecording();
//                yield break;
//            }

//            yield return null;
//        }
//    }

//    private void StartListeningForWakeWord()
//    {
//        if (isListeningForWakeWord) return;

//        wakeWordListeningClip = Microphone.Start(null, true, 10, 16000);
//        isListeningForWakeWord = true;
//        lastSamplePosition = 0;

//        if (verboseLogging) Debug.Log("Started listening for wake word");
//    }

//    private void StopListeningForWakeWord()
//    {
//        if (!isListeningForWakeWord) return;

//        if (Microphone.IsRecording(null))
//            Microphone.End(null);

//        isListeningForWakeWord = false;
//        wakeWordListeningClip = null;

//        if (verboseLogging) Debug.Log("Stopped listening for wake word");
//    }

//    private void CheckForWakeWord()
//    {
//        if (!isListeningForWakeWord || wakeWordListeningClip == null) return;

//        int currentPosition = Microphone.GetPosition(null);
//        if (currentPosition < 0) return;

//        int newSamples = (currentPosition < lastSamplePosition)
//            ? (wakeWordListeningClip.samples - lastSamplePosition) + currentPosition
//            : (currentPosition - lastSamplePosition);

//        if (newSamples <= 0) return;

//        StartCoroutine(ProcessAudioSegment(lastSamplePosition, newSamples));
//        lastSamplePosition = currentPosition;
//    }

//    private IEnumerator ProcessAudioSegment(int startSample, int numSamples)
//    {
//        if (wakeWordListeningClip == null) yield break;

//        float[] samples = new float[numSamples];
//        wakeWordListeningClip.GetData(samples, startSample);

//        AudioClip tempClip = AudioClip.Create("TempSegment", numSamples, wakeWordListeningClip.channels, wakeWordListeningClip.frequency, false);
//        tempClip.SetData(samples, 0);

//        GameObject tempObj = new GameObject("TempAudioSource");
//        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
//        tempSource.clip = tempClip;
//        AI_WAV tempWav = tempObj.AddComponent<AI_WAV>();
//        tempWav.ConvertClipToWav(tempClip);

//        WWWForm form = new WWWForm();
//        form.AddBinaryData("file", tempWav.stream.ToArray(), "audio.wav", "audio/wav");
//        form.AddField("model", "whisper-1");

//        using (UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
//        {
//            req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());
//            yield return req.SendWebRequest();

//            if (req.result == UnityWebRequest.Result.Success)
//            {
//                var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);
//                if (stt != null && !string.IsNullOrEmpty(stt.text))
//                {
//                    string transcribedText = stt.text.ToLower();

//                    // Check against all wake word variations
//                    bool wakeWordDetected = false;
//                    string detectedVariation = "";

//                    foreach (string variation in wakeWordVariations)
//                    {
//                        if (transcribedText.Contains(variation))
//                        {
//                            wakeWordDetected = true;
//                            detectedVariation = variation;
//                            break;
//                        }
//                    }

//                    if (wakeWordDetected)
//                    {
//                        Debug.Log($"Wake word variation '{detectedVariation}' detected in: '{transcribedText}'");
//                        StopListeningForWakeWord();
//                        waitingToStartRecording = true;
//                        wakeWordDetectedTime = Time.time;
//                    }
//                    else if (verboseLogging)
//                    {
//                        Debug.Log($"Heard: '{transcribedText}' but no wake word detected");
//                    }
//                }
//            }
//        }

//        Destroy(tempObj);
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
//        audioSource.clip = Microphone.Start(null, true, 60, 44100);
//        currentState = ConversationState.Recording;
//        UpdateVisualState();

//        // Start the recording coroutine
//        if (recordingCoroutine != null)
//        {
//            StopCoroutine(recordingCoroutine);
//        }
//        recordingCoroutine = StartCoroutine(RecordingCoroutine());

//        if (verboseLogging) Debug.Log("Started recording, waiting for speech...");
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

//        if (audioSource.clip != null && audioSource.clip.length > 0 && recordingTimer > minimumRecordingLength)
//        {
//            if (verboseLogging) Debug.Log($"Stopping recording after {recordingTimer:F1}s");

//            wavObject.ConvertClipToWav(audioSource.clip);
//            currentState = ConversationState.Processing;
//            UpdateVisualState();

//            // Notify the flag quiz manager that we're processing
//            if (flagQuizManager != null && isInQuizMode)
//            {
//                flagQuizManager.SetAgentBusyState(true);
//            }

//            StartCoroutine(UploadAndTranscribe());
//        }
//        else
//        {
//            if (verboseLogging) Debug.Log("Recording too short or no audio recorded");
//            currentState = ConversationState.Ready;
//            isProcessingInput = false;
//            UpdateVisualState();

//            // Notify the flag quiz manager that we're no longer busy
//            if (flagQuizManager != null && isInQuizMode)
//            {
//                flagQuizManager.SetAgentBusyState(false);
//            }

//            StartListeningForWakeWord();
//        }

//        // Reset timers and states
//        silenceTimer = 0f;
//        recordingTimer = 0f;
//        speechStartTimer = 0f;
//        speechDetected = false;
//    }

//    private IEnumerator UploadAndTranscribe()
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
//                    if (verboseLogging) Debug.Log("Transcribed: " + stt.text);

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
//                    Debug.LogWarning("Empty transcription result");
//                    currentState = ConversationState.Ready;
//                    isProcessingInput = false;
//                    UpdateVisualState();

//                    // Notify the flag quiz manager that we're no longer busy
//                    if (flagQuizManager != null && isInQuizMode)
//                    {
//                        flagQuizManager.SetAgentBusyState(false);
//                    }
//                }
//            }
//            else
//            {
//                Debug.LogError("STT API Request failed: " + req.error);
//                currentState = ConversationState.Ready;
//                isProcessingInput = false;
//                UpdateVisualState();

//                // Notify the flag quiz manager that we're no longer busy
//                if (flagQuizManager != null && isInQuizMode)
//                {
//                    flagQuizManager.SetAgentBusyState(false);
//                }
//            }
//        }

//        isProcessingInput = false;

//        currentState = ConversationState.Ready;
//        UpdateVisualState();
//        StartListeningForWakeWord();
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

//        // Start cooldown
//        isCoolingDown = true;
//        cooldownTimer = 0f;
//    }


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




//NEW

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_WakeWord : STT_OpenAI
{
    [Header("Wake Word Settings")]
    [SerializeField] private string primaryWakeWord = "mochi";
    [SerializeField] private bool useMultipleWakeWords = true;
    [SerializeField]
    private List<string> wakeWordVariations = new List<string>()
    {
        "mochi",
        "moochi",
        "muchi",
        "hey mochi",
        "hey moochi",
        "hi mochi"
    }; // Add variations here

    [SerializeField] private float wakeWordCheckInterval = 2.0f;
    [SerializeField] private float delayAfterWakeWord = 0.2f; // Reduced from 0.5f to 0.2f for faster response

    [Header("Speech Detection Settings")]
    [SerializeField] private float speechStartTimeout = 5.0f;
    [SerializeField] private float speechDbThreshold = -40f; // dB threshold for speech detection

    [Header("Silence Detection Settings")]
    [SerializeField] private float silenceDbThreshold = -50f; // dB threshold for silence
    [SerializeField] private float silenceDuration = 2.0f; // How long silence before stopping
    [SerializeField] private int sampleWindow = 128; // Sample window for volume detection
    [SerializeField] private float minimumRecordingLength = 1.5f;
    [SerializeField] private float maxRecordingTime = 60.0f;

    [Header("System Settings")]
    [SerializeField] private float cooldownAfterResponse = 1.0f;

    [Header("Flag Quiz Integration")]
    [SerializeField] private FlagQuizManager flagQuizManager;

    [Header("Debug")]
    [SerializeField] private bool verboseLogging = false;

    // Private state variables
    private bool isListeningForWakeWord = false;
    private bool isCoolingDown = false;
    private bool waitingToStartRecording = false;
    private bool isProcessingInput = false;

    private float silenceTimer = 0f;
    private float cooldownTimer = 0f;
    private float recordingTimer = 0f;
    private float speechStartTimer = 0f;
    private float wakeWordDetectedTime = -1f;
    private float wakeWordLastCheckTime = 0f;

    // Speech detection state
    private bool speechDetected = false;
    private float lastVolumeDb = -100f;
    private Coroutine recordingCoroutine;

    private AudioClip wakeWordListeningClip;
    private int lastSamplePosition = 0;

    protected override void Start()
    {
        base.Start();

        if (experimentController == null)
            experimentController = FindObjectOfType<ExperimentController>();

        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }

        // Ensure we have at least the primary wake word if the variations list is empty
        if (wakeWordVariations.Count == 0 || !useMultipleWakeWords)
        {
            wakeWordVariations = new List<string>() { primaryWakeWord.ToLower() };
        }
        else
        {
            // Convert all wake words to lowercase for case-insensitive matching
            for (int i = 0; i < wakeWordVariations.Count; i++)
            {
                wakeWordVariations[i] = wakeWordVariations[i].ToLower();
            }

            // Make sure the primary wake word is in the list
            if (!wakeWordVariations.Contains(primaryWakeWord.ToLower()))
            {
                wakeWordVariations.Add(primaryWakeWord.ToLower());
            }
        }

        if (verboseLogging)
        {
            Debug.Log($"Wake word variations ({wakeWordVariations.Count}): {string.Join(", ", wakeWordVariations)}");
        }

        StartListeningForWakeWord();
    }

    private void Update()
    {
        // Handle cooldown
        if (isCoolingDown)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= cooldownAfterResponse)
            {
                isCoolingDown = false;
                cooldownTimer = 0f;
                StartListeningForWakeWord();
            }
            return;
        }

        // Check agent busy state
        bool agentIsBusy = currentState == ConversationState.Processing ||
                           (llmOpenAI != null && llmOpenAI.IsProcessing) ||
                           (llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking);

        // Update FlagQuizManager state
        if (flagQuizManager != null && isInQuizMode)
        {
            bool isBusy = agentIsBusy || isProcessingInput;
            flagQuizManager.SetAgentBusyState(isBusy);

            // Update state text if speaking
            if (stateText != null && llmOpenAI != null && llmOpenAI.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
            {
                stateText.text = "Speaking...";
            }
        }

        if (agentIsBusy)
        {
            if (isListeningForWakeWord) StopListeningForWakeWord();
            return;
        }

        // Handle waiting to start recording after wake word
        if (waitingToStartRecording && Time.time - wakeWordDetectedTime >= delayAfterWakeWord)
        {
            waitingToStartRecording = false;
            StartRecording();
        }

        // Check for wake word periodically
        if (isListeningForWakeWord && Time.time - wakeWordLastCheckTime >= wakeWordCheckInterval)
        {
            wakeWordLastCheckTime = Time.time;
            CheckForWakeWord();
        }
    }

    private float GetMicrophoneVolumeDb()
    {
        float levelMax = 0;
        float[] waveData = new float[sampleWindow];

        if (audioSource.clip == null) return -100f;

        int micPosition = Microphone.GetPosition(null) - (sampleWindow + 1);
        if (micPosition < 0) return -100f;

        audioSource.clip.GetData(waveData, micPosition);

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
            if (recordingTimer > maxRecordingTime)
            {
                if (verboseLogging) Debug.Log("Max recording time reached - stopping recording");
                StopRecording();
                yield break;
            }

            // Get current volume in dB
            lastVolumeDb = GetMicrophoneVolumeDb();

            if (verboseLogging && Time.frameCount % 10 == 0) // Log every 10 frames
            {
                Debug.Log($"Volume: {lastVolumeDb:F1} dB, Speech: {speechDetected}, SilenceTimer: {silenceTimer:F2}");
            }

            // Check for speech
            if (lastVolumeDb > speechDbThreshold)
            {
                if (!speechDetected)
                {
                    if (verboseLogging) Debug.Log($"Speech detected at {lastVolumeDb:F1} dB");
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
                    if (verboseLogging) Debug.Log($"Silence threshold reached after {recordingTimer:F1}s of recording");
                    StopRecording();
                    yield break;
                }
            }

            // Check for speech start timeout
            if (!speechDetected && speechStartTimer >= speechStartTimeout)
            {
                if (verboseLogging) Debug.Log("Speech start timeout reached - stopping recording");
                StopRecording();
                yield break;
            }

            yield return null;
        }
    }

    private void StartListeningForWakeWord()
    {
        if (isListeningForWakeWord) return;

        wakeWordListeningClip = Microphone.Start(null, true, 10, 16000);
        isListeningForWakeWord = true;
        lastSamplePosition = 0;

        if (verboseLogging) Debug.Log("Started listening for wake word");
    }

    private void StopListeningForWakeWord()
    {
        if (!isListeningForWakeWord) return;

        if (Microphone.IsRecording(null))
            Microphone.End(null);

        isListeningForWakeWord = false;
        wakeWordListeningClip = null;

        if (verboseLogging) Debug.Log("Stopped listening for wake word");
    }

    private void CheckForWakeWord()
    {
        if (!isListeningForWakeWord || wakeWordListeningClip == null) return;

        int currentPosition = Microphone.GetPosition(null);
        if (currentPosition < 0) return;

        int newSamples = (currentPosition < lastSamplePosition)
            ? (wakeWordListeningClip.samples - lastSamplePosition) + currentPosition
            : (currentPosition - lastSamplePosition);

        if (newSamples <= 0) return;

        StartCoroutine(ProcessAudioSegment(lastSamplePosition, newSamples));
        lastSamplePosition = currentPosition;
    }

    private IEnumerator ProcessAudioSegment(int startSample, int numSamples)
    {
        if (wakeWordListeningClip == null) yield break;

        float[] samples = new float[numSamples];
        wakeWordListeningClip.GetData(samples, startSample);

        AudioClip tempClip = AudioClip.Create("TempSegment", numSamples, wakeWordListeningClip.channels, wakeWordListeningClip.frequency, false);
        tempClip.SetData(samples, 0);

        GameObject tempObj = new GameObject("TempAudioSource");
        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
        tempSource.clip = tempClip;
        AI_WAV tempWav = tempObj.AddComponent<AI_WAV>();
        tempWav.ConvertClipToWav(tempClip);

        WWWForm form = new WWWForm();
        form.AddBinaryData("file", tempWav.stream.ToArray(), "audio.wav", "audio/wav");
        form.AddField("model", "whisper-1");

        using (UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
        {
            req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);
                if (stt != null && !string.IsNullOrEmpty(stt.text))
                {
                    string transcribedText = stt.text.ToLower();

                    // Check against all wake word variations
                    bool wakeWordDetected = false;
                    string detectedVariation = "";

                    foreach (string variation in wakeWordVariations)
                    {
                        if (transcribedText.Contains(variation))
                        {
                            wakeWordDetected = true;
                            detectedVariation = variation;
                            break;
                        }
                    }

                    if (wakeWordDetected)
                    {
                        Debug.Log($"Wake word variation '{detectedVariation}' detected in: '{transcribedText}'");
                        StopListeningForWakeWord();
                        waitingToStartRecording = true;
                        wakeWordDetectedTime = Time.time;
                    }
                    else if (verboseLogging)
                    {
                        Debug.Log($"Heard: '{transcribedText}' but no wake word detected");
                    }
                }
            }
        }

        Destroy(tempObj);
    }

    private void StartRecording()
    {
        if (currentState != ConversationState.Ready) return;

        // Reset all timers and states
        silenceTimer = 0f;
        recordingTimer = 0f;
        speechStartTimer = 0f;
        speechDetected = false;
        lastVolumeDb = -100f;

        isProcessingInput = true;

        // Record activation in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationStart();

        // Notify the flag quiz manager that the agent is busy
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }

        // Start the microphone
        audioSource.clip = Microphone.Start(null, true, 60, 44100);
        currentState = ConversationState.Recording;
        UpdateVisualState();

        // Start the recording coroutine
        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
        }
        recordingCoroutine = StartCoroutine(RecordingCoroutine());

        if (verboseLogging) Debug.Log("Started recording, waiting for speech...");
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

        if (audioSource.clip != null && audioSource.clip.length > 0 && recordingTimer > minimumRecordingLength)
        {
            if (verboseLogging) Debug.Log($"Stopping recording after {recordingTimer:F1}s");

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
            if (verboseLogging) Debug.Log("Recording too short or no audio recorded");
            currentState = ConversationState.Ready;
            isProcessingInput = false;
            UpdateVisualState();

            // Notify the flag quiz manager that we're no longer busy
            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(false);
            }

            StartListeningForWakeWord();
        }

        // Reset timers and states
        silenceTimer = 0f;
        recordingTimer = 0f;
        speechStartTimer = 0f;
        speechDetected = false;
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
                    if (verboseLogging) Debug.Log("Transcribed: " + stt.text);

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

        isProcessingInput = false;

        currentState = ConversationState.Ready;
        UpdateVisualState();
        StartListeningForWakeWord();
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

    private void OnAgentFinishedSpeaking()
    {
        isProcessingInput = false;

        // Notify the flag quiz manager that the agent has finished speaking
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }

        // Start cooldown
        isCoolingDown = true;
        cooldownTimer = 0f;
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
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_Input_WakeWord : STT_OpenAI
//{
//    [Header("Wake Word Settings")]
//    [SerializeField] private string wakeWord = "avatar"; // The wake word to listen for
//    [SerializeField] private float silenceThreshold = 5.0f; // Seconds of silence before ending recording
//    [SerializeField] private float cooldownAfterResponse = 1.0f; // Time after response before accepting new wake word
//    [SerializeField] private float audioThreshold = 0.005f; // Sound level threshold to detect speech (lower value = more sensitive)
//    [SerializeField] private float wakeWordCheckInterval = 2.0f; // How often to check for wake word (seconds)
//    [SerializeField] private float initialRecordingGrace = 1.0f; // Grace period after starting to avoid early cut-off

//    [Header("Debug Visualization")]
//    [SerializeField] private bool showDebugVisuals = true;
//    [SerializeField] private GameObject listeningIndicator;
//    [SerializeField] private GameObject silenceIndicator;
//    [SerializeField] private GameObject stateIndicator;

//    // Private state variables
//    private bool isListeningForWakeWord = false;
//    private bool isRecording = false;
//    private float silenceTimer = 0f;
//    private float cooldownTimer = 0f;
//    private float recordingTimer = 0f;
//    private bool isCoolingDown = false;
//    private float[] micSampleBuffer = new float[128]; // Larger buffer for better audio analysis
//    private AudioClip wakeWordListeningClip;
//    private int lastSamplePosition = 0;

//    // Wake word detection
//    private List<string> potentialWakeWords = new List<string>();
//    private float wakeWordLastCheckTime = 0f;

//    protected override void Start()
//    {
//        base.Start(); // Call base to initialize audio source and color settings

//        // Create visual indicators for debugging
//        if (showDebugVisuals)
//        {
//            CreateVisualIndicators();
//        }

//        // Subscribe to the speech completed event
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnSpeechFinished;
//        }

//        // Start listening for wake word
//        StartListeningForWakeWord();
//    }

//    private void CreateVisualIndicators()
//    {
//        // Create listening indicator
//        if (listeningIndicator == null)
//        {
//            listeningIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
//            listeningIndicator.name = "ListeningIndicator";
//            listeningIndicator.transform.position = new Vector3(0.3f, 1.5f, 0.5f);
//            listeningIndicator.transform.localScale = new Vector3(0.02f, 0.1f, 0.02f);
//            listeningIndicator.GetComponent<Collider>().enabled = false;
//            listeningIndicator.GetComponent<Renderer>().material.color = Color.cyan;
//        }

//        // Create silence indicator
//        if (silenceIndicator == null)
//        {
//            silenceIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
//            silenceIndicator.name = "SilenceIndicator";
//            silenceIndicator.transform.position = new Vector3(0.3f, 1.7f, 0.5f);
//            silenceIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
//            silenceIndicator.GetComponent<Collider>().enabled = false;
//            silenceIndicator.GetComponent<Renderer>().material.color = Color.red;
//        }

//        // Create state indicator
//        if (stateIndicator == null)
//        {
//            stateIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
//            stateIndicator.name = "StateIndicator";
//            stateIndicator.transform.position = new Vector3(-0.3f, 1.5f, 0.5f);
//            stateIndicator.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
//            stateIndicator.GetComponent<Collider>().enabled = false;

//            // Use state colors from STT_OpenAI
//            UpdateStateIndicator();
//        }
//    }

//    private void Update()
//    {
//        // Handle cooldown after response finished
//        if (isCoolingDown)
//        {
//            cooldownTimer += Time.deltaTime;
//            UpdateCooldownIndicator();

//            if (cooldownTimer >= cooldownAfterResponse)
//            {
//                isCoolingDown = false;
//                cooldownTimer = 0f;

//                // Start listening for wake word again
//                if (!isListeningForWakeWord)
//                {
//                    StartListeningForWakeWord();
//                }
//            }
//            return;
//        }

//        // Skip if we're processing or avatar is speaking
//        if (currentState == ConversationState.Processing ||
//            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
//        {
//            if (isListeningForWakeWord)
//            {
//                StopListeningForWakeWord();
//            }

//            // Update visual indicators
//            UpdateStateIndicator();
//            return;
//        }

//        // Check if recording is active - monitor for silence
//        if (isRecording && currentState == ConversationState.Recording)
//        {
//            recordingTimer += Time.deltaTime;

//            // Only check for silence after grace period
//            if (recordingTimer > initialRecordingGrace)
//            {
//                CheckForSilence();
//            }

//            UpdateSilenceIndicator();
//        }

//        // Check for wake word
//        if (isListeningForWakeWord && Time.time - wakeWordLastCheckTime >= wakeWordCheckInterval)
//        {
//            wakeWordLastCheckTime = Time.time;
//            CheckForWakeWord();
//        }

//        // Update visual indicators
//        UpdateStateIndicator();
//    }

//    private void StartListeningForWakeWord()
//    {
//        if (isListeningForWakeWord) return;

//        // Start microphone to listen continuously
//        wakeWordListeningClip = Microphone.Start(null, true, 10, 16000);
//        isListeningForWakeWord = true;
//        lastSamplePosition = 0;
//        wakeWordLastCheckTime = Time.time;

//        if (showDebugVisuals && listeningIndicator != null)
//        {
//            listeningIndicator.SetActive(true);
//        }

//        Debug.Log("Started listening for wake word: " + wakeWord);
//    }

//    private void StopListeningForWakeWord()
//    {
//        if (!isListeningForWakeWord) return;

//        if (Microphone.IsRecording(null))
//        {
//            Microphone.End(null);
//        }

//        isListeningForWakeWord = false;
//        wakeWordListeningClip = null;

//        if (showDebugVisuals && listeningIndicator != null)
//        {
//            listeningIndicator.SetActive(false);
//        }

//        Debug.Log("Stopped listening for wake word");
//    }

//    private void CheckForWakeWord()
//    {
//        if (!isListeningForWakeWord || wakeWordListeningClip == null) return;

//        // Get current recording position
//        int currentPosition = Microphone.GetPosition(null);
//        if (currentPosition < 0) return;

//        // Calculate how many new samples we have
//        int newSamples = 0;
//        if (currentPosition < lastSamplePosition)
//        {
//            // Wrapped around
//            newSamples = (wakeWordListeningClip.samples - lastSamplePosition) + currentPosition;
//        }
//        else
//        {
//            newSamples = currentPosition - lastSamplePosition;
//        }

//        if (newSamples <= 0) return;

//        // Process the new audio segment
//        StartCoroutine(ProcessAudioSegment(lastSamplePosition, newSamples));

//        // Update the last sample position
//        lastSamplePosition = currentPosition;
//    }

//    private IEnumerator ProcessAudioSegment(int startSample, int numSamples)
//    {
//        if (wakeWordListeningClip == null) yield break;

//        // Create a temporary audio clip with just the current segment
//        AudioClip segmentClip = AudioClip.Create(
//            "WakeWordSegment",
//            numSamples,
//            wakeWordListeningClip.channels,
//            wakeWordListeningClip.frequency,
//            false
//        );

//        // Extract the data from the listening clip
//        float[] samples = new float[numSamples];
//        wakeWordListeningClip.GetData(samples, startSample);

//        // Set the data in our segment clip
//        segmentClip.SetData(samples, 0);

//        // Create a temporary AudioSource to play this clip
//        // This is needed because wavObject.ConvertClipToWav expects an AudioSource with a clip
//        GameObject tempObj = new GameObject("TempAudioSource");
//        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
//        tempSource.clip = segmentClip;

//        // Use the existing AI_WAV component to convert the clip
//        AI_WAV tempWav = tempObj.AddComponent<AI_WAV>();
//        tempWav.ConvertClipToWav(segmentClip);

//        // Send to Whisper API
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
//                string transcribedText = stt.text.ToLower();

//                // Add to potential wake words
//                potentialWakeWords.Add(transcribedText);

//                // Keep list size manageable
//                if (potentialWakeWords.Count > 5)
//                {
//                    potentialWakeWords.RemoveAt(0);
//                }

//                // Check if any recent transcriptions contain the wake word
//                foreach (string text in potentialWakeWords)
//                {
//                    if (text.Contains(wakeWord.ToLower()))
//                    {
//                        Debug.Log("Wake word detected: " + text);

//                        // Clear the list
//                        potentialWakeWords.Clear();

//                        // Start recording for actual query
//                        StopListeningForWakeWord();
//                        StartRecording();
//                        break;
//                    }
//                }
//            }
//        }

//        // Clean up
//        Destroy(tempObj);
//    }

//    private void StartRecording()
//    {
//        if (currentState != ConversationState.Ready) return;

//        // Reset timers
//        silenceTimer = 0f;
//        recordingTimer = 0f;

//        // Start recording
//        audioSource.clip = Microphone.Start(null, false, 30, 16000);
//        currentState = ConversationState.Recording;
//        isRecording = true;
//        UpdateVisualState();

//        Debug.Log("Started recording after wake word");
//    }

//    private void CheckForSilence()
//    {
//        if (!Microphone.IsRecording(null)) return;

//        // Get current audio levels
//        audioSource.GetOutputData(micSampleBuffer, 0);

//        // Calculate RMS (root mean square) audio level
//        float rms = 0f;
//        for (int i = 0; i < micSampleBuffer.Length; i++)
//        {
//            rms += micSampleBuffer[i] * micSampleBuffer[i];
//        }
//        rms = Mathf.Sqrt(rms / micSampleBuffer.Length);

//        // Debug audio level
//        if (showDebugVisuals && Time.frameCount % 30 == 0)
//        {
//            Debug.Log($"Audio level: {rms:F6} (threshold: {audioThreshold:F6})");
//        }

//        // Check for silence - using adjusted threshold
//        if (rms < audioThreshold)
//        {
//            silenceTimer += Time.deltaTime;

//            // Show silence detection working
//            if (showDebugVisuals && silenceIndicator != null)
//            {
//                float height = Mathf.Clamp01(silenceTimer / silenceThreshold) * 0.2f;
//                silenceIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);

//                Renderer renderer = silenceIndicator.GetComponent<Renderer>();
//                if (renderer != null)
//                {
//                    renderer.material.color = Color.Lerp(Color.red, Color.white, silenceTimer / silenceThreshold);
//                }
//            }

//            // Stop recording after sustained silence
//            if (silenceTimer >= silenceThreshold)
//            {
//                StopRecording();
//            }
//        }
//        else
//        {
//            // Reset silence timer when sound is detected
//            silenceTimer = 0f;

//            // Reset silence indicator
//            if (showDebugVisuals && silenceIndicator != null)
//            {
//                silenceIndicator.transform.localScale = new Vector3(0.02f, 0f, 0.02f);
//            }
//        }
//    }

//    private void StopRecording()
//    {
//        if (currentState != ConversationState.Recording || !isRecording) return;

//        Microphone.End(null);

//        if (audioSource.clip != null && audioSource.clip.length > 0)
//        {
//            wavObject.ConvertClipToWav(audioSource.clip);
//            currentState = ConversationState.Processing;
//            UpdateVisualState();
//            StartCoroutine(UploadAndTranscribe());
//        }
//        else
//        {
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//            StartListeningForWakeWord();
//        }

//        isRecording = false;
//        silenceTimer = 0f;
//        recordingTimer = 0f;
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
//                    llmOpenAI.TextToLLM(stt.text);
//                }
//                else
//                {
//                    currentState = ConversationState.Ready;
//                    UpdateVisualState();
//                    StartListeningForWakeWord();
//                }
//            }
//            else
//            {
//                currentState = ConversationState.Ready;
//                UpdateVisualState();
//                StartListeningForWakeWord();
//            }
//        }
//    }

//    private void UpdateSilenceIndicator()
//    {
//        if (!showDebugVisuals || silenceIndicator == null) return;

//        // Only show when recording
//        silenceIndicator.SetActive(isRecording && currentState == ConversationState.Recording);
//    }

//    private void UpdateCooldownIndicator()
//    {
//        if (!showDebugVisuals || stateIndicator == null) return;

//        // Pulse the indicator during cooldown
//        if (isCoolingDown)
//        {
//            float pulse = Mathf.PingPong(Time.time * 3, 1);
//            stateIndicator.transform.localScale = Vector3.one * (0.05f + pulse * 0.05f);

//            Renderer renderer = stateIndicator.GetComponent<Renderer>();
//            if (renderer != null)
//            {
//                renderer.material.color = Color.Lerp(Color.blue, Color.cyan, pulse);
//            }
//        }
//        else
//        {
//            stateIndicator.transform.localScale = Vector3.one * 0.1f;
//        }
//    }

//    private void UpdateStateIndicator()
//    {
//        if (!showDebugVisuals || stateIndicator == null) return;

//        Renderer renderer = stateIndicator.GetComponent<Renderer>();
//        if (renderer == null) return;

//        // Use STT_OpenAI color states
//        switch (currentState)
//        {
//            case ConversationState.Ready:
//                renderer.material.color = defaultColor;
//                break;
//            case ConversationState.Recording:
//                renderer.material.color = recordingColor;
//                break;
//            case ConversationState.Processing:
//                renderer.material.color = processingColor;
//                break;
//        }

//        // If avatar is speaking, use blue
//        if (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
//        {
//            renderer.material.color = Color.blue;
//        }
//    }

//    // Use an event handler for speech completion
//    private void OnSpeechFinished()
//    {
//        // Start cooldown period
//        isCoolingDown = true;
//        cooldownTimer = 0f;
//    }

//    private void OnDestroy()
//    {
//        // Unsubscribe from events
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnSpeechFinished;
//        }

//        // Stop any active microphone
//        if (Microphone.IsRecording(null))
//        {
//            Microphone.End(null);
//        }

//        // Clean up visual indicators
//        if (showDebugVisuals)
//        {
//            if (listeningIndicator != null) Destroy(listeningIndicator);
//            if (silenceIndicator != null) Destroy(silenceIndicator);
//            if (stateIndicator != null) Destroy(stateIndicator);
//        }
//    }
//}


//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_Input_WakeWord : STT_OpenAI
//{
//    [Header("Wake Word Settings")]
//    [SerializeField] private string wakeWord = "avatar"; // The wake word to listen for
//    [SerializeField] private float silenceThreshold = 5.0f; // Seconds of silence before ending recording
//    [SerializeField] private float cooldownAfterResponse = 1.0f; // Time after response before accepting new wake word
//    [SerializeField] private float audioThreshold = 0.005f; // Sound level threshold to detect speech (lower value = more sensitive)
//    [SerializeField] private float wakeWordCheckInterval = 2.0f; // How often to check for wake word (seconds)
//    [SerializeField] private float initialRecordingGrace = 2.0f; // Grace period after starting to avoid early cut-off
//    [SerializeField] private float delayAfterWakeWord = 0.5f; // Delay after wake word before recording starts

//    [Header("Debug Visualization")]
//    [SerializeField] private bool showDebugVisuals = true;
//    [SerializeField] private GameObject listeningIndicator;
//    [SerializeField] private GameObject silenceIndicator;
//    [SerializeField] private GameObject stateIndicator;

//    // Private state variables
//    private bool isListeningForWakeWord = false;
//    private bool isRecording = false;
//    private float silenceTimer = 0f;
//    private float cooldownTimer = 0f;
//    private float recordingTimer = 0f;
//    private bool isCoolingDown = false;
//    private float[] micSampleBuffer = new float[128]; // Larger buffer for better audio analysis
//    private AudioClip wakeWordListeningClip;
//    private int lastSamplePosition = 0;

//    // Wake word detection
//    private List<string> potentialWakeWords = new List<string>();
//    private float wakeWordLastCheckTime = 0f;

//    // New wake word timing variables
//    private float wakeWordDetectedTime = -1f;
//    private bool waitingToStartRecording = false;

//    protected override void Start()
//    {
//        base.Start(); // Call base to initialize audio source and color settings

//        // Create visual indicators for debugging
//        if (showDebugVisuals)
//        {
//            CreateVisualIndicators();
//        }

//        // Subscribe to the speech completed event
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnSpeechFinished;
//        }

//        // Start listening for wake word
//        StartListeningForWakeWord();
//    }

//    private void CreateVisualIndicators()
//    {
//        // Create listening indicator
//        if (listeningIndicator == null)
//        {
//            listeningIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
//            listeningIndicator.name = "ListeningIndicator";
//            listeningIndicator.transform.position = new Vector3(0.3f, 1.5f, 0.5f);
//            listeningIndicator.transform.localScale = new Vector3(0.02f, 0.1f, 0.02f);
//            listeningIndicator.GetComponent<Collider>().enabled = false;
//            listeningIndicator.GetComponent<Renderer>().material.color = Color.cyan;
//        }

//        // Create silence indicator
//        if (silenceIndicator == null)
//        {
//            silenceIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
//            silenceIndicator.name = "SilenceIndicator";
//            silenceIndicator.transform.position = new Vector3(0.3f, 1.7f, 0.5f);
//            silenceIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
//            silenceIndicator.GetComponent<Collider>().enabled = false;
//            silenceIndicator.GetComponent<Renderer>().material.color = Color.red;
//        }

//        // Create state indicator
//        if (stateIndicator == null)
//        {
//            stateIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
//            stateIndicator.name = "StateIndicator";
//            stateIndicator.transform.position = new Vector3(-0.3f, 1.5f, 0.5f);
//            stateIndicator.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
//            stateIndicator.GetComponent<Collider>().enabled = false;

//            // Use state colors from STT_OpenAI
//            UpdateStateIndicator();
//        }
//    }

//    private void Update()
//    {
//        // Handle cooldown after response finished
//        if (isCoolingDown)
//        {
//            cooldownTimer += Time.deltaTime;
//            UpdateCooldownIndicator();

//            if (cooldownTimer >= cooldownAfterResponse)
//            {
//                isCoolingDown = false;
//                cooldownTimer = 0f;

//                // Start listening for wake word again
//                if (!isListeningForWakeWord)
//                {
//                    StartListeningForWakeWord();
//                }
//            }
//            return;
//        }

//        // Skip if we're processing or avatar is speaking
//        if (currentState == ConversationState.Processing ||
//            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
//        {
//            if (isListeningForWakeWord)
//            {
//                StopListeningForWakeWord();
//            }

//            // Update visual indicators
//            UpdateStateIndicator();
//            return;
//        }

//        // Check if we're waiting to start recording after wake word detection
//        if (waitingToStartRecording && Time.time - wakeWordDetectedTime >= delayAfterWakeWord)
//        {
//            waitingToStartRecording = false;
//            silenceTimer = 0f;
//            recordingTimer = 0f;

//            audioSource.clip = Microphone.Start(null, false, 30, 16000);
//            currentState = ConversationState.Recording;
//            isRecording = true;
//            UpdateVisualState();

//            Debug.Log("Recording started after wake word + delay");
//        }

//        // Check if recording is active - monitor for silence
//        if (isRecording && currentState == ConversationState.Recording)
//        {
//            recordingTimer += Time.deltaTime;

//            // Only check for silence after grace period
//            if (recordingTimer > initialRecordingGrace)
//            {
//                CheckForSilence();
//            }

//            UpdateSilenceIndicator();
//        }

//        // Check for wake word
//        if (isListeningForWakeWord && Time.time - wakeWordLastCheckTime >= wakeWordCheckInterval)
//        {
//            wakeWordLastCheckTime = Time.time;
//            CheckForWakeWord();
//        }

//        // Update visual indicators
//        UpdateStateIndicator();
//    }

//    private void StartListeningForWakeWord()
//    {
//        if (isListeningForWakeWord) return;

//        // Start microphone to listen continuously
//        wakeWordListeningClip = Microphone.Start(null, true, 10, 16000);
//        isListeningForWakeWord = true;
//        lastSamplePosition = 0;
//        wakeWordLastCheckTime = Time.time;

//        if (showDebugVisuals && listeningIndicator != null)
//        {
//            listeningIndicator.SetActive(true);
//        }

//        Debug.Log("Started listening for wake word: " + wakeWord);
//    }

//    private void StopListeningForWakeWord()
//    {
//        if (!isListeningForWakeWord) return;

//        if (Microphone.IsRecording(null))
//        {
//            Microphone.End(null);
//        }

//        isListeningForWakeWord = false;
//        wakeWordListeningClip = null;

//        if (showDebugVisuals && listeningIndicator != null)
//        {
//            listeningIndicator.SetActive(false);
//        }

//        Debug.Log("Stopped listening for wake word");
//    }

//    private void CheckForWakeWord()
//    {
//        if (!isListeningForWakeWord || wakeWordListeningClip == null) return;

//        // Get current recording position
//        int currentPosition = Microphone.GetPosition(null);
//        if (currentPosition < 0) return;

//        // Calculate how many new samples we have
//        int newSamples = 0;
//        if (currentPosition < lastSamplePosition)
//        {
//            // Wrapped around
//            newSamples = (wakeWordListeningClip.samples - lastSamplePosition) + currentPosition;
//        }
//        else
//        {
//            newSamples = currentPosition - lastSamplePosition;
//        }

//        if (newSamples <= 0) return;

//        // Process the new audio segment
//        StartCoroutine(ProcessAudioSegment(lastSamplePosition, newSamples));

//        // Update the last sample position
//        lastSamplePosition = currentPosition;
//    }

//    private IEnumerator ProcessAudioSegment(int startSample, int numSamples)
//    {
//        if (wakeWordListeningClip == null) yield break;

//        // Create a temporary audio clip with just the current segment
//        AudioClip segmentClip = AudioClip.Create(
//            "WakeWordSegment",
//            numSamples,
//            wakeWordListeningClip.channels,
//            wakeWordListeningClip.frequency,
//            false
//        );

//        // Extract the data from the listening clip
//        float[] samples = new float[numSamples];
//        wakeWordListeningClip.GetData(samples, startSample);

//        // Set the data in our segment clip
//        segmentClip.SetData(samples, 0);

//        // Create a temporary AudioSource to play this clip
//        // This is needed because wavObject.ConvertClipToWav expects an AudioSource with a clip
//        GameObject tempObj = new GameObject("TempAudioSource");
//        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
//        tempSource.clip = segmentClip;

//        // Use the existing AI_WAV component to convert the clip
//        AI_WAV tempWav = tempObj.AddComponent<AI_WAV>();
//        tempWav.ConvertClipToWav(segmentClip);

//        // Send to Whisper API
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
//                string transcribedText = stt.text.ToLower();

//                // Add to potential wake words
//                potentialWakeWords.Add(transcribedText);

//                // Keep list size manageable
//                if (potentialWakeWords.Count > 5)
//                {
//                    potentialWakeWords.RemoveAt(0);
//                }

//                // Check if any recent transcriptions contain the wake word
//                foreach (string text in potentialWakeWords)
//                {
//                    if (text.Contains(wakeWord.ToLower()))
//                    {
//                        Debug.Log("Wake word detected: " + text);

//                        // Clear the list
//                        potentialWakeWords.Clear();

//                        // Start recording for actual query
//                        StopListeningForWakeWord();
//                        StartRecording();
//                        break;
//                    }
//                }
//            }
//        }

//        // Clean up
//        Destroy(tempObj);
//    }

//    private void StartRecording()
//    {
//        if (currentState != ConversationState.Ready) return;

//        Debug.Log("Wake word detected, preparing to record...");

//        waitingToStartRecording = true;
//        wakeWordDetectedTime = Time.time;

//        // Provide visual feedback
//        if (avatarRenderer != null && avatarRenderer.material != null)
//        {
//            avatarRenderer.material.color = Color.cyan;
//        }
//    }

//    private void CheckForSilence()
//    {
//        if (!Microphone.IsRecording(null)) return;

//        // Get current audio levels
//        audioSource.GetOutputData(micSampleBuffer, 0);

//        // Calculate RMS (root mean square) audio level
//        float rms = 0f;
//        for (int i = 0; i < micSampleBuffer.Length; i++)
//        {
//            rms += micSampleBuffer[i] * micSampleBuffer[i];
//        }
//        rms = Mathf.Sqrt(rms / micSampleBuffer.Length);

//        // Debug audio level
//        if (showDebugVisuals && Time.frameCount % 30 == 0)
//        {
//            Debug.Log($"Audio level: {rms:F6} (threshold: {audioThreshold:F6})");
//        }

//        // Check for silence - using adjusted threshold
//        if (rms < audioThreshold)
//        {
//            silenceTimer += Time.deltaTime;

//            // Show silence detection working
//            if (showDebugVisuals && silenceIndicator != null)
//            {
//                float height = Mathf.Clamp01(silenceTimer / silenceThreshold) * 0.2f;
//                silenceIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);

//                Renderer renderer = silenceIndicator.GetComponent<Renderer>();
//                if (renderer != null)
//                {
//                    renderer.material.color = Color.Lerp(Color.red, Color.white, silenceTimer / silenceThreshold);
//                }
//            }

//            // Stop recording after sustained silence
//            if (silenceTimer >= silenceThreshold)
//            {
//                StopRecording();
//            }
//        }
//        else
//        {
//            // Reset silence timer when sound is detected
//            silenceTimer = 0f;

//            // Reset silence indicator
//            if (showDebugVisuals && silenceIndicator != null)
//            {
//                silenceIndicator.transform.localScale = new Vector3(0.02f, 0f, 0.02f);
//            }
//        }
//    }

//    private void StopRecording()
//    {
//        if (currentState != ConversationState.Recording || !isRecording) return;

//        Microphone.End(null);

//        // Prevent recording from ending too quickly
//        if (recordingTimer < 1.5f)
//        {
//            Debug.Log("Recording too short. Ignored.");
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//            StartListeningForWakeWord();

//            isRecording = false;
//            silenceTimer = 0f;
//            recordingTimer = 0f;
//            return;
//        }

//        if (audioSource.clip != null && audioSource.clip.length > 0)
//        {
//            wavObject.ConvertClipToWav(audioSource.clip);
//            currentState = ConversationState.Processing;
//            UpdateVisualState();
//            StartCoroutine(UploadAndTranscribe());
//        }
//        else
//        {
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//            StartListeningForWakeWord();
//        }

//        isRecording = false;
//        silenceTimer = 0f;
//        recordingTimer = 0f;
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
//                    llmOpenAI.TextToLLM(stt.text);
//                }
//                else
//                {
//                    currentState = ConversationState.Ready;
//                    UpdateVisualState();
//                    StartListeningForWakeWord();
//                }
//            }
//            else
//            {
//                currentState = ConversationState.Ready;
//                UpdateVisualState();
//                StartListeningForWakeWord();
//            }
//        }
//    }

//    private void UpdateSilenceIndicator()
//    {
//        if (!showDebugVisuals || silenceIndicator == null) return;

//        // Only show when recording
//        silenceIndicator.SetActive(isRecording && currentState == ConversationState.Recording);
//    }

//    private void UpdateCooldownIndicator()
//    {
//        if (!showDebugVisuals || stateIndicator == null) return;

//        // Pulse the indicator during cooldown
//        if (isCoolingDown)
//        {
//            float pulse = Mathf.PingPong(Time.time * 3, 1);
//            stateIndicator.transform.localScale = Vector3.one * (0.05f + pulse * 0.05f);

//            Renderer renderer = stateIndicator.GetComponent<Renderer>();
//            if (renderer != null)
//            {
//                renderer.material.color = Color.Lerp(Color.blue, Color.cyan, pulse);
//            }
//        }
//        else
//        {
//            stateIndicator.transform.localScale = Vector3.one * 0.1f;
//        }
//    }

//    private void UpdateStateIndicator()
//    {
//        if (!showDebugVisuals || stateIndicator == null) return;

//        Renderer renderer = stateIndicator.GetComponent<Renderer>();
//        if (renderer == null) return;

//        // Use STT_OpenAI color states
//        switch (currentState)
//        {
//            case ConversationState.Ready:
//                renderer.material.color = defaultColor;
//                break;
//            case ConversationState.Recording:
//                renderer.material.color = recordingColor;
//                break;
//            case ConversationState.Processing:
//                renderer.material.color = processingColor;
//                break;
//        }

//        // If avatar is speaking, use blue
//        if (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
//        {
//            renderer.material.color = Color.blue;
//        }
//    }

//    // Use an event handler for speech completion
//    private void OnSpeechFinished()
//    {
//        // Start cooldown period
//        isCoolingDown = true;
//        cooldownTimer = 0f;
//    }

//    private void OnDestroy()
//    {
//        // Unsubscribe from events
//        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
//        {
//            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnSpeechFinished;
//        }

//        // Stop any active microphone
//        if (Microphone.IsRecording(null))
//        {
//            Microphone.End(null);
//        }

//        // Clean up visual indicators
//        if (showDebugVisuals)
//        {
//            if (listeningIndicator != null) Destroy(listeningIndicator);
//            if (silenceIndicator != null) Destroy(silenceIndicator);
//            if (stateIndicator != null) Destroy(stateIndicator);
//        }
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
    [SerializeField] private string wakeWord = "avatar"; // The wake word to listen for
    [SerializeField] private float silenceThreshold = 8.0f; // Increased to 8 seconds for very long pauses
    [SerializeField] private float cooldownAfterResponse = 1.0f; // Time after response before accepting new wake word
    [SerializeField] private float audioThreshold = 0.003f; // Decreased threshold to be more sensitive
    [SerializeField] private float wakeWordCheckInterval = 2.0f; // How often to check for wake word (seconds)
    [SerializeField] private float initialRecordingGrace = 3.0f; // Increased to 3 seconds grace period
    [SerializeField] private float delayAfterWakeWord = 0.5f; // Delay after wake word before recording starts
    [SerializeField] private float minimumRecordingLength = 1.5f; // Minimum recording length to process
    [SerializeField] private float maxRecordingTime = 60.0f; // Maximum recording time (1 minute)

    [Header("Debug Visualization")]
    [SerializeField] private bool showDebugVisuals = true;
    [SerializeField] private GameObject listeningIndicator;
    [SerializeField] private GameObject silenceIndicator;
    [SerializeField] private GameObject stateIndicator;

    // Private state variables
    private bool isListeningForWakeWord = false;
    private bool isRecording = false;
    private float silenceTimer = 0f;
    private float cooldownTimer = 0f;
    private float recordingTimer = 0f;
    private bool isCoolingDown = false;
    private float[] micSampleBuffer = new float[512]; // Increased buffer size for better analysis
    private AudioClip wakeWordListeningClip;
    private int lastSamplePosition = 0;

    // Wake word detection
    private List<string> potentialWakeWords = new List<string>();
    private float wakeWordLastCheckTime = 0f;

    // New wake word timing variables
    private float wakeWordDetectedTime = -1f;
    private bool waitingToStartRecording = false;

    protected override void Start()
    {
        base.Start(); // Call base to initialize audio source and color settings

        // Create visual indicators for debugging
        if (showDebugVisuals)
        {
            CreateVisualIndicators();
        }

        // Subscribe to the speech completed event
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnSpeechFinished;
        }

        // Start listening for wake word
        StartListeningForWakeWord();
    }

    private void CreateVisualIndicators()
    {
        // Create listening indicator
        if (listeningIndicator == null)
        {
            listeningIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            listeningIndicator.name = "ListeningIndicator";
            listeningIndicator.transform.position = new Vector3(0.3f, 1.5f, 0.5f);
            listeningIndicator.transform.localScale = new Vector3(0.02f, 0.1f, 0.02f);
            listeningIndicator.GetComponent<Collider>().enabled = false;
            listeningIndicator.GetComponent<Renderer>().material.color = Color.cyan;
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
        // Handle cooldown after response finished
        if (isCoolingDown)
        {
            cooldownTimer += Time.deltaTime;
            UpdateCooldownIndicator();

            if (cooldownTimer >= cooldownAfterResponse)
            {
                isCoolingDown = false;
                cooldownTimer = 0f;

                // Start listening for wake word again
                if (!isListeningForWakeWord)
                {
                    StartListeningForWakeWord();
                }
            }
            return;
        }

        // Skip if we're processing or avatar is speaking
        if (currentState == ConversationState.Processing ||
            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (isListeningForWakeWord)
            {
                StopListeningForWakeWord();
            }

            // Update visual indicators
            UpdateStateIndicator();
            return;
        }

        // Check if we're waiting to start recording after wake word detection
        if (waitingToStartRecording && Time.time - wakeWordDetectedTime >= delayAfterWakeWord)
        {
            waitingToStartRecording = false;
            silenceTimer = 0f;
            recordingTimer = 0f;

            audioSource.clip = Microphone.Start(null, false, 60, 16000); // Allow up to 60 seconds
            currentState = ConversationState.Recording;
            isRecording = true;
            UpdateVisualState();

            Debug.Log("Recording started after wake word + delay");
        }

        // Check if recording is active - monitor for silence
        if (isRecording && currentState == ConversationState.Recording)
        {
            recordingTimer += Time.deltaTime;

            // Force stop if max recording time reached
            if (recordingTimer > maxRecordingTime)
            {
                Debug.Log("Maximum recording time reached. Stopping.");
                StopRecording();
                return;
            }

            // Only check for silence after grace period
            if (recordingTimer > initialRecordingGrace)
            {
                CheckForSilence();
            }

            UpdateSilenceIndicator();
        }

        // Check for wake word
        if (isListeningForWakeWord && Time.time - wakeWordLastCheckTime >= wakeWordCheckInterval)
        {
            wakeWordLastCheckTime = Time.time;
            CheckForWakeWord();
        }

        // Update visual indicators
        UpdateStateIndicator();
    }

    private void StartListeningForWakeWord()
    {
        if (isListeningForWakeWord) return;

        // Start microphone to listen continuously
        wakeWordListeningClip = Microphone.Start(null, true, 10, 16000);
        isListeningForWakeWord = true;
        lastSamplePosition = 0;
        wakeWordLastCheckTime = Time.time;

        if (showDebugVisuals && listeningIndicator != null)
        {
            listeningIndicator.SetActive(true);
        }

        Debug.Log("Started listening for wake word: " + wakeWord);
    }

    private void StopListeningForWakeWord()
    {
        if (!isListeningForWakeWord) return;

        if (Microphone.IsRecording(null))
        {
            Microphone.End(null);
        }

        isListeningForWakeWord = false;
        wakeWordListeningClip = null;

        if (showDebugVisuals && listeningIndicator != null)
        {
            listeningIndicator.SetActive(false);
        }

        Debug.Log("Stopped listening for wake word");
    }

    private void CheckForWakeWord()
    {
        if (!isListeningForWakeWord || wakeWordListeningClip == null) return;

        // Get current recording position
        int currentPosition = Microphone.GetPosition(null);
        if (currentPosition < 0) return;

        // Calculate how many new samples we have
        int newSamples = 0;
        if (currentPosition < lastSamplePosition)
        {
            // Wrapped around
            newSamples = (wakeWordListeningClip.samples - lastSamplePosition) + currentPosition;
        }
        else
        {
            newSamples = currentPosition - lastSamplePosition;
        }

        if (newSamples <= 0) return;

        // Process the new audio segment
        StartCoroutine(ProcessAudioSegment(lastSamplePosition, newSamples));

        // Update the last sample position
        lastSamplePosition = currentPosition;
    }

    private IEnumerator ProcessAudioSegment(int startSample, int numSamples)
    {
        if (wakeWordListeningClip == null) yield break;

        // Create a temporary audio clip with just the current segment
        AudioClip segmentClip = AudioClip.Create(
            "WakeWordSegment",
            numSamples,
            wakeWordListeningClip.channels,
            wakeWordListeningClip.frequency,
            false
        );

        // Extract the data from the listening clip
        float[] samples = new float[numSamples];
        wakeWordListeningClip.GetData(samples, startSample);

        // Set the data in our segment clip
        segmentClip.SetData(samples, 0);

        // Create a temporary AudioSource to play this clip
        // This is needed because wavObject.ConvertClipToWav expects an AudioSource with a clip
        GameObject tempObj = new GameObject("TempAudioSource");
        AudioSource tempSource = tempObj.AddComponent<AudioSource>();
        tempSource.clip = segmentClip;

        // Use the existing AI_WAV component to convert the clip
        AI_WAV tempWav = tempObj.AddComponent<AI_WAV>();
        tempWav.ConvertClipToWav(segmentClip);

        // Send to Whisper API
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
                string transcribedText = stt.text.ToLower();

                // Add to potential wake words
                potentialWakeWords.Add(transcribedText);

                // Keep list size manageable
                if (potentialWakeWords.Count > 5)
                {
                    potentialWakeWords.RemoveAt(0);
                }

                // Check if any recent transcriptions contain the wake word
                foreach (string text in potentialWakeWords)
                {
                    if (text.Contains(wakeWord.ToLower()))
                    {
                        Debug.Log("Wake word detected: " + text);

                        // Clear the list
                        potentialWakeWords.Clear();

                        // Start recording for actual query
                        StopListeningForWakeWord();
                        StartRecording();
                        break;
                    }
                }
            }
        }

        // Clean up
        Destroy(tempObj);
    }

    private void StartRecording()
    {
        if (currentState != ConversationState.Ready) return;

        Debug.Log("Wake word detected, preparing to record...");

        waitingToStartRecording = true;
        wakeWordDetectedTime = Time.time;

        // Provide visual feedback
        if (avatarRenderer != null && avatarRenderer.material != null)
        {
            avatarRenderer.material.color = Color.cyan;
        }
    }

    private void CheckForSilence()
    {
        if (!Microphone.IsRecording(null) || audioSource.clip == null) return;

        // Check if we've reached the position in the clip
        int position = Microphone.GetPosition(null);
        if (position < 0 || position >= audioSource.clip.samples) return;

        // Get current audio levels
        audioSource.GetOutputData(micSampleBuffer, 0);

        // Calculate RMS (root mean square) audio level with multiple samples for stability
        float rms = 0f;
        int validSamples = 0;

        for (int i = 0; i < micSampleBuffer.Length; i++)
        {
            // Skip extreme outliers that might be noise
            if (Mathf.Abs(micSampleBuffer[i]) < 0.9f)
            {
                rms += micSampleBuffer[i] * micSampleBuffer[i];
                validSamples++;
            }
        }

        // Prevent division by zero
        if (validSamples > 0)
        {
            rms = Mathf.Sqrt(rms / validSamples);
        }

        // Debug audio level
        if (showDebugVisuals && Time.frameCount % 30 == 0)
        {
            Debug.Log($"Audio level: {rms:F6} (threshold: {audioThreshold:F6}), Silence: {silenceTimer:F1}/{silenceThreshold:F1}s");
        }

        // Check for silence - using adjusted threshold
        if (rms < audioThreshold)
        {
            silenceTimer += Time.deltaTime;

            // Show silence detection working
            if (showDebugVisuals && silenceIndicator != null)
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
                StopRecording();
            }
        }
        else
        {
            // Reset silence timer when sound is detected
            silenceTimer = 0f;

            // Reset silence indicator
            if (showDebugVisuals && silenceIndicator != null)
            {
                silenceIndicator.transform.localScale = new Vector3(0.02f, 0f, 0.02f);
            }
        }
    }

    private void StopRecording()
    {
        if (currentState != ConversationState.Recording || !isRecording) return;

        Microphone.End(null);

        // Prevent recording from ending too quickly
        if (recordingTimer < minimumRecordingLength)
        {
            Debug.Log("Recording too short. Ignored.");
            currentState = ConversationState.Ready;
            UpdateVisualState();
            StartListeningForWakeWord();

            isRecording = false;
            silenceTimer = 0f;
            recordingTimer = 0f;
            return;
        }

        if (audioSource.clip != null && audioSource.clip.length > 0)
        {
            wavObject.ConvertClipToWav(audioSource.clip);
            currentState = ConversationState.Processing;
            UpdateVisualState();
            StartCoroutine(UploadAndTranscribe());
        }
        else
        {
            currentState = ConversationState.Ready;
            UpdateVisualState();
            StartListeningForWakeWord();
        }

        isRecording = false;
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
                    llmOpenAI.TextToLLM(stt.text);
                }
                else
                {
                    currentState = ConversationState.Ready;
                    UpdateVisualState();
                    StartListeningForWakeWord();
                }
            }
            else
            {
                currentState = ConversationState.Ready;
                UpdateVisualState();
                StartListeningForWakeWord();
            }
        }
    }

    private void UpdateSilenceIndicator()
    {
        if (!showDebugVisuals || silenceIndicator == null) return;

        // Only show when recording
        silenceIndicator.SetActive(isRecording && currentState == ConversationState.Recording);
    }

    private void UpdateCooldownIndicator()
    {
        if (!showDebugVisuals || stateIndicator == null) return;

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
        if (!showDebugVisuals || stateIndicator == null) return;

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

    // Use an event handler for speech completion
    private void OnSpeechFinished()
    {
        // Start cooldown period
        isCoolingDown = true;
        cooldownTimer = 0f;
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnSpeechFinished;
        }

        // Stop any active microphone
        if (Microphone.IsRecording(null))
        {
            Microphone.End(null);
        }

        // Clean up visual indicators
        if (showDebugVisuals)
        {
            if (listeningIndicator != null) Destroy(listeningIndicator);
            if (silenceIndicator != null) Destroy(silenceIndicator);
            if (stateIndicator != null) Destroy(stateIndicator);
        }
    }
}
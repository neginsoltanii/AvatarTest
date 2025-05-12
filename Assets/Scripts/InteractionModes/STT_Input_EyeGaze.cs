

using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_EyeGaze : STT_OpenAI
{
    [Header("Eye Gaze Settings")]
    [SerializeField] private float gazeActivationTime = 1.0f;
    [SerializeField] private float cooldownAfterResponse = 3.0f;

    [Header("Speech Detection Settings")]
    [SerializeField] private float speechStartTimeout = 5.0f;
    [SerializeField] private float speechDbThreshold = -40f; // dB threshold for speech detection

    [Header("Silence Detection Settings")]
    [SerializeField] private float silenceDbThreshold = -50f; // dB threshold for silence
    [SerializeField] private float silenceDuration = 2.0f; // How long silence before stopping
    [SerializeField] private int sampleWindow = 128; // Sample window for volume detection

    [Header("Flag Quiz Integration")]
    [SerializeField] private FlagQuizManager flagQuizManager;

    // Visual feedback for debugging
    [SerializeField] private GameObject gazeTimerIndicator;
    [SerializeField] private GameObject silenceIndicator;
    [SerializeField] private GameObject stateIndicator;

    // Private state variables
    private bool isLookingAtAvatar = false;
    private float gazeTimer = 0f;
    private float silenceTimer = 0f;
    private float cooldownTimer = 0f;
    private float recordingTimer = 0f;
    private float speechStartTimer = 0f;
    private bool isCoolingDown = false;

    // Speech detection state
    private bool speechDetected = false;
    private bool isProcessingInput = false;
    private float lastVolumeDb = -100f;
    private Coroutine recordingCoroutine;

    protected override void Start()
    {
        base.Start();

        // Setup avatar components if needed
        if (avatarRenderer != null)
        {
            GameObject avatarObject = avatarRenderer.gameObject;

            if (avatarObject.GetComponent<EyeInteractable>() == null)
            {
                avatarObject.AddComponent<EyeInteractable>();
                Debug.Log("Added EyeInteractable component to avatar");
            }

            if (avatarObject.GetComponent<Rigidbody>() == null)
            {
                Rigidbody rb = avatarObject.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
                Debug.Log("Added Rigidbody component to avatar");
            }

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

        CreateVisualIndicators();

        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;
        }
    }

    private void CreateVisualIndicators()
    {
        if (gazeTimerIndicator == null)
        {
            gazeTimerIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gazeTimerIndicator.name = "GazeTimerIndicator";
            gazeTimerIndicator.transform.position = new Vector3(0.3f, 1.5f, 0.5f);
            gazeTimerIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
            gazeTimerIndicator.GetComponent<Collider>().enabled = false;
            gazeTimerIndicator.GetComponent<Renderer>().material.color = Color.yellow;
        }

        if (silenceIndicator == null)
        {
            silenceIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            silenceIndicator.name = "SilenceIndicator";
            silenceIndicator.transform.position = new Vector3(0.3f, 1.7f, 0.5f);
            silenceIndicator.transform.localScale = new Vector3(0.02f, 0, 0.02f);
            silenceIndicator.GetComponent<Collider>().enabled = false;
            silenceIndicator.GetComponent<Renderer>().material.color = Color.red;
        }

        if (stateIndicator == null)
        {
            stateIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            stateIndicator.name = "StateIndicator";
            stateIndicator.transform.position = new Vector3(-0.3f, 1.5f, 0.5f);
            stateIndicator.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            stateIndicator.GetComponent<Collider>().enabled = false;
            UpdateStateIndicator();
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

        // Handle cooldown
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

        // Skip if processing or avatar is speaking
        if (currentState == ConversationState.Processing ||
            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (gazeTimer > 0) gazeTimer = 0f;
            UpdateGazeTimerIndicator();
            UpdateStateIndicator();
            return;
        }

        // Handle eye gaze detection
        if (avatarRenderer != null)
        {
            EyeInteractable interactable = avatarRenderer.gameObject.GetComponent<EyeInteractable>();
            if (interactable != null)
            {
                if (interactable.IsHovered)
                {
                    if (!isLookingAtAvatar)
                    {
                        isLookingAtAvatar = true;
                        gazeTimer = 0f;
                    }

                    gazeTimer += Time.deltaTime;

                    if (currentState == ConversationState.Ready && !IsAgentBusy() && gazeTimer >= gazeActivationTime)
                    {
                        StartSpeaking();
                    }
                }
                else
                {
                    if (isLookingAtAvatar)
                    {
                        isLookingAtAvatar = false;
                        gazeTimer = 0f;
                    }
                }
            }
            else
            {
                Debug.LogWarning("Avatar does not have EyeInteractable component attached!");
            }
        }

        UpdateGazeTimerIndicator();
        UpdateStateIndicator();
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

            // Get current volume in dB
            lastVolumeDb = GetMicrophoneVolumeDb();

            if (Time.frameCount % 10 == 0) // Log every 10 frames
            {
                Debug.Log($"Volume: {lastVolumeDb:F1} dB, Speech: {speechDetected}, SilenceTimer: {silenceTimer:F2}");
            }

            // Check for speech
            if (lastVolumeDb > speechDbThreshold)
            {
                if (!speechDetected)
                {
                    Debug.Log($"Speech detected at {lastVolumeDb:F1} dB");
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
                    Debug.Log($"Silence threshold reached after {recordingTimer:F1}s of recording");
                    StopSpeaking();
                    yield break;
                }
            }

            // Check for speech start timeout
            if (!speechDetected && speechStartTimer >= speechStartTimeout)
            {
                Debug.Log("Speech start timeout reached - stopping recording");
                StopSpeaking();
                yield break;
            }

            UpdateSilenceIndicator();
            yield return null;
        }
    }

    private void UpdateGazeTimerIndicator()
    {
        if (gazeTimerIndicator == null) return;

        if (currentState != ConversationState.Ready)
        {
            gazeTimerIndicator.SetActive(false);
            return;
        }

        gazeTimerIndicator.SetActive(true);

        float normalizedTimer = Mathf.Clamp01(gazeTimer / gazeActivationTime);
        float height = normalizedTimer * 0.2f;

        gazeTimerIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);

        Renderer renderer = gazeTimerIndicator.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.Lerp(Color.yellow, Color.green, normalizedTimer);
        }
    }

    private void UpdateSilenceIndicator()
    {
        if (silenceIndicator == null) return;

        silenceIndicator.SetActive(currentState == ConversationState.Recording);

        if (currentState == ConversationState.Recording)
        {
            float height = 0f;
            Renderer renderer = silenceIndicator.GetComponent<Renderer>();

            if (speechDetected && silenceTimer > 0)
            {
                // Show silence timer progress
                height = Mathf.Clamp01(silenceTimer / silenceDuration) * 0.2f;
                if (renderer != null)
                    renderer.material.color = Color.Lerp(Color.red, Color.white, silenceTimer / silenceDuration);
            }
            else if (speechDetected)
            {
                // Active speech
                height = 0.05f;
                if (renderer != null)
                    renderer.material.color = Color.blue;
            }
            else
            {
                // Waiting for speech
                height = 0.02f;
                if (renderer != null)
                    renderer.material.color = Color.yellow;
            }

            silenceIndicator.transform.localScale = new Vector3(0.02f, height, 0.02f);
        }
    }

    private void UpdateCooldownIndicator()
    {
        if (stateIndicator == null) return;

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

        if (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking)
        {
            renderer.material.color = Color.blue;
        }
    }

    private void StartSpeaking()
    {
        if (currentState != ConversationState.Ready) return;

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

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }

        // Start the microphone
        audioSource.clip = Microphone.Start(null, true, 30, 44100);
        currentState = ConversationState.Recording;
        UpdateVisualState();

        // Start the recording coroutine
        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
        }

        recordingCoroutine = StartCoroutine(RecordingCoroutine());


        Debug.Log("Started recording, waiting for speech...");
    }

    private void StopSpeaking()
    {
        if (currentState != ConversationState.Recording) return;

        // Stop the recording coroutine
        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
            recordingCoroutine = null;
        }

        Microphone.End(null);

        // Record activation end in experiment controller
        if (experimentController != null)
            experimentController.RecordAgentActivationEnd();


        if (audioSource.clip != null && audioSource.clip.length > 0)
        {
            Debug.Log($"Stopping recording after {recordingTimer:F1}s");

            if (experimentController != null)
                experimentController.RecordAgentActivationEnd();

            wavObject.ConvertClipToWav(audioSource.clip);
            currentState = ConversationState.Processing;
            UpdateVisualState();

            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(true);
            }

            StartCoroutine(UploadAndTranscribe());
        }
        else
        {
            Debug.Log("No audio recorded");
            currentState = ConversationState.Ready;
            isProcessingInput = false;
            UpdateVisualState();

            if (flagQuizManager != null && isInQuizMode)
            {
                flagQuizManager.SetAgentBusyState(false);
            }
        }

        // Reset timers
        silenceTimer = 0f;
        recordingTimer = 0f;
        speechStartTimer = 0f;
        speechDetected = false;
    }

    //private IEnumerator UploadAndTranscribe()
    //{
    //    WWWForm form = new WWWForm();
    //    form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
    //    form.AddField("model", "whisper-1");

    //    using (UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
    //    {
    //        req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

    //        yield return req.SendWebRequest();

    //        if (req.result == UnityWebRequest.Result.Success)
    //        {
    //            var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);

    //            if (!string.IsNullOrEmpty(stt.text))
    //            {
    //                Debug.Log("Transcribed: " + stt.text);

    //                llmOpenAI.TextToLLM(stt.text);

    //                if (flagQuizManager != null && isInQuizMode)
    //                {
    //                    flagQuizManager.TriggerAgent();
    //                }
    //            }
    //            else
    //            {
    //                Debug.LogWarning("Empty transcription result");
    //                currentState = ConversationState.Ready;
    //                isProcessingInput = false;
    //                UpdateVisualState();

    //                if (flagQuizManager != null && isInQuizMode)
    //                {
    //                    flagQuizManager.SetAgentBusyState(false);
    //                }
    //            }
    //        }
    //        else
    //        {
    //            Debug.LogError("STT API Request failed: " + req.error);
    //            currentState = ConversationState.Ready;
    //            isProcessingInput = false;
    //            UpdateVisualState();

    //            if (flagQuizManager != null && isInQuizMode)
    //            {
    //                flagQuizManager.SetAgentBusyState(false);
    //            }
    //        }

    //        currentState = ConversationState.Ready;
    //        UpdateVisualState();
    //    }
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
                    Debug.Log("Transcribed: " + stt.text);

                    // Record transcription in experiment controller
                    //if (experimentController != null)
                    //    experimentController.RecordTranscribedSpeech(stt.text);

                    // Get current clue number from FlagQuizManager
                    int currentClue = flagQuizManager != null ? flagQuizManager.currentClueIndex + 1 : 1;

                    // Record transcription with clue number
                    if (experimentController != null)
                        experimentController.RecordTranscribedSpeech(stt.text, currentClue);

                    llmOpenAI.TextToLLM(stt.text);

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

                if (flagQuizManager != null && isInQuizMode)
                {
                    flagQuizManager.SetAgentBusyState(false);
                }
            }

            currentState = ConversationState.Ready;
            UpdateVisualState();
        }
    }

    //public override void HandleLLMResponse(string response)
    //{
    //    base.HandleLLMResponse(response);

    //    if (flagQuizManager != null && isInQuizMode)
    //    {
    //        flagQuizManager.SetAgentBusyState(true);
    //    }
    //}

    public override void HandleLLMResponse(string response)
    {
        base.HandleLLMResponse(response);

        // Record LLM response in experiment controller
        // Get current clue number from FlagQuizManager
        int currentClue = flagQuizManager != null ? flagQuizManager.currentClueIndex + 1 : 1;

        // Record LLM response with clue number
        if (experimentController != null)
            experimentController.RecordLLMResponse(response, currentClue);

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(true);
        }
    }

    public override void HandleLLMError(string error)
    {
        base.HandleLLMError(error);
        isProcessingInput = false;

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(false);
        }
    }

    public override void HandleSpeechCompleted()
    {
        base.HandleSpeechCompleted();
        isProcessingInput = false;

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(false);
        }
    }

    private void OnAgentFinishedSpeaking()
    {
        isProcessingInput = false;

        isCoolingDown = true;
        cooldownTimer = 0f;

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
    }



    protected override void UpdateVisualState()
    {
        base.UpdateVisualState();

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

        if (gazeTimerIndicator != null) Destroy(gazeTimerIndicator);
        if (silenceIndicator != null) Destroy(silenceIndicator);
        if (stateIndicator != null) Destroy(stateIndicator);
    }
}
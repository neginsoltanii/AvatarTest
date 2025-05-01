//using System.Collections;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_Input_VoiceActivated_Fixed : STT_OpenAI
//{
//    [Header("Voice Activation Settings")]
//    [SerializeField] private float activationThreshold = 0.005f; // Sound level to trigger recording
//    [SerializeField] private float silenceThreshold = 2.0f; // Seconds of silence before ending
//    [SerializeField] private float silenceLevel = 0.005f; // Audio level considered as silence
//    [SerializeField] private float maxRecordingTime = 30.0f; // Maximum recording time

//    [Header("Debug")]
//    [SerializeField] private bool showDebugLogs = true; // Enable console logs

//    // State variables
//    private bool isListeningForVoice = false;
//    private bool isRecording = false;
//    private float silenceTimer = 0f;
//    private float recordingTimer = 0f;
//    private float[] listenSampleBuffer = new float[1024]; // Buffer for detecting voice
//    private float[] silenceSampleBuffer = new float[256]; // Buffer for detecting silence
//    private AudioClip listeningClip;

//    protected override void Start()
//    {
//        base.Start();

//        // Start listening for voice
//        StartListeningForVoice();
//    }

//    private void OnDestroy()
//    {
//        // Stop any active microphone
//        if (Microphone.IsRecording(null))
//        {
//            Microphone.End(null);
//        }
//    }

//    private void Update()
//    {
//        // Skip if we're processing or avatar is speaking
//        if (currentState == ConversationState.Processing ||
//            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
//        {
//            if (isListeningForVoice)
//            {
//                StopListeningForVoice();
//            }
//            return;
//        }

//        // If not listening and ready, start listening
//        if (!isListeningForVoice && currentState == ConversationState.Ready &&
//            !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
//        {
//            StartListeningForVoice();
//        }

//        // If we're listening, check for voice activation
//        if (isListeningForVoice && !isRecording && currentState == ConversationState.Ready)
//        {
//            CheckForVoiceActivation();
//        }

//        // If we're recording, check for silence
//        if (isRecording && currentState == ConversationState.Recording)
//        {
//            recordingTimer += Time.deltaTime;

//            // Stop if maximum time reached
//            if (recordingTimer >= maxRecordingTime)
//            {
//                StopRecording();
//                return;
//            }

//            CheckForSilence();
//        }
//    }

//    private void StartListeningForVoice()
//    {
//        if (isListeningForVoice) return;

//        listeningClip = Microphone.Start(null, true, 10, 16000);
//        isListeningForVoice = true;
//        if (showDebugLogs) Debug.Log("Started listening for voice activation");
//    }

//    private void StopListeningForVoice()
//    {
//        if (!isListeningForVoice) return;

//        // Only end microphone if we're not recording
//        if (Microphone.IsRecording(null) && !isRecording)
//        {
//            Microphone.End(null);
//        }

//        isListeningForVoice = false;
//        if (showDebugLogs) Debug.Log("Stopped listening for voice");
//    }

//    private void CheckForVoiceActivation()
//    {
//        if (!isListeningForVoice || listeningClip == null) return;

//        // Get current microphone position
//        int micPos = Microphone.GetPosition(null);
//        if (micPos < listenSampleBuffer.Length) return; // Wait for buffer to fill

//        // Calculate start position to read from (go back by buffer length)
//        int startPos = micPos - listenSampleBuffer.Length;
//        if (startPos < 0) startPos += listeningClip.samples; // Handle wrap-around

//        // Get the audio data directly from the clip
//        listeningClip.GetData(listenSampleBuffer, startPos);

//        // Calculate RMS (root mean square) audio level
//        float rms = 0f;
//        for (int i = 0; i < listenSampleBuffer.Length; i++)
//        {
//            rms += listenSampleBuffer[i] * listenSampleBuffer[i];
//        }
//        rms = Mathf.Sqrt(rms / listenSampleBuffer.Length);

//        // Log audio level occasionally
//        if (showDebugLogs && Time.frameCount % 60 == 0)
//        {
//            Debug.Log($"Mic RMS: {rms:F6} (activation threshold: {activationThreshold:F6})");
//        }

//        // If audio level exceeds threshold, start recording
//        if (rms > activationThreshold && currentState == ConversationState.Ready)
//        {
//            StopListeningForVoice();
//            StartRecording();
//        }
//    }

//    private void StartRecording()
//    {
//        if (currentState != ConversationState.Ready) return;

//        silenceTimer = 0f;
//        recordingTimer = 0f;
//        isRecording = true;

//        audioSource.clip = Microphone.Start(null, false, (int)maxRecordingTime, 16000);
//        currentState = ConversationState.Recording;
//        UpdateVisualState();

//        if (showDebugLogs) Debug.Log("Started recording - voice detected");
//    }

//    private void CheckForSilence()
//    {
//        if (!Microphone.IsRecording(null) || audioSource.clip == null) return;

//        // Get current position in recording
//        int position = Microphone.GetPosition(null);
//        if (position < silenceSampleBuffer.Length) return;

//        // Calculate buffer to read
//        int startPosition = position - silenceSampleBuffer.Length;
//        if (startPosition < 0) startPosition += audioSource.clip.samples;

//        // Get latest audio data
//        audioSource.clip.GetData(silenceSampleBuffer, startPosition);

//        // Calculate audio level
//        float rms = 0f;
//        for (int i = 0; i < silenceSampleBuffer.Length; i++)
//        {
//            rms += silenceSampleBuffer[i] * silenceSampleBuffer[i];
//        }
//        rms = Mathf.Sqrt(rms / silenceSampleBuffer.Length);

//        // Log audio level occasionally
//        if (showDebugLogs && Time.frameCount % 60 == 0)
//        {
//            Debug.Log($"Recording RMS: {rms:F6} (silence level: {silenceLevel:F6}), Silence timer: {silenceTimer:F1}/{silenceThreshold:F1}s");
//        }

//        // Check for silence
//        if (rms < silenceLevel)
//        {
//            silenceTimer += Time.deltaTime;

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
//            StartCoroutine(ProcessAudio());
//        }
//        else
//        {
//            currentState = ConversationState.Ready;
//            UpdateVisualState();
//            StartListeningForVoice();
//        }

//        isRecording = false;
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
//                    llmOpenAI.TextToLLM(stt.text);
//                }
//                else
//                {
//                    // No text detected
//                    currentState = ConversationState.Ready;
//                    UpdateVisualState();
//                    StartListeningForVoice();
//                }
//            }
//            else
//            {
//                // Error in request
//                Debug.LogError("Error in STT request: " + req.error);
//                currentState = ConversationState.Ready;
//                UpdateVisualState();
//                StartListeningForVoice();
//            }
//        }
//    }
//}



using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_VoiceActivated_Fixed : STT_OpenAI
{
    [Header("Voice Activation Settings")]
    [SerializeField] private float activationThreshold = 0.005f;
    [SerializeField] private float silenceThreshold = 2.0f;
    [SerializeField] private float silenceLevel = 0.005f;
    [SerializeField] private float maxRecordingTime = 30.0f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    [Header("Quiz Manager")]
    [SerializeField] private FlagQuizManager flagQuizManager;
    private bool isInQuizMode = true;

    // State variables
    private bool isListeningForVoice = false;
    private bool isRecording = false;
    private float silenceTimer = 0f;
    private float recordingTimer = 0f;
    private float[] listenSampleBuffer = new float[1024];
    private float[] silenceSampleBuffer = new float[256];
    private AudioClip listeningClip;

    protected override void Start()
    {
        base.Start();
        StartListeningForVoice();

        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
        {
            llmOpenAI.ttsOpenAI.OnSpeechCompleted += OnSpeechFinished;
        }
    }

    private void OnDestroy()
    {
        if (llmOpenAI != null && llmOpenAI.ttsOpenAI != null)
            llmOpenAI.ttsOpenAI.OnSpeechCompleted -= OnSpeechFinished;

        if (Microphone.IsRecording(null))
            Microphone.End(null);
    }

    private void Update()
    {
        if (currentState == ConversationState.Processing || (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            if (isListeningForVoice)
                StopListeningForVoice();

            UpdateFlagQuizManagerBusyState(true);
            return;
        }

        UpdateFlagQuizManagerBusyState(false);

        if (!isListeningForVoice && currentState == ConversationState.Ready &&
            !(llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            StartListeningForVoice();
        }

        if (isListeningForVoice && !isRecording && currentState == ConversationState.Ready)
        {
            CheckForVoiceActivation();
        }

        if (isRecording && currentState == ConversationState.Recording)
        {
            recordingTimer += Time.deltaTime;

            if (recordingTimer >= maxRecordingTime)
            {
                StopRecording();
                return;
            }

            CheckForSilence();
        }
    }

    private void UpdateFlagQuizManagerBusyState(bool isBusy)
    {
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.SetAgentBusyState(isBusy);
        }
    }

    private void StartListeningForVoice()
    {
        if (isListeningForVoice) return;

        listeningClip = Microphone.Start(null, true, 10, 16000);
        isListeningForVoice = true;
        if (showDebugLogs) Debug.Log("Started listening for voice activation");
    }

    private void StopListeningForVoice()
    {
        if (!isListeningForVoice) return;

        if (Microphone.IsRecording(null) && !isRecording)
            Microphone.End(null);

        isListeningForVoice = false;
        if (showDebugLogs) Debug.Log("Stopped listening for voice");
    }

    private void CheckForVoiceActivation()
    {
        if (!isListeningForVoice || listeningClip == null) return;

        int micPos = Microphone.GetPosition(null);
        if (micPos < listenSampleBuffer.Length) return;

        int startPos = micPos - listenSampleBuffer.Length;
        if (startPos < 0) startPos += listeningClip.samples;

        listeningClip.GetData(listenSampleBuffer, startPos);

        float rms = 0f;
        for (int i = 0; i < listenSampleBuffer.Length; i++)
        {
            rms += listenSampleBuffer[i] * listenSampleBuffer[i];
        }
        rms = Mathf.Sqrt(rms / listenSampleBuffer.Length);

        if (showDebugLogs && Time.frameCount % 60 == 0)
        {
            Debug.Log($"Mic RMS: {rms:F6} (activation threshold: {activationThreshold:F6})");
        }

        if (rms > activationThreshold && currentState == ConversationState.Ready)
        {
            StopListeningForVoice();
            StartRecording();
        }
    }

    private void StartRecording()
    {
        if (currentState != ConversationState.Ready) return;

        silenceTimer = 0f;
        recordingTimer = 0f;
        isRecording = true;

        audioSource.clip = Microphone.Start(null, false, (int)maxRecordingTime, 16000);
        currentState = ConversationState.Recording;
        UpdateVisualState();

        if (showDebugLogs) Debug.Log("Started recording - voice detected");

        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.TriggerAgent();
        }
    }

    private void CheckForSilence()
    {
        if (!Microphone.IsRecording(null) || audioSource.clip == null) return;

        int position = Microphone.GetPosition(null);
        if (position < silenceSampleBuffer.Length) return;

        int startPosition = position - silenceSampleBuffer.Length;
        if (startPosition < 0) startPosition += audioSource.clip.samples;

        audioSource.clip.GetData(silenceSampleBuffer, startPosition);

        float rms = 0f;
        for (int i = 0; i < silenceSampleBuffer.Length; i++)
        {
            rms += silenceSampleBuffer[i] * silenceSampleBuffer[i];
        }
        rms = Mathf.Sqrt(rms / silenceSampleBuffer.Length);

        if (showDebugLogs && Time.frameCount % 60 == 0)
        {
            Debug.Log($"Recording RMS: {rms:F6} (silence level: {silenceLevel:F6}), Silence timer: {silenceTimer:F1}/{silenceThreshold:F1}s");
        }

        if (rms < silenceLevel)
        {
            silenceTimer += Time.deltaTime;

            if (silenceTimer >= silenceThreshold)
            {
                StopRecording();
            }
        }
        else
        {
            silenceTimer = 0f;
        }
    }

    private void StopRecording()
    {
        if (currentState != ConversationState.Recording || !isRecording) return;

        Microphone.End(null);

        if (audioSource.clip != null && audioSource.clip.length > 0)
        {
            wavObject.ConvertClipToWav(audioSource.clip);
            currentState = ConversationState.Processing;
            UpdateVisualState();
            StartCoroutine(ProcessAudio());
        }
        else
        {
            currentState = ConversationState.Ready;
            UpdateVisualState();
            StartListeningForVoice();
        }

        isRecording = false;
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
                    llmOpenAI.TextToLLM(stt.text);
                }
                else
                {
                    currentState = ConversationState.Ready;
                    UpdateVisualState();
                    StartListeningForVoice();
                }
            }
            else
            {
                Debug.LogError("Error in STT request: " + req.error);
                currentState = ConversationState.Ready;
                UpdateVisualState();
                StartListeningForVoice();
            }
        }
    }

    private void OnSpeechFinished()
    {
        if (flagQuizManager != null && isInQuizMode)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
    }
}

//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Networking;

//public class STT_HF_OpenAI : MonoBehaviour
//{
//    [SerializeField]
//    private string HF_INF_API_KEY;
//    const string STT_API_URI = "https://api-inference.huggingface.co/models/openai/whisper-tiny";      //POST URI

//    [SerializeField]
//    private LLM_Groq llmGroq;  // Reference to your LLM component

//    AI_WAV wavObject;  // Object that holds stream and methods for WAV

//    private bool isRecording = false;

//    private void Start()
//    {
//        wavObject = GetComponent<AI_WAV>();  // Start with a clean stream

//        // Make sure we have the LLM component
//        if (llmGroq == null)
//        {
//            llmGroq = GetComponent<LLM_Groq>();

//            if (llmGroq == null)
//            {
//                Debug.LogError("LLM_Groq component not found! Please assign it in the inspector or add it to this GameObject.");
//            }
//        }
//    }

//    private void Update()
//    {
//        // When space is pressed, toggle recording state
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            if (!isRecording)
//            {
//                StartSpeaking();
//                isRecording = true;
//            }
//            else
//            {
//                StopSpeaking();
//                isRecording = false;
//            }
//        }
//    }

//    private void StartSpeaking()
//    {
//        // Setup the AudioSource for reading
//        AudioSource aud = GetComponent<AudioSource>();

//        Debug.Log("Start recording");
//        aud.clip = Microphone.Start(null, false, 30, 11025);    // Use default mic
//    }

//    private void StopSpeaking()
//    {
//        Debug.Log("Stopping recording");
//        Microphone.End(null);

//        AudioSource aud = GetComponent<AudioSource>();
//        wavObject.ConvertClipToWav(aud.clip);       // wavObject now holds the WAV stream data
//        StartCoroutine(STT());                      // Call STT cloud service
//    }

//    // REST API Call using the converted WAV stream buffer
//    IEnumerator STT()
//    {
//        // Set up the UnityWebRequest
//        UnityWebRequest request = new UnityWebRequest(STT_API_URI, "POST");

//        // Audio must be converted to WAV before this is called!
//        request.uploadHandler = new UploadHandlerRaw(wavObject.stream.GetBuffer());
//        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();

//        // Headers
//        request.SetRequestHeader("Content-Type", "application/json");
//        request.SetRequestHeader("Authorization", "Bearer " + HF_INF_API_KEY);

//        // Send the request and decompress the multimedia response
//        yield return request.SendWebRequest();

//        if (request.result == UnityWebRequest.Result.Success)
//        {
//            string responseText = request.downloadHandler.text;
//            SpeechToTextData sttResponse = JsonUtility.FromJson<SpeechToTextData>(responseText);

//            // Extract the "Content" section, text
//            Debug.Log("Transcribed text: " + sttResponse.text);

//            // Send directly to LLM component
//            if (llmGroq != null && !string.IsNullOrEmpty(sttResponse.text))
//            {
//                llmGroq.TextToLLM(sttResponse.text);
//            }
//            else
//            {
//                Debug.LogWarning("Cannot send text to LLM: Component is missing or text is empty.");
//            }
//        }
//        else
//        {
//            Debug.LogError("API request failed: " + request.error);
//        }
//    }

//    // JSON Output Class representation
//    [Serializable]
//    public class SpeechToTextData
//    {
//        public string text;
//    }
//}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR;

public class STT_HF_OpenAI : MonoBehaviour
{
    [SerializeField]
    private string HF_INF_API_KEY;
    const string STT_API_URI = "https://api-inference.huggingface.co/models/openai/whisper-tiny";

    [SerializeField]
    private LLM_Groq llmGroq;  // Reference to your LLM component

    [SerializeField]
    private Renderer avatarRenderer;  // Assign your sphere's renderer in the inspector

    // Define colors for different states
    [SerializeField]
    private Color recordingColor = Color.green;
    [SerializeField]
    private Color processingColor = Color.yellow;
    [SerializeField]
    private Color speakingColor = Color.blue;
    [SerializeField]
    private Color defaultColor = Color.red;

    // Add text mesh for status display (optional)
    [SerializeField]
    private TextMesh statusText;

    AI_WAV wavObject;  // Object that holds stream and methods for WAV

    // State machine for conversation flow
    private enum ConversationState
    {
        Ready,
        Recording,
        Processing,
        Speaking
    }

    private ConversationState currentState = ConversationState.Ready;

    // Lists to store the detected devices
    private List<InputDevice> leftHandDevices = new List<InputDevice>();
    private List<InputDevice> rightHandDevices = new List<InputDevice>();

    // Track previous trigger state to detect changes
    private bool previousLeftTriggerValue = false;
    private bool previousRightTriggerValue = false;

    private void Start()
    {
        wavObject = GetComponent<AI_WAV>();  // Start with a clean stream

        // Make sure we have the LLM component
        if (llmGroq == null)
        {
            llmGroq = GetComponent<LLM_Groq>();

            if (llmGroq == null)
            {
                Debug.LogError("LLM_Groq component not found! Please assign it in the inspector or add it to this GameObject.");
            }
        }

        // If no avatar renderer is assigned, try to get it from this GameObject
        if (avatarRenderer == null)
        {
            avatarRenderer = GetComponent<Renderer>();
            if (avatarRenderer == null)
            {
                Debug.LogWarning("No renderer found. Color feedback won't work.");
            }
        }

        // Set initial color and state
        UpdateVisualState();

        // Initialize controller devices
        InitializeControllers();

        // Subscribe to events from LLM and TTS
        if (llmGroq != null)
        {
            llmGroq.OnLLMResponseReceived += HandleLLMResponse;
            llmGroq.OnLLMError += HandleLLMError;

            if (llmGroq.ttsSFSimba != null)
            {
                llmGroq.ttsSFSimba.OnSpeechCompleted += HandleSpeechCompleted;
            }
        }
    }

    private void InitializeControllers()
    {
        // Get all devices with characteristics for the left hand controller
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Left,
            leftHandDevices);

        // Get all devices with characteristics for the right hand controller
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right,
            rightHandDevices);

        Debug.Log($"Found {leftHandDevices.Count} left hand devices and {rightHandDevices.Count} right hand devices");
    }

    private void Update()
    {
        // Check if we need to refresh our device lists
        if (leftHandDevices.Count == 0 || rightHandDevices.Count == 0)
        {
            InitializeControllers();
        }

        // Check left controller trigger
        bool leftTriggerValue = false;
        if (leftHandDevices.Count > 0 && leftHandDevices[0].TryGetFeatureValue(CommonUsages.triggerButton, out leftTriggerValue))
        {
            // Trigger was just pressed down
            if (leftTriggerValue && !previousLeftTriggerValue)
            {
                HandleTriggerPress();
            }
            previousLeftTriggerValue = leftTriggerValue;
        }

        // Check right controller trigger
        bool rightTriggerValue = false;
        if (rightHandDevices.Count > 0 && rightHandDevices[0].TryGetFeatureValue(CommonUsages.triggerButton, out rightTriggerValue))
        {
            // Trigger was just pressed down
            if (rightTriggerValue && !previousRightTriggerValue)
            {
                HandleTriggerPress();
            }
            previousRightTriggerValue = rightTriggerValue;
        }

        // Keep keyboard functionality as backup (especially for testing in editor)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HandleTriggerPress();
        }
    }

    private void HandleTriggerPress()
    {
        switch (currentState)
        {
            case ConversationState.Ready:
                StartRecording();
                break;

            case ConversationState.Recording:
                StopRecordingAndProcess();
                break;

            case ConversationState.Processing:
                // Do nothing when processing - show feedback
                Debug.Log("Please wait, still processing your previous request...");
                ShowTemporaryMessage("Processing...");
                break;

            case ConversationState.Speaking:
                // Optional: Allow interrupting speech
                // ResetToReadyState();
                Debug.Log("Please wait, I'm still speaking...");
                ShowTemporaryMessage("Still speaking...");
                break;
        }
    }

    private void StartRecording()
    {
        // Setup the AudioSource for reading
        AudioSource aud = GetComponent<AudioSource>();
        if (aud == null)
        {
            aud = gameObject.AddComponent<AudioSource>();
        }

        Debug.Log("Start recording");
        aud.clip = Microphone.Start(null, false, 30, 11025);    // Use default mic

        // Change state
        currentState = ConversationState.Recording;
        UpdateVisualState();
    }

    private void StopRecordingAndProcess()
    {
        Debug.Log("Stopping recording");
        Microphone.End(null);

        // Change state
        currentState = ConversationState.Processing;
        UpdateVisualState();

        AudioSource aud = GetComponent<AudioSource>();
        wavObject.ConvertClipToWav(aud.clip);       // wavObject now holds the WAV stream data
        StartCoroutine(STT());                      // Call STT cloud service
    }

    private void UpdateVisualState()
    {
        // Update avatar color based on state
        Color stateColor = defaultColor;
        string statusMessage = "Ready";

        switch (currentState)
        {
            case ConversationState.Ready:
                stateColor = defaultColor;
                statusMessage = "Ready";
                break;

            case ConversationState.Recording:
                stateColor = recordingColor;
                statusMessage = "Recording...";
                break;

            case ConversationState.Processing:
                stateColor = processingColor;
                statusMessage = "Processing...";
                break;

            case ConversationState.Speaking:
                stateColor = speakingColor;
                statusMessage = "Speaking...";
                break;
        }

        // Update renderer color
        if (avatarRenderer != null && avatarRenderer.material != null)
        {
            avatarRenderer.material.color = stateColor;
        }

        // Update status text if available
        if (statusText != null)
        {
            statusText.text = statusMessage;
        }
    }

    // Show a temporary message above the avatar (if statusText is assigned)
    private void ShowTemporaryMessage(string message)
    {
        if (statusText != null)
        {
            StartCoroutine(FlashMessage(message));
        }
    }

    private IEnumerator FlashMessage(string message)
    {
        string originalText = statusText.text;
        statusText.text = message;

        yield return new WaitForSeconds(1.5f);

        // Only restore text if it hasn't been changed by other processes
        if (statusText.text == message)
        {
            statusText.text = originalText;
        }
    }

    // Event Handlers
    private void HandleLLMResponse(string response)
    {
        Debug.Log("LLM response received, transitioning to Speaking state");
        currentState = ConversationState.Speaking;
        UpdateVisualState();
    }

    private void HandleLLMError(string error)
    {
        Debug.LogError("LLM error: " + error);
        currentState = ConversationState.Ready;
        UpdateVisualState();
        ShowTemporaryMessage("Error: Try again");
    }

    // Called when speech synthesis completes
    private void HandleSpeechCompleted()
    {
        Debug.Log("Speech completed, returning to Ready state");
        currentState = ConversationState.Ready;
        UpdateVisualState();
    }

    // REST API Call using the converted WAV stream buffer
    IEnumerator STT()
    {
        // Set up the UnityWebRequest
        UnityWebRequest request = new UnityWebRequest(STT_API_URI, "POST");

        // Audio must be converted to WAV before this is called!
        request.uploadHandler = new UploadHandlerRaw(wavObject.stream.GetBuffer());
        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();

        // Headers
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + HF_INF_API_KEY);

        // Send the request and decompress the multimedia response
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string responseText = request.downloadHandler.text;
            SpeechToTextData sttResponse = JsonUtility.FromJson<SpeechToTextData>(responseText);

            // Extract the "Content" section, text
            string transcribedText = sttResponse.text?.Trim();
            Debug.Log("Transcribed text: " + transcribedText);

            // Send directly to LLM component
            if (llmGroq != null && !string.IsNullOrEmpty(transcribedText))
            {
                llmGroq.TextToLLM(transcribedText);
                // State will be updated via event handlers
            }
            else
            {
                Debug.LogWarning("Cannot send text to LLM: Component is missing or text is empty.");
                // Reset state if we couldn't process
                currentState = ConversationState.Ready;
                UpdateVisualState();

                if (string.IsNullOrEmpty(transcribedText))
                {
                    ShowTemporaryMessage("No speech detected");
                }
            }
        }
        else
        {
            Debug.LogError("STT API Request failed: " + request.error);
            // Reset state on error
            currentState = ConversationState.Ready;
            UpdateVisualState();
            ShowTemporaryMessage("STT Error");
        }
    }

    // JSON Output Class representation
    [Serializable]
    public class SpeechToTextData
    {
        public string text;
    }

    // Clean up event subscriptions
    private void OnDestroy()
    {
        if (llmGroq != null)
        {
            llmGroq.OnLLMResponseReceived -= HandleLLMResponse;
            llmGroq.OnLLMError -= HandleLLMError;

            if (llmGroq.ttsSFSimba != null)
            {
                llmGroq.ttsSFSimba.OnSpeechCompleted -= HandleSpeechCompleted;
            }
        }
    }
}
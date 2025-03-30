using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class STT_Input_EyeGaze : STT_OpenAI
{
    [Header("Eye Gaze Settings")]
    [SerializeField] private float gazeActivationTime = 1.0f; // Time in seconds to look at avatar before recording starts

    private bool isLookingAtAvatar = false;
    private float gazeTimer = 0f;
    private EyeInteractable avatarInteractable;

    protected override void Start()
    {
        base.Start();

        // Make sure your avatar has the EyeInteractable component
        if (avatarRenderer != null && avatarRenderer.gameObject.GetComponent<EyeInteractable>() == null)
        {
            // Add EyeInteractable component
            EyeInteractable interactable = avatarRenderer.gameObject.AddComponent<EyeInteractable>();

            // Add rigidbody if required (since EyeInteractable requires it)
            if (avatarRenderer.gameObject.GetComponent<Rigidbody>() == null)
            {
                Rigidbody rb = avatarRenderer.gameObject.AddComponent<Rigidbody>();
                rb.isKinematic = true; // Make it kinematic so it doesn't move with physics
                rb.useGravity = false;
            }

            // Make sure it has a collider
            if (avatarRenderer.gameObject.GetComponent<Collider>() == null)
            {
                // Try to find a reasonable collider type based on the avatar shape
                if (avatarRenderer.gameObject.name.ToLower().Contains("sphere"))
                {
                    avatarRenderer.gameObject.AddComponent<SphereCollider>();
                }
                else
                {
                    avatarRenderer.gameObject.AddComponent<BoxCollider>();
                }
            }
        }

        // Get reference to the avatar's EyeInteractable
        avatarInteractable = avatarRenderer?.gameObject.GetComponent<EyeInteractable>();

        Debug.Log("Eye gaze input initialized on " + gameObject.name);
    }

    private void Update()
    {
        // Skip if we're processing or avatar is speaking
        if (currentState == ConversationState.Processing ||
            (llmOpenAI?.ttsOpenAI != null && llmOpenAI.ttsOpenAI.IsSpeaking))
        {
            // Reset gaze timer when avatar is speaking
            if (gazeTimer > 0) gazeTimer = 0;
            return;
        }

        // Check if looking at avatar (using EyeInteractable's IsHovered property)
        if (avatarInteractable != null)
        {
            // If looking at avatar
            if (avatarInteractable.IsHovered)
            {
                // First time looking at avatar
                if (!isLookingAtAvatar)
                {
                    isLookingAtAvatar = true;
                    gazeTimer = 0f;
                    Debug.Log("Started looking at avatar");
                }

                // Accumulate gaze time
                gazeTimer += Time.deltaTime;

                // Debug output (every second)
                if (Mathf.FloorToInt(gazeTimer) > Mathf.FloorToInt(gazeTimer - Time.deltaTime))
                {
                    Debug.Log("Looking at avatar for " + Mathf.FloorToInt(gazeTimer) + " seconds");
                }

                // Start recording after sustained gaze
                if (currentState == ConversationState.Ready && gazeTimer >= gazeActivationTime)
                {
                    StartSpeaking();
                }
            }
            // Not looking at avatar
            else
            {
                // Was looking at avatar before, now looking away
                if (isLookingAtAvatar)
                {
                    isLookingAtAvatar = false;
                    Debug.Log("Stopped looking at avatar after " + gazeTimer.ToString("F1") + " seconds");
                    gazeTimer = 0f;

                    // If recording, stop it
                    if (currentState == ConversationState.Recording)
                    {
                        StopSpeaking();
                    }
                }
            }
        }
    }

    private void StartSpeaking()
    {
        if (currentState != ConversationState.Ready) return;

        Debug.Log("Starting recording from eye gaze");
        audioSource.clip = Microphone.Start(null, false, 30, 16000);
        currentState = ConversationState.Recording;
        UpdateVisualState();
    }

    private void StopSpeaking()
    {
        if (currentState != ConversationState.Recording) return;

        Debug.Log("Stopping recording from eye gaze");
        Microphone.End(null);

        if (audioSource.clip != null)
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
        }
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
                Debug.Log("Transcribed: " + stt.text);

                if (!string.IsNullOrEmpty(stt.text))
                {
                    llmOpenAI.TextToLLM(stt.text);
                }
                else
                {
                    currentState = ConversationState.Ready;
                    UpdateVisualState();
                }
            }
            else
            {
                Debug.LogError("STT API Request failed: " + req.error);
                currentState = ConversationState.Ready;
                UpdateVisualState();
            }
        }
    }
}


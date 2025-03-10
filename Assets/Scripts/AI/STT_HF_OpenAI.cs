using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class STT_HF_OpenAI : MonoBehaviour
{
    [SerializeField]
    private string HF_INF_API_KEY;
    const string STT_API_URI = "https://api-inference.huggingface.co/models/openai/whisper-tiny";      //POST URI

    [SerializeField]
    private LLM_Groq llmGroq;  // Reference to your LLM component

    AI_WAV wavObject;  // Object that holds stream and methods for WAV

    private bool isRecording = false;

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
    }

    private void Update()
    {
        // When space is pressed, toggle recording state
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isRecording)
            {
                StartSpeaking();
                isRecording = true;
            }
            else
            {
                StopSpeaking();
                isRecording = false;
            }
        }
    }

    private void StartSpeaking()
    {
        // Setup the AudioSource for reading
        AudioSource aud = GetComponent<AudioSource>();

        Debug.Log("Start recording");
        aud.clip = Microphone.Start(null, false, 30, 11025);    // Use default mic
    }

    private void StopSpeaking()
    {
        Debug.Log("Stopping recording");
        Microphone.End(null);

        AudioSource aud = GetComponent<AudioSource>();
        wavObject.ConvertClipToWav(aud.clip);       // wavObject now holds the WAV stream data
        StartCoroutine(STT());                      // Call STT cloud service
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
            Debug.Log("Transcribed text: " + sttResponse.text);

            // Send directly to LLM component
            if (llmGroq != null && !string.IsNullOrEmpty(sttResponse.text))
            {
                llmGroq.TextToLLM(sttResponse.text);
            }
            else
            {
                Debug.LogWarning("Cannot send text to LLM: Component is missing or text is empty.");
            }
        }
        else
        {
            Debug.LogError("API request failed: " + request.error);
        }
    }

    // JSON Output Class representation
    [Serializable]
    public class SpeechToTextData
    {
        public string text;
    }
}
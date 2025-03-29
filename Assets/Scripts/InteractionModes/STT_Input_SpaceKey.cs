using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class STT_Input_SpaceKey : STT_OpenAI
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            switch (currentState)
            {
                case ConversationState.Ready:
                    StartSpeaking();
                    break;
                case ConversationState.Recording:
                    StopSpeaking();
                    break;
            }
        }
    }

    private void StartSpeaking()
    {
        audioSource.clip = Microphone.Start(null, false, 30, 16000);
        currentState = ConversationState.Recording;
        UpdateVisualState();
    }

    private void StopSpeaking()
    {
        Microphone.End(null);
        wavObject.ConvertClipToWav(audioSource.clip);
        currentState = ConversationState.Processing;
        UpdateVisualState();
        StartCoroutine(UploadAndTranscribe());
    }

    private IEnumerator UploadAndTranscribe()
    {
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavObject.stream.ToArray(), "audio.wav", "audio/wav");
        form.AddField("model", "whisper-1");

        using UnityWebRequest req = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form);
        req.SetRequestHeader("Authorization", "Bearer " + llmOpenAI.GetAPIKey());

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            var stt = JsonUtility.FromJson<SpeechToTextData>(req.downloadHandler.text);
            if (!string.IsNullOrEmpty(stt.text)) llmOpenAI.TextToLLM(stt.text);
        }

        currentState = ConversationState.Ready;
        UpdateVisualState();
    }
}

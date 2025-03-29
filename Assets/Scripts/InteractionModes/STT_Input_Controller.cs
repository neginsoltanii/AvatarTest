using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Networking;
using System.Collections;

public class STT_Input_Controller : STT_OpenAI
{
    private bool wasButtonPressedLastFrame = false;

    private void Update()
    {
        bool isBPressed = false;
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out isBPressed))
        {
            // Detect fresh press
            if (isBPressed && !wasButtonPressedLastFrame)
            {
                if (currentState == ConversationState.Ready)
                {
                    StartSpeaking();
                }
                else if (currentState == ConversationState.Recording)
                {
                    StopSpeaking();
                }
            }

            wasButtonPressedLastFrame = isBPressed;
        }
        else
        {
            wasButtonPressedLastFrame = false;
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

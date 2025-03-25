// ================================
// TTS_OpenAI.cs
// ================================
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TTS_OpenAI : MonoBehaviour
{
    [SerializeField] private string OPENAI_API_KEY;

    private enum SelectVoice { Alloy, Echo, Fable, Onyx, Nova, Shimmer }
    [SerializeField] private SelectVoice selectVoice;

    const string TTS_API_URI = "https://api.openai.com/v1/audio/speech";
    private string openAIVoice;

    private Animator avtAnimator;
    private bool hasAnimator = false;
    private AudioSource audioSource;

    [SerializeField] private Renderer avatarRenderer;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color speakingColor = Color.blue;

    public event Action OnSpeechCompleted;
    public bool IsSpeaking { get; private set; }

    void Start()
    {
        avtAnimator = GetComponent<Animator>();
        hasAnimator = avtAnimator != null;
        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

        if (avatarRenderer == null)
            avatarRenderer = GetComponent<Renderer>();

        if (avatarRenderer?.material != null)
            avatarRenderer.material.color = defaultColor;

        openAIVoice = selectVoice.ToString().ToLower();
        Debug.Log("You have selected voice " + openAIVoice);
    }

    public void Say(string textInput)
    {
        if (string.IsNullOrEmpty(textInput))
        {
            Debug.LogWarning("Empty text input for TTS, skipping");
            OnSpeechCompleted?.Invoke();
            return;
        }

        if (IsSpeaking)
        {
            StopAllCoroutines();
            audioSource.Stop();
            if (hasAnimator) avtAnimator.SetBool("isTalking", false);
        }

        StartCoroutine(PlayTTS(textInput));
    }

    IEnumerator PlayTTS(string mesg)
    {
        IsSpeaking = true;
        if (avatarRenderer?.material != null)
            avatarRenderer.material.color = speakingColor;

        TextToSpeechData ttsData = new TextToSpeechData
        {
            input = mesg,
            voice = openAIVoice,
            model = "tts-1",
            response_format = "mp3"
        };

        string jsonBody = JsonUtility.ToJson(ttsData);

        UnityWebRequest request = new UnityWebRequest(TTS_API_URI, "POST")
        {
            uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonBody)),
            downloadHandler = new DownloadHandlerAudioClip(TTS_API_URI, AudioType.MPEG)
        };

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + OPENAI_API_KEY);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            if (hasAnimator) avtAnimator.SetBool("isTalking", true);

            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            audioSource.PlayOneShot(clip);
            StartCoroutine(WaitForTalkingFinished());
        }
        else
        {
            Debug.LogError("OpenAI TTS API Request failed: " + request.error);
            IsSpeaking = false;
            if (avatarRenderer?.material != null)
                avatarRenderer.material.color = defaultColor;
            OnSpeechCompleted?.Invoke();
        }
    }

    IEnumerator WaitForTalkingFinished()
    {
        yield return new WaitForSeconds(0.5f);
        while (audioSource.isPlaying)
        {
            yield return null;
        }

        if (hasAnimator) avtAnimator.SetBool("isTalking", false);
        if (avatarRenderer?.material != null)
            avatarRenderer.material.color = defaultColor;

        IsSpeaking = false;
        OnSpeechCompleted?.Invoke();

        Debug.Log("Speech completed");
    }

    public void StopSpeaking()
    {
        if (IsSpeaking)
        {
            StopAllCoroutines();
            audioSource.Stop();
            if (hasAnimator) avtAnimator.SetBool("isTalking", false);
            if (avatarRenderer?.material != null)
                avatarRenderer.material.color = defaultColor;

            IsSpeaking = false;
            OnSpeechCompleted?.Invoke();
        }
    }

    [Serializable]
    public class TextToSpeechData
    {
        public string model;
        public string input;
        public string voice;
        public string response_format;
    }
}

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Networking;
//using System;

//public class TTS_SF_Simba : MonoBehaviour
//{
//    //Variables
//    [SerializeField]
//    private string SPEECHIFY_API_KEY;

//    private enum SelectVoice
//    {
//        US_Henry, US_Carly, US_Kyle, US_Kristy, US_Oliver, US_Tasha, US_Joe, US_Lisa,
//        US_George, US_Emily, US_Rob, GB_Russell, GB_Benjamin, GB_Michael, AU_KIM, IN_Ankit, IN_Arun,
//        GB_Carol, GB_Helen, US_Julie, AU_Linda, US_Mark, US_Nick, NG_Elijah, GB_Beverly, GB_Collin,
//        US_Erin, US_Jack, US_Jesse, US_Keenan, US_Lindsey, US_Monica, GB_Phil, GB_Declan, US_Stacy,
//        GB_Archie, US_Evelyn, GB_Freddy, GB_Harper, US_Jacob, US_James, US_Mason, US_Victoria
//    }

//    [SerializeField]
//    private SelectVoice selectVoice;

//    const string TTS_API_URI = "https://api.sws.speechify.com/v1/audio/stream";      //POST URI, streaming API
//    private string sfVoice;
//    private Animator avtAnimator;
//    private bool hasAnimator = false;

//    // Start is called before the first frame update
//    void Start()
//    {
//        avtAnimator = GetComponent<Animator>();
//        hasAnimator = (avtAnimator != null);

//        sfVoice = selectVoice.ToString().Substring(3);
//        Debug.Log("You have selected voice " + sfVoice);
//    }

//    public void Say(string textInput)
//    {
//        StartCoroutine(PlayTTS(textInput));
//    }

//    IEnumerator PlayTTS(string mesg)
//    {
//        //JSON
//        TextToSpeechData ttsData = new TextToSpeechData();
//        ttsData.input = SimpleCleanText(mesg);
//        ttsData.voice_id = sfVoice;
//        string jsonPrompt = JsonUtility.ToJson(ttsData);

//        //WebRequest
//        UnityWebRequest request = new UnityWebRequest(TTS_API_URI, "POST");
//        request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonPrompt));
//        request.downloadHandler = new DownloadHandlerAudioClip(TTS_API_URI, AudioType.MPEG);

//        //Headers
//        request.SetRequestHeader("content-type", "application/json");
//        request.SetRequestHeader("accept", "audio/mpeg");
//        request.SetRequestHeader("Authorization", SPEECHIFY_API_KEY);

//        yield return request.SendWebRequest();
//        if (request.result == UnityWebRequest.Result.Success)
//        {
//            // Only set animation parameter if animator exists
//            if (hasAnimator)
//            {
//                avtAnimator.SetBool("isTalking", true);
//            }

//            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
//            GetComponent<AudioSource>().PlayOneShot(clip);
//            StartCoroutine(WaitForTalkingFinished());
//        }
//        else Debug.Log("TTS API Request failed: " + request.error);
//    }

//    IEnumerator WaitForTalkingFinished()
//    {
//        while (GetComponent<AudioSource>().isPlaying)
//        {
//            yield return null;
//        }

//        // Only set animation parameter if animator exists
//        if (hasAnimator)
//        {
//            avtAnimator.SetBool("isTalking", false);
//        }
//        //Add any code here that has to be sure the speech is completed, eg. animations
//    }

//    //JSON Support Classes
//    [Serializable]
//    public class TextToSpeechData
//    {
//        public string input;
//        public string voice_id;
//    }

//    string SimpleCleanText(string msg)     //just a barebone filter 
//    {
//        string result = "";

//        for (int i = 0; i < msg.Length; i++)
//        {
//            switch (msg[i])
//            {
//                case '+':
//                    result += " plus ";
//                    break;
//                case ':':
//                    result += ", ";
//                    break;
//                case '*':
//                    result += ", ";
//                    break;
//                case '=':
//                    result += " equals ";
//                    break;
//                case '-':
//                    result += " ";
//                    break;
//                case '#':
//                    result += " hash ";
//                    break;
//                case '&':
//                    result += " and ";
//                    break;
//                case 'I':
//                    if ((i < msg.Length + 2) && (msg[i + 1] == '\'') && msg[i + 2] == 'm')
//                    {
//                        result += "I am";
//                        i += 2;
//                    }
//                    else result += 'I';
//                    break;
//                case 'e':
//                    if ((i < msg.Length + 2) && (msg[i + 1] == '\'') && msg[i + 2] == 's')
//                    {
//                        result += "ee is";
//                        i += 2;
//                    }
//                    else result += 'e';
//                    break;
//                default:
//                    result += msg[i];       //simply pass on everything else
//                    break;
//            }
//        }
//        return result;
//    }
//}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class TTS_SF_Simba : MonoBehaviour
{
    //Variables
    [SerializeField]
    private string SPEECHIFY_API_KEY;

    private enum SelectVoice
    {
        US_Henry, US_Carly, US_Kyle, US_Kristy, US_Oliver, US_Tasha, US_Joe, US_Lisa,
        US_George, US_Emily, US_Rob, GB_Russell, GB_Benjamin, GB_Michael, AU_KIM, IN_Ankit, IN_Arun,
        GB_Carol, GB_Helen, US_Julie, AU_Linda, US_Mark, US_Nick, NG_Elijah, GB_Beverly, GB_Collin,
        US_Erin, US_Jack, US_Jesse, US_Keenan, US_Lindsey, US_Monica, GB_Phil, GB_Declan, US_Stacy,
        GB_Archie, US_Evelyn, GB_Freddy, GB_Harper, US_Jacob, US_James, US_Mason, US_Victoria
    }

    [SerializeField]
    private SelectVoice selectVoice;

    const string TTS_API_URI = "https://api.sws.speechify.com/v1/audio/stream";      //POST URI, streaming API
    private string sfVoice;
    private Animator avtAnimator;
    private bool hasAnimator = false;
    private AudioSource audioSource;

    // Add event for speech completion
    public event Action OnSpeechCompleted;

    // Track if speaking
    public bool IsSpeaking { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        // Get required components
        avtAnimator = GetComponent<Animator>();
        hasAnimator = (avtAnimator != null);
        audioSource = GetComponent<AudioSource>();

        // Make sure we have an audio source
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        sfVoice = selectVoice.ToString().Substring(3);
        Debug.Log("You have selected voice " + sfVoice);
    }

    public void Say(string textInput)
    {
        if (string.IsNullOrEmpty(textInput))
        {
            Debug.LogWarning("Empty text input for TTS, skipping");
            OnSpeechCompleted?.Invoke();
            return;
        }

        // Check if already speaking and cancel current speech if needed
        if (IsSpeaking)
        {
            StopAllCoroutines();
            audioSource.Stop();

            if (hasAnimator)
            {
                avtAnimator.SetBool("isTalking", false);
            }
        }

        StartCoroutine(PlayTTS(textInput));
    }

    IEnumerator PlayTTS(string mesg)
    {
        IsSpeaking = true;

        //JSON
        TextToSpeechData ttsData = new TextToSpeechData();
        ttsData.input = SimpleCleanText(mesg);
        ttsData.voice_id = sfVoice;
        string jsonPrompt = JsonUtility.ToJson(ttsData);

        //WebRequest
        UnityWebRequest request = new UnityWebRequest(TTS_API_URI, "POST");
        request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonPrompt));
        request.downloadHandler = new DownloadHandlerAudioClip(TTS_API_URI, AudioType.MPEG);

        //Headers
        request.SetRequestHeader("content-type", "application/json");
        request.SetRequestHeader("accept", "audio/mpeg");
        request.SetRequestHeader("Authorization", SPEECHIFY_API_KEY);

        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success)
        {
            // Only set animation parameter if animator exists
            if (hasAnimator)
            {
                avtAnimator.SetBool("isTalking", true);
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            audioSource.PlayOneShot(clip);
            StartCoroutine(WaitForTalkingFinished());
        }
        else
        {
            Debug.LogError("TTS API Request failed: " + request.error);
            // Notify completion even on error
            IsSpeaking = false;
            OnSpeechCompleted?.Invoke();
        }
    }

    IEnumerator WaitForTalkingFinished()
    {
        // Wait until audio is no longer playing
        yield return new WaitForSeconds(0.5f); // Small delay to ensure audio starts playing

        while (audioSource.isPlaying)
        {
            yield return null;
        }

        // Only set animation parameter if animator exists
        if (hasAnimator)
        {
            avtAnimator.SetBool("isTalking", false);
        }

        // Set flag and invoke event
        IsSpeaking = false;
        OnSpeechCompleted?.Invoke();

        Debug.Log("Speech completed");
    }

    // Stop the current speech
    public void StopSpeaking()
    {
        if (IsSpeaking)
        {
            StopAllCoroutines();
            audioSource.Stop();

            if (hasAnimator)
            {
                avtAnimator.SetBool("isTalking", false);
            }

            IsSpeaking = false;
            OnSpeechCompleted?.Invoke();
        }
    }

    //JSON Support Classes
    [Serializable]
    public class TextToSpeechData
    {
        public string input;
        public string voice_id;
    }

    string SimpleCleanText(string msg)     //just a barebone filter 
    {
        string result = "";

        for (int i = 0; i < msg.Length; i++)
        {
            switch (msg[i])
            {
                case '+':
                    result += " plus ";
                    break;
                case ':':
                    result += ", ";
                    break;
                case '*':
                    result += ", ";
                    break;
                case '=':
                    result += " equals ";
                    break;
                case '-':
                    result += " ";
                    break;
                case '#':
                    result += " hash ";
                    break;
                case '&':
                    result += " and ";
                    break;
                case 'I':
                    if ((i < msg.Length - 2) && (msg[i + 1] == '\'') && msg[i + 2] == 'm')
                    {
                        result += "I am";
                        i += 2;
                    }
                    else result += 'I';
                    break;
                case 'e':
                    if ((i < msg.Length - 2) && (msg[i + 1] == '\'') && msg[i + 2] == 's')
                    {
                        result += "ee is";
                        i += 2;
                    }
                    else result += 'e';
                    break;
                default:
                    result += msg[i];       //simply pass on everything else
                    break;
            }
        }
        return result;
    }
}
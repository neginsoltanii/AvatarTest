

//OPEN AI
// ================================
// LLM_OpenAI.cs
// ================================
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class LLM_OpenAI : MonoBehaviour
{
    [SerializeField] private string OPENAI_API_KEY;
    const string API_URI = "https://api.openai.com/v1/chat/completions";
    public string GetAPIKey() => OPENAI_API_KEY;


    private enum LLMModel { gpt_3_5_turbo, gpt_4, gpt_4o }
    [SerializeField] private LLMModel selectedModel;
    private string selectedLLMString;
    private string LLMresult = "Waiting";

    [SerializeField] public TTS_OpenAI ttsOpenAI;
    [SerializeField] private bool shortResponse;
    [SerializeField] private string whoAmI = "nobody";
    [SerializeField, TextArea(4, 10)] private string context;
    [SerializeField] private bool closedContext;

    List<Message> messageHistory;

    public event Action<string> OnLLMResponseReceived;
    public event Action<string> OnLLMError;
    public bool IsProcessing { get; private set; }

    void Start()
    {
        selectedLLMString = GetModelName(selectedModel);
        Debug.Log("Using model: " + selectedLLMString);

        string prompt = "You are " + whoAmI;
        if (shortResponse) prompt += "\nAnswer all the questions brief and concise!";
        prompt += "\nAnswer the questions based on the following context:\n===\n" + context;
        prompt += "\nToday is " + DateTime.Now.ToShortDateString() + "\n===";
        if (closedContext) prompt += "\nIf you can't answer the question from within the context then respond with \"I don't know\"";

        messageHistory = new List<Message>();
        AppendConversation(prompt, "system");

        Debug.Log("System prompt initialized.");
    }

    private string GetModelName(LLMModel model)
    {
        return model switch
        {
            LLMModel.gpt_3_5_turbo => "gpt-3.5-turbo",
            LLMModel.gpt_4 => "gpt-4",
            LLMModel.gpt_4o => "gpt-4o",
            _ => "gpt-3.5-turbo",
        };
    }

    private void AppendConversation(string mesg, string myRole)
    {
        messageHistory.Add(new Message { role = myRole, content = mesg });
    }

    public void TextToLLM(string mesg)
    {
        if (IsProcessing)
        {
            Debug.LogWarning("LLM is already processing a request. Try again shortly.");
            return;
        }
        StartCoroutine(TalkToLLM(mesg));
    }

    private IEnumerator TalkToLLM(string mesg)
    {
        IsProcessing = true;
        AppendConversation(mesg, "user");

        RequestBody requestBody = new RequestBody
        {
            model = selectedLLMString,
            messages = messageHistory.ToArray(),
            temperature = 0.7f,
            max_tokens = 512
        };

        string jsonRequestBody = JsonUtility.ToJson(requestBody);
        UnityWebRequest request = new UnityWebRequest(API_URI, "POST")
        {
            uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonRequestBody)),
            downloadHandler = new DownloadHandlerBuffer()
        };

        request.SetRequestHeader("Authorization", "Bearer " + OPENAI_API_KEY);
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string responseText = request.downloadHandler.text;
            Debug.Log("Raw OpenAI Response: " + responseText);

            OpenAIResponse openAIResponse = JsonUtility.FromJson<OpenAIResponse>(responseText);
            LLMresult = openAIResponse.choices[0].message.content;
            Debug.Log("LLM Response: " + LLMresult);

            AppendConversation(LLMresult, "assistant");
            OnLLMResponseReceived?.Invoke(LLMresult);

            if (ttsOpenAI != null)
                ttsOpenAI.Say(LLMresult);
        }
        else
        {
            Debug.LogError("LLM API Request failed: " + request.error);
            Debug.LogError("Response: " + request.downloadHandler.text);
            OnLLMError?.Invoke(request.error);
        }

        IsProcessing = false;
    }

    [System.Serializable]
    public class RequestBody
    {
        public string model;
        public Message[] messages;
        public float temperature;
        public int max_tokens;
    }

    [System.Serializable]
    public class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class OpenAIResponse
    {
        public string id;
        public string @object;
        public int created;
        public string model;
        public Choice[] choices;
        public Usage usage;
    }

    [System.Serializable]
    public class Choice
    {
        public int index;
        public Message message;
        public string finish_reason;
    }

    [System.Serializable]
    public class Usage
    {
        public int prompt_tokens;
        public int completion_tokens;
        public int total_tokens;
    }
}
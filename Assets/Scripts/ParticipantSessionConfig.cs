//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;
//using TMPro;

//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class ParticipantSessionConfig : MonoBehaviour
//{
//    // Predefined sequence orders - match your scene names exactly
//    private string[] order1 = { "ButtonPress", "EyeGaze", "WakeWord", "Silence" };
//    private string[] order2 = { "EyeGaze", "Silence", "ButtonPress", "WakeWord" };
//    private string[] order3 = { "Silence", "WakeWord", "EyeGaze", "ButtonPress" };
//    private string[] order4 = { "WakeWord", "ButtonPress", "Silence", "EyeGaze" };

//    [Header("Participant Information")]
//    public string participantID;

//    [Header("Sequence Configuration")]
//    public string[] sequenceScenes;
//    public string currentSceneName;
//    public int currentSequence = 0;
//    private int currentSceneIndex = 0;

//    [Header("UI Elements")]
//    public GameObject setupPanel;
//    public Button[] orderButtons; // Array of Button components
//    public TMP_Text participantIDText;

//    // Singleton instance
//    public static ParticipantSessionConfig instance;

//    private void Awake()
//    {
//        // Singleton pattern to ensure this persists across scenes
//        if (instance == null)
//        {
//            instance = this;
//            DontDestroyOnLoad(gameObject);

//            // Generate random participant ID
//            GenerateRandomParticipantID();

//            // Get current scene name
//            currentSceneName = SceneManager.GetActiveScene().name;

//            // Display participant ID if UI exists
//            UpdateParticipantIDDisplay();
//        }
//        else
//        {
//            // If an instance already exists, destroy this one
//            DestroyImmediate(gameObject);
//        }
//    }

//    private void Start()
//    {
//        // Set up button listeners if they exist
//        SetupButtonListeners();
//    }

//    private void SetupButtonListeners()
//    {
//        if (orderButtons != null && orderButtons.Length > 0)
//        {
//            Debug.Log("Setting up " + orderButtons.Length + " order button listeners");

//            for (int i = 0; i < orderButtons.Length; i++)
//            {
//                if (orderButtons[i] != null)
//                {
//                    int buttonIndex = i; // Capture the index for the lambda
//                    orderButtons[i].onClick.RemoveAllListeners();
//                    orderButtons[i].onClick.AddListener(() => LoadFirstExperimentScene(buttonIndex));
//                    Debug.Log("Added listener to button " + i);
//                }
//                else
//                {
//                    Debug.LogWarning("Order button at index " + i + " is null!");
//                }
//            }
//        }
//        else
//        {
//            Debug.LogWarning("No order buttons assigned or array is empty!");
//        }
//    }

//    private void UpdateParticipantIDDisplay()
//    {
//        if (participantIDText != null)
//        {
//            participantIDText.text = "Participant ID: " + participantID;
//        }
//    }

//    private void GenerateRandomParticipantID()
//    {
//        // Generate a random 4-digit ID
//        participantID = Random.Range(1, 10000).ToString("D4");
//        Debug.Log("Created Participant ID: " + participantID);
//    }

//    // Called from both UI buttons and editor testing buttons - matches supervisor's approach
//    public void LoadFirstExperimentScene(int sequenceId)
//    {
//        currentSequence = sequenceId;

//        // Set sequence based on selected order
//        switch (sequenceId)
//        {
//            case 0:
//                sequenceScenes = order1;
//                break;
//            case 1:
//                sequenceScenes = order2;
//                break;
//            case 2:
//                sequenceScenes = order3;
//                break;
//            case 3:
//                sequenceScenes = order4;
//                break;
//        }

//        Debug.Log("Selected order: " + (sequenceId + 1) + " - Starting with scene: " + sequenceScenes[0]);

//        // Hide setup panel
//        if (setupPanel != null)
//        {
//            setupPanel.SetActive(false);
//        }

//        // Start experiment by loading the first scene in sequence
//        currentSceneIndex = 0;
//        StartCoroutine(LoadSceneWithDelay(sequenceScenes[currentSceneIndex]));
//    }

//    private IEnumerator LoadSceneWithDelay(string sceneName)
//    {
//        // Small delay to ensure UI changes are visible before scene transition
//        yield return new WaitForSeconds(0.5f);

//        Debug.Log("Loading scene: " + sceneName);
//        SceneManager.LoadScene(sceneName);
//    }

//    // Get the name of the current scene
//    public string GetCurrentSceneName()
//    {
//        currentSceneName = SceneManager.GetActiveScene().name;
//        return currentSceneName;
//    }

//    // Get the name of the next scene in the sequence - called by FlagQuizManager
//    public string GetNameNextSceneInSequence()
//    {
//        currentSceneIndex++;
//        if (currentSceneIndex < sequenceScenes.Length)
//        {
//            Debug.Log("Next scene in sequence: " + sequenceScenes[currentSceneIndex]);
//            return sequenceScenes[currentSceneIndex];
//        }
//        else
//        {
//            Debug.Log("End of experiment - no more scenes in sequence");
//            currentSceneIndex = 0; // Reset to beginning
//            return sequenceScenes[currentSceneIndex]; // Return to first scene
//        }
//    }
//}

//#if UNITY_EDITOR
//// This recreates the editor controls that were in your supervisor's script
//[CustomEditor(typeof(ParticipantSessionConfig))]
//public class ParticipantSessionConfigEditor : Editor
//{
//    public override void OnInspectorGUI()
//    {
//        // Draw default inspector
//        base.OnInspectorGUI();

//        var myScript = target as ParticipantSessionConfig;

//        GUILayout.Space(10);
//        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

//        if (GUILayout.Button("Generate New Participant ID"))
//        {
//            myScript.participantID = Random.Range(1, 10000).ToString("D4");
//            Debug.Log("New Participant ID: " + myScript.participantID);
//        }

//        GUILayout.Space(5);

//        // Adding the same buttons as your supervisor's script
//        if (GUILayout.Button("Setup Order 1"))
//        {
//            myScript.LoadFirstExperimentScene(0);
//        }
//        if (GUILayout.Button("Setup Order 2"))
//        {
//            myScript.LoadFirstExperimentScene(1);
//        }
//        if (GUILayout.Button("Setup Order 3"))
//        {
//            myScript.LoadFirstExperimentScene(2);
//        }
//        if (GUILayout.Button("Setup Order 4"))
//        {
//            myScript.LoadFirstExperimentScene(3);
//        }
//    }
//}
//#endif

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;
//using TMPro;

//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class ParticipantSessionConfig : MonoBehaviour
//{
//    // Scene sequences - match your scene names exactly
//    private string[] order1 = { "Controller", "EyeGaze", "WakeWord", "VoiceActivation" };
//    private string[] order2 = { "EyeGaze", "VoiceActivation", "Controller", "WakeWord" };
//    private string[] order3 = { "VoiceActivation", "WakeWord", "EyeGaze", "Controller" };
//    private string[] order4 = { "WakeWord", "Controller", "VoiceActivation", "EyeGaze" };

//    [Header("Participant Information")]
//    public string participantID;

//    [Header("Sequence Configuration")]
//    public string[] sequenceScenes;
//    public string currentSceneName;
//    public int currentSequence = 0;
//    private int currentSceneIndex = 0;

//    [Header("UI Elements")]
//    public GameObject setupPanel;
//    public TMP_Text participantIDText;

//    // Singleton instance
//    public static ParticipantSessionConfig instance;

//    private void Awake()
//    {

//        // Add this at the top of ParticipantSessionConfig Awake() 
//        try
//        {
//            // Fix Multiple EventSystems issue
//            var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
//            if (eventSystems.Length > 1)
//            {
//                Debug.Log($"Found {eventSystems.Length} EventSystems - keeping only one");
//                for (int i = 1; i < eventSystems.Length; i++)
//                {
//                    eventSystems[i].enabled = false;
//                }
//            }
//        }
//        catch (System.Exception e)
//        {
//            Debug.LogError("Error fixing EventSystems: " + e.Message);
//        }

//        // Fix Multiple EventSystems issue
//        FixMultipleEventSystems();

//        // Singleton pattern to ensure this persists across scenes
//        if (instance == null)
//        {
//            instance = this;
//            DontDestroyOnLoad(gameObject);

//            // Generate random participant ID
//            participantID = Random.Range(1, 10000).ToString("D4");
//            Debug.Log("Created Participant ID: " + participantID);

//            // Get current scene name
//            currentSceneName = SceneManager.GetActiveScene().name;

//            // Display participant ID if UI exists
//            if (participantIDText != null)
//            {
//                participantIDText.text = "Participant ID: " + participantID;
//            }
//        }
//        else
//        {
//            // If an instance already exists, destroy this one
//            DestroyImmediate(gameObject);
//        }
//    }

//    private void FixMultipleEventSystems()
//    {
//        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
//        if (eventSystems.Length > 1)
//        {
//            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");

//            // Keep only the first one (the one in the initial PointableCanvasModule)
//            for (int i = 1; i < eventSystems.Length; i++)
//            {
//                Debug.LogWarning($"Disabling duplicate EventSystem: {eventSystems[i].name}");
//                eventSystems[i].enabled = false;
//            }
//        }
//    }

//    void Start()
//    {
//        if (setupPanel != null)
//        {
//            setupPanel.SetActive(true);

//            // Find all buttons in the setup panel and connect them
//            ConnectOrderButtons();
//        }
//    }

//    private void ConnectOrderButtons()
//    {
//        // Find the parent objects that contain the order buttons
//        Transform controlsTransform = setupPanel.transform.Find("ContentUI-NeginExperiment/CanvasRoot/Controls/Welcome Panel");

//        // If the path is different, try to find buttons by name
//        if (controlsTransform == null)
//        {
//            // Try to find the Welcome Panel anywhere in the hierarchy
//            Transform[] allTransforms = setupPanel.GetComponentsInChildren<Transform>(true);
//            foreach (Transform t in allTransforms)
//            {
//                if (t.name == "Welcome Panel")
//                {
//                    controlsTransform = t;
//                    break;
//                }
//            }
//        }

//        if (controlsTransform != null)
//        {
//            // Find order buttons by name
//            ConnectButton(controlsTransform.Find("Order1")?.gameObject, StartOrder1, "Order1");
//            ConnectButton(controlsTransform.Find("Order2")?.gameObject, StartOrder2, "Order2");
//            ConnectButton(controlsTransform.Find("Order3")?.gameObject, StartOrder3, "Order3");
//            ConnectButton(controlsTransform.Find("Order4")?.gameObject, StartOrder4, "Order4");
//        }
//        else
//        {
//            Debug.LogError("Could not find Welcome Panel transform. Check hierarchy.");
//        }
//    }

//    private void ConnectButton(GameObject buttonObj, UnityEngine.Events.UnityAction action, string buttonName)
//    {
//        if (buttonObj != null)
//        {
//            Button button = buttonObj.GetComponent<Button>();
//            if (button == null)
//            {
//                button = buttonObj.GetComponentInChildren<Button>();
//            }

//            if (button != null)
//            {
//                // Make sure the button is interactable
//                button.interactable = true;

//                // Make sure image is raycast target
//                Image buttonImage = button.GetComponent<Image>();
//                if (buttonImage != null)
//                {
//                    buttonImage.raycastTarget = true;
//                }

//                // Clear existing listeners and add new one
//                button.onClick.RemoveAllListeners();
//                button.onClick.AddListener(action);

//                // Connect to a toggle if there is one
//                Toggle toggle = buttonObj.GetComponent<Toggle>();
//                if (toggle != null)
//                {
//                    toggle.interactable = true;
//                    toggle.onValueChanged.RemoveAllListeners();
//                    toggle.onValueChanged.AddListener((value) => {
//                        if (value) action.Invoke();
//                    });
//                }

//                Debug.Log($"Connected {buttonName} button");
//            }
//            else
//            {
//                Debug.LogError($"No Button component found on {buttonName}");
//            }
//        }
//        else
//        {
//            Debug.LogError($"{buttonName} GameObject not found");
//        }
//    }

//    // Public methods callable directly from button OnClick events
//    public void StartOrder1()
//    {
//        Debug.Log("StartOrder1 called");
//        SetupAndLoadSequence(0);
//    }

//    public void StartOrder2()
//    {
//        Debug.Log("StartOrder2 called");
//        SetupAndLoadSequence(1);
//    }

//    public void StartOrder3()
//    {
//        Debug.Log("StartOrder3 called");
//        SetupAndLoadSequence(2);
//    }

//    public void StartOrder4()
//    {
//        Debug.Log("StartOrder4 called");
//        SetupAndLoadSequence(3);
//    }

//    // Internal helper to set up sequence and load first scene
//    private void SetupAndLoadSequence(int orderIndex)
//    {
//        currentSequence = orderIndex;

//        switch (orderIndex)
//        {
//            case 0:
//                sequenceScenes = order1;
//                break;
//            case 1:
//                sequenceScenes = order2;
//                break;
//            case 2:
//                sequenceScenes = order3;
//                break;
//            case 3:
//                sequenceScenes = order4;
//                break;
//        }

//        Debug.Log("Selected sequence: " + (orderIndex + 1) + " starting with " + sequenceScenes[0]);

//        // Hide setup panel - MOVED HERE FROM START() METHOD
//        if (setupPanel != null)
//        {
//            setupPanel.SetActive(false);
//        }

//        // Reset index and load first scene
//        currentSceneIndex = 0;
//        StartCoroutine(LoadNextSceneWithDelay(0.5f));
//    }

//    private IEnumerator LoadNextSceneWithDelay(float delay)
//    {
//        yield return new WaitForSeconds(delay);

//        if (sequenceScenes != null && currentSceneIndex < sequenceScenes.Length)
//        {
//            Debug.Log("Loading scene: " + sequenceScenes[currentSceneIndex]);
//            SceneManager.LoadScene(sequenceScenes[currentSceneIndex]);
//        }
//        else
//        {
//            Debug.LogWarning("No valid scene to load!");
//        }
//    }

//    // Called by FlagQuizManager to get the next scene name
//    public string GetNameNextSceneInSequence()
//    {
//        currentSceneIndex++;

//        if (currentSceneIndex < sequenceScenes.Length)
//        {
//            return sequenceScenes[currentSceneIndex];
//        }
//        else
//        {
//            Debug.Log("End of sequence reached");
//            return "Controller"; // Return to the first scene
//        }
//    }

//    // Get the current scene name
//    public string GetCurrentSceneName()
//    {
//        currentSceneName = SceneManager.GetActiveScene().name;
//        return currentSceneName;
//    }
//}

//#if UNITY_EDITOR
//[CustomEditor(typeof(ParticipantSessionConfig))]
//public class ParticipantSessionConfigEditor : Editor
//{
//    public override void OnInspectorGUI()
//    {
//        // Draw default inspector
//        base.OnInspectorGUI();

//        var myScript = target as ParticipantSessionConfig;

//        GUILayout.Space(10);
//        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

//        if (GUILayout.Button("Generate New Participant ID"))
//        {
//            myScript.participantID = Random.Range(1, 10000).ToString("D4");
//            Debug.Log("New Participant ID: " + myScript.participantID);
//        }

//        GUILayout.Space(5);

//        if (GUILayout.Button("Setup Order 1"))
//        {
//            myScript.StartOrder1();
//        }
//        if (GUILayout.Button("Setup Order 2"))
//        {
//            myScript.StartOrder2();
//        }
//        if (GUILayout.Button("Setup Order 3"))
//        {
//            myScript.StartOrder3();
//        }
//        if (GUILayout.Button("Setup Order 4"))
//        {
//            myScript.StartOrder4();
//        }

//        GUILayout.Space(10);
//        if (GUILayout.Button("Re-connect Order Buttons"))
//        {
//            var connectMethod = myScript.GetType().GetMethod("ConnectOrderButtons",
//                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
//            if (connectMethod != null)
//            {
//                connectMethod.Invoke(myScript, null);
//                Debug.Log("Re-connected order buttons");
//            }
//        }
//    }
//}
//#endif


//NEWEST

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ParticipantSessionConfig : MonoBehaviour
{
    // Scene sequences - match your scene names exactly
    private string[] order1 = { "Controller", "EyeGaze", "WakeWord", "VoiceActivation" };
    private string[] order2 = { "EyeGaze", "VoiceActivation", "Controller", "WakeWord" };
    private string[] order3 = { "VoiceActivation", "WakeWord", "EyeGaze", "Controller" };
    private string[] order4 = { "WakeWord", "Controller", "VoiceActivation", "EyeGaze" };

    [Header("Participant Information")]
    public string participantID;

    [Header("Sequence Configuration")]
    public string[] sequenceScenes;
    public string currentSceneName;
    public int currentSequence = 0;
    private int currentSceneIndex = 0;

    [Header("UI Elements")]
    public GameObject setupPanel;
    public TMP_Text participantIDText;

    // Singleton instance
    public static ParticipantSessionConfig instance;

    private void Awake()
    {
        // Fix Multiple EventSystems issue
        FixMultipleEventSystems();

        // Singleton pattern to ensure this persists across scenes
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Generate random participant ID if not already set
            if (string.IsNullOrEmpty(participantID))
            {
                participantID = Random.Range(1, 10000).ToString("D4");
                Debug.Log("Created Participant ID: " + participantID);
            }

            // Get current scene name
            currentSceneName = SceneManager.GetActiveScene().name;

            // Display participant ID if UI exists
            if (participantIDText != null)
            {
                participantIDText.text = "Participant ID: " + participantID;
            }
        }
        else
        {
            // If an instance already exists, destroy this one
            DestroyImmediate(gameObject);
        }
    }

    private void FixMultipleEventSystems()
    {
        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystems.Length > 1)
        {
            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");

            // Keep only the first one (the one in the initial PointableCanvasModule)
            for (int i = 1; i < eventSystems.Length; i++)
            {
                Debug.LogWarning($"Disabling duplicate EventSystem: {eventSystems[i].name}");
                eventSystems[i].enabled = false;
            }
        }
    }

    void Start()
    {
        if (setupPanel != null)
        {
            setupPanel.SetActive(true);

            // Find all buttons in the setup panel and connect them
            ConnectOrderButtons();
        }
    }

    private void ConnectOrderButtons()
    {
        Transform[] allTransforms = setupPanel.GetComponentsInChildren<Transform>(true);
        List<Button> orderButtons = new List<Button>();

        // Find all buttons with names containing "Order"
        foreach (Transform t in allTransforms)
        {
            if (t.name.Contains("Order"))
            {
                Button btn = t.GetComponent<Button>();
                if (btn == null)
                {
                    btn = t.GetComponentInChildren<Button>();
                }

                if (btn != null)
                {
                    orderButtons.Add(btn);
                    Debug.Log($"Found order button: {t.name}");
                }
            }
        }

        // Connect buttons based on their names
        foreach (Button btn in orderButtons)
        {
            if (btn.name.Contains("Order1") || btn.transform.parent.name.Contains("Order1"))
            {
                ConnectButton(btn.gameObject, StartOrder1, "Order1");
            }
            else if (btn.name.Contains("Order2") || btn.transform.parent.name.Contains("Order2"))
            {
                ConnectButton(btn.gameObject, StartOrder2, "Order2");
            }
            else if (btn.name.Contains("Order3") || btn.transform.parent.name.Contains("Order3"))
            {
                ConnectButton(btn.gameObject, StartOrder3, "Order3");
            }
            else if (btn.name.Contains("Order4") || btn.transform.parent.name.Contains("Order4"))
            {
                ConnectButton(btn.gameObject, StartOrder4, "Order4");
            }
        }
    }

    private void ConnectButton(GameObject buttonObj, UnityEngine.Events.UnityAction action, string buttonName)
    {
        if (buttonObj != null)
        {
            Button button = buttonObj.GetComponent<Button>();
            if (button == null)
            {
                button = buttonObj.GetComponentInChildren<Button>();
            }

            if (button != null)
            {
                // Make sure the button is interactable
                button.interactable = true;

                // Make sure image is raycast target
                Image buttonImage = button.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.raycastTarget = true;
                }

                // Clear existing listeners and add new one
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(action);

                // Connect to a toggle if there is one
                Toggle toggle = buttonObj.GetComponent<Toggle>();
                if (toggle != null)
                {
                    toggle.interactable = true;
                    toggle.onValueChanged.RemoveAllListeners();
                    toggle.onValueChanged.AddListener((value) => {
                        if (value) action.Invoke();
                    });
                }

                Debug.Log($"Connected {buttonName} button");
            }
            else
            {
                Debug.LogError($"No Button component found on {buttonName}");
            }
        }
        else
        {
            Debug.LogError($"{buttonName} GameObject not found");
        }
    }

    // Public methods callable directly from button OnClick events
    public void StartOrder1()
    {
        Debug.Log("StartOrder1 called");
        SetupAndLoadSequence(0);
    }

    public void StartOrder2()
    {
        Debug.Log("StartOrder2 called");
        SetupAndLoadSequence(1);
    }

    public void StartOrder3()
    {
        Debug.Log("StartOrder3 called");
        SetupAndLoadSequence(2);
    }

    public void StartOrder4()
    {
        Debug.Log("StartOrder4 called");
        SetupAndLoadSequence(3);
    }

    // Internal helper to set up sequence and load first scene
    private void SetupAndLoadSequence(int orderIndex)
    {
        currentSequence = orderIndex;

        switch (orderIndex)
        {
            case 0:
                sequenceScenes = order1;
                break;
            case 1:
                sequenceScenes = order2;
                break;
            case 2:
                sequenceScenes = order3;
                break;
            case 3:
                sequenceScenes = order4;
                break;
        }

        Debug.Log("Selected sequence: " + (orderIndex + 1) + " starting with " + sequenceScenes[0]);

        // Store sequence info in PlayerPrefs to persist across scene loads
        PlayerPrefs.SetInt("CurrentSequence", currentSequence);
        for (int i = 0; i < sequenceScenes.Length; i++)
        {
            PlayerPrefs.SetString($"SequenceScene_{i}", sequenceScenes[i]);
        }
        PlayerPrefs.SetInt("SequenceLength", sequenceScenes.Length);
        PlayerPrefs.Save();

        // Hide setup panel - MOVED HERE FROM START() METHOD
        if (setupPanel != null)
        {
            setupPanel.SetActive(false);
        }

        // Reset index and load first scene
        currentSceneIndex = 0;
        PlayerPrefs.SetInt("CurrentSceneIndex", currentSceneIndex);
        PlayerPrefs.Save();

        StartCoroutine(LoadNextSceneWithDelay(0.5f));
    }

    private IEnumerator LoadNextSceneWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (sequenceScenes != null && currentSceneIndex < sequenceScenes.Length)
        {
            Debug.Log("Loading scene: " + sequenceScenes[currentSceneIndex]);
            SceneManager.LoadScene(sequenceScenes[currentSceneIndex]);
        }
        else
        {
            Debug.LogWarning("No valid scene to load!");
        }
    }

    // Called by FlagQuizManager to get the next scene name
    public string GetNameNextSceneInSequence()
    {
        // Increment and save scene index for persistence
        currentSceneIndex++;
        PlayerPrefs.SetInt("CurrentSceneIndex", currentSceneIndex);
        PlayerPrefs.Save();

        if (currentSceneIndex < sequenceScenes.Length)
        {
            return sequenceScenes[currentSceneIndex];
        }
        else
        {
            Debug.Log("End of sequence reached");
            return "Controller"; // Return to the first scene or a "ThankYou" scene
        }
    }

    // Reload sequence info from PlayerPrefs when waking up in a new scene
    private void OnEnable()
    {
        if (instance == this && PlayerPrefs.HasKey("CurrentSequence"))
        {
            currentSequence = PlayerPrefs.GetInt("CurrentSequence");
            currentSceneIndex = PlayerPrefs.GetInt("CurrentSceneIndex");

            // Reconstruct sequence scenes array
            int length = PlayerPrefs.GetInt("SequenceLength");
            sequenceScenes = new string[length];
            for (int i = 0; i < length; i++)
            {
                sequenceScenes[i] = PlayerPrefs.GetString($"SequenceScene_{i}");
            }

            Debug.Log($"Loaded sequence {currentSequence} from PlayerPrefs, on scene index {currentSceneIndex}");
        }
    }

    // Get the current scene name
    public string GetCurrentSceneName()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
        return currentSceneName;
    }

    // Add this NEW method to ParticipantSessionConfig
    public string GetNextSceneNamePreview()
    {
        // Return next scene name WITHOUT incrementing
        int nextIndex = currentSceneIndex + 1;

        if (nextIndex < sequenceScenes.Length)
        {
            return sequenceScenes[nextIndex];
        }
        else
        {
            return "Controller"; // or whatever your end scene is
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(ParticipantSessionConfig))]
public class ParticipantSessionConfigEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw default inspector
        base.OnInspectorGUI();

        var myScript = target as ParticipantSessionConfig;

        GUILayout.Space(10);
        GUILayout.Label("Test Controls", EditorStyles.boldLabel);

        if (GUILayout.Button("Generate New Participant ID"))
        {
            myScript.participantID = Random.Range(1, 10000).ToString("D4");
            Debug.Log("New Participant ID: " + myScript.participantID);
        }

        GUILayout.Space(5);

        if (GUILayout.Button("Setup Order 1"))
        {
            myScript.StartOrder1();
        }
        if (GUILayout.Button("Setup Order 2"))
        {
            myScript.StartOrder2();
        }
        if (GUILayout.Button("Setup Order 3"))
        {
            myScript.StartOrder3();
        }
        if (GUILayout.Button("Setup Order 4"))
        {
            myScript.StartOrder4();
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Re-connect Order Buttons"))
        {
            var connectMethod = myScript.GetType().GetMethod("ConnectOrderButtons",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (connectMethod != null)
            {
                connectMethod.Invoke(myScript, null);
                Debug.Log("Re-connected order buttons");
            }
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Clear PlayerPrefs"))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Cleared all PlayerPrefs");
        }
    }
}
#endif
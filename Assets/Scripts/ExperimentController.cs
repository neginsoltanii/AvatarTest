//Working Script without randomization

//using System.Collections.Generic;
//using UnityEngine;
//using UXF;

//public class ExperimentController : MonoBehaviour
//{
//    public Session session;
//    public FlagQuizManager flagQuizManager;
//    public STT_OpenAI sttController;

//    [Header("Participant Info")]
//    public string participantId = "001";

//    [Header("Scene-Specific Settings")]
//    public string interactionMethod = "ButtonPress";

//    private bool experimentStarted = false;

//    void Start()
//    {
//        participantId = ParticipantSessionConfig.instance.participantID;
//        interactionMethod = ParticipantSessionConfig.instance.GetCurrentSceneName();

//        // Setup session events
//        session.onTrialBegin.AddListener(OnUXFTrialBegin);
//        session.onTrialEnd.AddListener(OnUXFTrialEnd);

//    }

//    // Called by FlagQuizManager.OnStartButtonClicked()
//    public void StartExperiment()
//    {
//        if (experimentStarted)
//            return;

//        experimentStarted = true;

//        Debug.Log(Application.persistentDataPath);

//        // Create participant details
//        Dictionary<string, object> participantDetails = new Dictionary<string, object>
//        {
//            { "date", System.DateTime.Now.ToString("yyyy-MM-dd") },
//            { "interactionMethod", interactionMethod }
//        };

//        // Create block with 1 flag
//        session.CreateBlock(1);
//        session.blocks[0].settings.SetValue("interactionMethod", interactionMethod);

//        // Begin session 
//        session.Begin("FlagQuiz_" + interactionMethod, participantId, 1, participantDetails);

//        // Configure for this specific interaction method
//        ConfigureInteractionMethod(interactionMethod);

//        // Begin first trial
//        session.FirstTrial.Begin();
//    }


//    //AI: set up the specific STT controller based on which interaction method is being used in the current scene.
//    private void ConfigureInteractionMethod(string method)
//    {

//        sttController.ToggleQuizMode(true);

//        //simply enabling quiz mode for all methods
//        switch (method)
//        {
//            case "ButtonPress":
//                break;
//            case "EyeGaze":
//                break;
//            case "WakeWord":
//                break;
//            case "Silence":
//                break;
//        }
//    }

//    public void OnUXFTrialBegin(Trial trial)
//    {
//        // Sets which flag to display
//        flagQuizManager.currentDataFlagIndex = trial.number - 1;
//        flagQuizManager.currentClueIndex = 0; // Reset clue index for new flag


//        flagQuizManager.InitializePanels();

//        // Reset clue tracking
//        flagQuizManager.totalCluesProvided = 0;
//    }

//    public void OnUXFTrialEnd(Trial trial)
//    {
//        // Since we only have one trial per scene, when it ends, we'll end the session
//        if (trial == session.CurrentBlock.lastTrial)
//        {
//            Debug.Log("End of block reached");
//            session.End();
//        }
//        else
//        {
//            // Move to next trial if we had multiple trials
//            session.NextTrial.Begin();
//        }
//    }

//    // Record data methods
//    public void RecordCluePrompt(int clueNumber)
//    {
//        session.CurrentTrial.result["prompt_time_" + clueNumber] = Time.time;
//    }

//    public void RecordClueResponse(int clueNumber, float responseTime)
//    {
//        session.CurrentTrial.result["response_time_" + clueNumber] = responseTime;

//        if (session.CurrentTrial.result.ContainsKey("prompt_time_" + clueNumber))
//        {
//            float promptTime = (float)session.CurrentTrial.result["prompt_time_" + clueNumber];
//            session.CurrentTrial.result["response_duration_" + clueNumber] = responseTime - promptTime;
//        }
//    }

//    public void RecordAnswer(int selectedOption, bool isCorrect)
//    {
//        // Record the response data
//        session.CurrentTrial.result["selected_option"] = selectedOption;
//        session.CurrentTrial.result["correct_answer"] = isCorrect;

//        // Also record flag name
//        if (flagQuizManager.dataFlagManager != null &&
//            flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
//        {
//            session.CurrentTrial.result["flag_name"] =
//                flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
//        }
//    }

//    public void CompleteCurrentTrial()
//    {
//        session.CurrentTrial.End();
//    }
//}





//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UXF;

//public class ExperimentController : MonoBehaviour
//{
//    public Session session;
//    public FlagQuizManager flagQuizManager;
//    public STT_OpenAI sttController;

//    [Header("Participant Info")]
//    public string participantId = "001";

//    [Header("Scene-Specific Settings")]
//    public string interactionMethod = "Controller"; // Set this for each scene in Inspector

//    [Header("Debug")]
//    public bool verboseLogging = true;
//    public bool safeModeEnabled = true; // Enable this to prevent UXF from interfering with UI

//    private bool experimentStarted = false;
//    private bool inActiveClue = false; // Flag to track if we're in the middle of a clue
//    private bool inOptionSelection = false; // Track when user is selecting options
//    private bool inFeedbackScreen = false; // Track when showing correct/incorrect feedback
//    private bool inFinalSummary = false; // Track when in final summary screen

//    void Awake()
//    {
//        // Fix multiple EventSystems if present
//        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
//        if (eventSystems.Length > 1)
//        {
//            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");
//            for (int i = 1; i < eventSystems.Length; i++)
//            {
//                eventSystems[i].enabled = false;
//            }
//        }
//    }

//    void Start()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Start called");

//        if (session == null)
//        {
//            session = FindObjectOfType<Session>();
//            Debug.LogWarning("[ExperimentController] Session was auto-assigned via FindObjectOfType");
//        }

//        // Safety check
//        if (flagQuizManager == null)
//        {
//            flagQuizManager = FindObjectOfType<FlagQuizManager>();

//            if (flagQuizManager == null)
//            {
//                Debug.LogError("[ExperimentController] No FlagQuizManager found!");
//                return;
//            }
//            else
//            {
//                Debug.Log("[ExperimentController] FlagQuizManager auto-assigned");
//            }
//        }

//        // Setup session events
//        session.onTrialBegin.AddListener(OnUXFTrialBegin);
//        session.onTrialEnd.AddListener(OnUXFTrialEnd);

//        // Find and connect to the TTS component
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null && llmComponent.ttsOpenAI != null)
//        {
//            // Add our speech completion listener
//            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;

//            if (verboseLogging)
//                Debug.Log("[ExperimentController] Connected to TTS speech completion event");
//        }
//        else
//        {
//            Debug.LogWarning("[ExperimentController] Could not find LLM_OpenAI or TTS component");
//        }

//        // Get participant ID from ParticipantSessionConfig if available
//        if (ParticipantSessionConfig.instance != null)
//        {
//            participantId = ParticipantSessionConfig.instance.participantID;
//            Debug.Log("[ExperimentController] Using participant ID from ParticipantSessionConfig: " + participantId);
//        }
//    }

//    // This method tracks when agent finishes speaking
//    private void OnAgentFinishedSpeaking()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Agent finished speaking");

//        inActiveClue = false;

//        // Check if we're on the last clue
//        CheckIfLastClue();

//        // ADD THIS LINE - FORWARD THE EVENT TO FLAG QUIZ MANAGER
//        if (flagQuizManager != null)
//        {
//            flagQuizManager.OnAgentFinishedSpeaking();
//        }
//    }
//    // Helper method to check if we're on the last clue
//    private void CheckIfLastClue()
//    {
//        // Instead of directly accessing contentPanels, we could add a public method 
//        // in FlagQuizManager like IsLastClue() that returns this info

//        // For now, we'll use a simplistic approach that might need customization
//        // based on your FlagQuizManager implementation
//        if (flagQuizManager.currentClueIndex >= 3) // Assuming 4 clues (0-3)
//        {
//            inOptionSelection = true;
//            if (verboseLogging)
//                Debug.Log("[ExperimentController] Final clue complete - now in option selection phase");
//        }
//    }

//    // Called by FlagQuizManager.OnStartButtonClicked()
//    public void StartExperiment()
//    {
//        if (experimentStarted)
//            return;

//        experimentStarted = true;

//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Starting experiment");

//        // Store current UI state
//        bool currentAgentResponded = flagQuizManager.agentHasResponded;
//        int currentClueIndex = flagQuizManager.currentClueIndex;

//        // Create participant details
//        Dictionary<string, object> participantDetails = new Dictionary<string, object>
//        {
//            { "date", System.DateTime.Now.ToString("yyyy-MM-dd") },
//            { "interactionMethod", interactionMethod }
//        };

//        // Create block with 1 flag (or however many you want in this scene)
//        session.CreateBlock(1);
//        session.blocks[0].settings.SetValue("interactionMethod", interactionMethod);

//        // Begin session with scene-specific name
//        session.Begin("FlagQuiz_" + interactionMethod, participantId, 1, participantDetails);

//        // Configure for this specific interaction method
//        ConfigureInteractionMethod(interactionMethod);

//        // Begin first trial
//        session.FirstTrial.Begin();

//        // Restore original UI state if needed
//        if (currentClueIndex > 0 || currentAgentResponded)
//        {
//            if (verboseLogging)
//                Debug.Log($"[ExperimentController] Restoring UI state: clueIndex={currentClueIndex}, agentResponded={currentAgentResponded}");

//            flagQuizManager.agentHasResponded = currentAgentResponded;
//            flagQuizManager.currentClueIndex = currentClueIndex;
//        }
//    }

//    //private void ConfigureInteractionMethod(string method)
//    //{
//    //    // Configure your STT controller for this specific interaction method
//    //    if (sttController != null)
//    //    {
//    //        sttController.ToggleQuizMode(true);
//    //    }
//    //    else
//    //    {
//    //        sttController = FindObjectOfType<STT_OpenAI>();
//    //        if (sttController != null)
//    //        {
//    //            sttController.ToggleQuizMode(true);
//    //        }
//    //        else
//    //        {
//    //            Debug.LogWarning("[ExperimentController] Could not find STT_OpenAI component");
//    //        }
//    //    }

//    //    // Scene-specific configuration
//    //    switch (method)
//    //    {
//    //        case "Controller":
//    //            // Already in button press mode by default
//    //            break;
//    //        case "EyeGaze":
//    //            // Configure specific settings for eye gaze
//    //            break;
//    //        case "WakeWord":
//    //            // Configure specific settings for wake word
//    //            break;
//    //        case "VoiceActivation":
//    //            // Configure specific settings for silence detection
//    //            break;
//    //    }
//    //}

//    // Enhanced configuration method
//    private void ConfigureInteractionMethod(string method)
//    {
//        // First find the STT controller if not assigned
//        if (sttController == null)
//        {
//            sttController = FindObjectOfType<STT_OpenAI>();
//            if (sttController == null)
//            {
//                Debug.LogError("No STT_OpenAI component found in scene!");
//                return;
//            }
//        }

//        Debug.Log($"Configuring for interaction method: {method}");

//        // Enable quiz mode for all methods
//        sttController.ToggleQuizMode(true);

//        // Configure method-specific settings
//        switch (method)
//        {
//            case "Controller":
//                // Find STT_Input_Controller
//                var controllerSTT = FindObjectOfType<STT_Input_Controller>();
//                if (controllerSTT != null)
//                {
//                    Debug.Log("Found and configured Controller STT");
//                }
//                break;

//            case "EyeGaze":
//                // Find Eye Gaze STT
//                var eyeGazeSTT = FindObjectOfType<STT_Input_EyeGaze>();
//                if (eyeGazeSTT != null)
//                {
//                    Debug.Log("Found and configured EyeGaze STT");
//                }
//                break;

//            case "WakeWord":
//                // Find Wake Word STT
//                var wakeWordSTT = FindObjectOfType<STT_Input_WakeWord>();
//                if (wakeWordSTT != null)
//                {
//                    Debug.Log("Found and configured WakeWord STT");
//                }
//                break;

//            case "VoiceActivation":
//                // Find Voice Detection STT
//                var voiceActivationSTT = FindObjectOfType<STT_Input_VoiceActivation>(); 
//                if (voiceActivationSTT != null)
//                {
//                    Debug.Log("Found and configured VoiceActivation STT");
//                }
//                break;

//            default:
//                Debug.LogWarning($"Unknown interaction method: {method}");
//                break;
//        }
//    }

//    public void OnUXFTrialBegin(Trial trial)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] OnUXFTrialBegin - trial #{trial.number}");

//        // CRITICAL: Never reset UI state if we're in the middle of interactive flows
//        if ((inActiveClue || inOptionSelection || inFeedbackScreen || inFinalSummary) && safeModeEnabled)
//        {
//            Debug.LogWarning("[ExperimentController] In active UI state - preserving all UI state!");
//            return;
//        }

//        // Store the current state before making changes
//        int previousClueIndex = flagQuizManager.currentClueIndex;
//        bool previousAgentResponded = flagQuizManager.agentHasResponded;
//        int previousCluesProvided = flagQuizManager.totalCluesProvided;

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Before changes - clueIndex: {previousClueIndex}, " +
//                  $"agentResponded: {previousAgentResponded}, cluesProvided: {previousCluesProvided}");

//        // Only reset UI state for the first trial
//        if (trial.number == 1 && safeModeEnabled)
//        {
//            // Set up flag for initial trial
//            flagQuizManager.currentDataFlagIndex = 0; // Start with the first flag

//            // Only reset clue index if we're sure we're starting a new session
//            if (previousClueIndex == 0)
//            {
//                flagQuizManager.currentClueIndex = 0;     // Reset clue index
//                flagQuizManager.totalCluesProvided = 0;   // Reset clue tracking
//                flagQuizManager.InitializePanels();
//            }
//            else
//            {
//                if (verboseLogging)
//                    Debug.Log("[ExperimentController] Preserving non-zero clue index");
//            }
//        }
//        else
//        {
//            // For subsequent trials, NEVER reset values that would affect the UI state
//            if (verboseLogging)
//                Debug.Log("[ExperimentController] Preserving UI state - not initial trial");
//        }

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] After changes - clueIndex: {flagQuizManager.currentClueIndex}, " +
//                  $"agentResponded: {flagQuizManager.agentHasResponded}, cluesProvided: {flagQuizManager.totalCluesProvided}");
//    }

//    public void OnUXFTrialEnd(Trial trial)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] OnUXFTrialEnd - trial #{trial.number}");

//        // CRITICAL: Never end a trial if we're in any interactive UI state
//        if ((inActiveClue || inOptionSelection || inFeedbackScreen) && safeModeEnabled && !inFinalSummary)
//        {
//            Debug.LogWarning("[ExperimentController] Prevented trial end during active UI state!");
//            return;
//        }

//        // Only end the session if we're really at the last trial
//        if (trial == session.CurrentBlock.lastTrial)
//        {
//            if (verboseLogging)
//                Debug.Log("[ExperimentController] End of block reached - ending session");

//            session.End();
//        }
//        else
//        {
//            // Store important UI state before trial transition
//            if (verboseLogging)
//                Debug.Log("[ExperimentController] Moving to next trial");

//            // Store current UI state before transitioning
//            bool wasAgentResponded = flagQuizManager.agentHasResponded;
//            int wasClueIndex = flagQuizManager.currentClueIndex;
//            int wasCluesProvided = flagQuizManager.totalCluesProvided;

//            // Begin next trial
//            session.NextTrial.Begin();

//            // Restore important UI state
//            if (safeModeEnabled)
//            {
//                flagQuizManager.agentHasResponded = wasAgentResponded;
//                flagQuizManager.currentClueIndex = wasClueIndex;
//                flagQuizManager.totalCluesProvided = wasCluesProvided;

//                if (verboseLogging)
//                    Debug.Log($"[ExperimentController] Restored UI state after trial transition: " +
//                          $"agentResponded={wasAgentResponded}, clueIndex={wasClueIndex}");
//            }
//        }
//    }

//    // Record data methods
//    public void RecordCluePrompt(int clueNumber)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recording prompt for clue #{clueNumber}");

//        // Mark that we're in an active clue
//        inActiveClue = true;

//        // Clear other interactive states
//        inOptionSelection = false;
//        inFeedbackScreen = false;
//        inFinalSummary = false;

//        // Record the prompt time
//        session.CurrentTrial.result["prompt_time_" + clueNumber] = Time.time;
//    }

//    public void RecordClueResponse(int clueNumber, float responseTime)
//    {
//        // Debug what's happening
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recording response for clue #{clueNumber} at time {responseTime}");

//        // Store current state before recording
//        bool wasAgentResponded = flagQuizManager.agentHasResponded;
//        int wasClueIndex = flagQuizManager.currentClueIndex;

//        // Record the data
//        session.CurrentTrial.result["response_time_" + clueNumber] = responseTime;

//        if (session.CurrentTrial.result.ContainsKey("prompt_time_" + clueNumber))
//        {
//            float promptTime = (float)session.CurrentTrial.result["prompt_time_" + clueNumber];
//            session.CurrentTrial.result["response_duration_" + clueNumber] = responseTime - promptTime;
//        }

//        // Ensure we don't overwrite the UI state
//        if (safeModeEnabled)
//        {
//            flagQuizManager.agentHasResponded = wasAgentResponded;
//            flagQuizManager.currentClueIndex = wasClueIndex;

//            if (verboseLogging)
//                Debug.Log($"[ExperimentController] After recording, preserved state: agentHasResponded={flagQuizManager.agentHasResponded}, clueIndex={flagQuizManager.currentClueIndex}");
//        }
//    }

//    public void RecordAnswer(int selectedOption, bool isCorrect)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recording answer: option={selectedOption}, correct={isCorrect}");

//        // Store current state
//        bool wasAgentResponded = flagQuizManager.agentHasResponded;

//        // Record the response data
//        session.CurrentTrial.result["selected_option"] = selectedOption;
//        session.CurrentTrial.result["correct_answer"] = isCorrect;

//        // Also record flag name for better data analysis
//        if (flagQuizManager.dataFlagManager != null &&
//            flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
//        {
//            session.CurrentTrial.result["flag_name"] =
//                flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
//        }

//        // Restore state
//        if (safeModeEnabled)
//            flagQuizManager.agentHasResponded = wasAgentResponded;

//        // We're done with option selection, now enter feedback screen state
//        inOptionSelection = false;
//        inFeedbackScreen = true;

//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Option selection complete, now in feedback screen");
//    }

//    // Call this when the "Next Flag" button is pressed
//    public void CompleteCurrentTrial()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] CompleteCurrentTrial called");

//        // Only complete trial if not in an interactive UI state
//        if ((inActiveClue || inOptionSelection) && safeModeEnabled && !inFinalSummary)
//        {
//            Debug.LogWarning("[ExperimentController] Prevented trial completion during active UI state!");
//            return;
//        }

//        // Now we're leaving the feedback screen
//        inFeedbackScreen = false;

//        // Just force a save by ending the trial
//        session.CurrentTrial.End();

//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Trial ended - data should be saved automatically");
//    }

//    // You can call this from FlagQuizManager to notify when Next Flag is clicked
//    public void OnNextFlagButtonClicked()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Next Flag button clicked");

//        // Reset all UI state flags as we're moving to a new flag
//        inActiveClue = false;
//        inOptionSelection = false;
//        inFeedbackScreen = false;
//        inFinalSummary = false;
//    }

//    // You can call this from FlagQuizManager to notify when entering final summary
//    public void OnEnterFinalSummary()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Entered final summary screen");

//        // Set final summary state
//        inFinalSummary = true;

//        // Clear other states
//        inActiveClue = false;
//        inOptionSelection = false;
//        inFeedbackScreen = false;
//    }

//    // Add this method to make it accessible from FlagQuizManager
//    public void SetInOptionSelection(bool value)
//    {
//        inOptionSelection = value;
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Option selection state set to: {value}");
//    }

//    // Called by FlagQuizManager.OnFinalInteractionButtonClicked()
//    public void OnFinalInteractionButtonClicked(string nextSceneName)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Final interaction button clicked, loading scene: {nextSceneName}");

//        // Make sure UXF session is properly ended if it exists and is initialized
//        if (Session.instance != null && Session.instance.hasInitialised)
//        {
//            Debug.Log("Ending UXF session and saving data...");
//            Session.instance.End();
//        }

//        // Wait a moment to ensure data saving is complete
//        StartCoroutine(LoadNextSceneAfterDelay(nextSceneName));
//    }

//    // Helper coroutine to load next scene after a short delay
//    private IEnumerator LoadNextSceneAfterDelay(string nextSceneName)
//    {
//        // Wait to ensure data is flushed to storage
//        Debug.Log("Waiting before loading next scene...");
//        yield return new WaitForSeconds(1.5f);

//        Debug.Log("Loading next scene: " + nextSceneName);
//        if (!string.IsNullOrEmpty(nextSceneName))
//        {
//            SceneManager.LoadScene(nextSceneName);
//        }
//        else
//        {
//            Debug.LogWarning("Next scene name not set!");
//        }
//    }

//    private void OnDestroy()
//    {
//        // Clean up event listeners
//        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
//        if (llmComponent != null && llmComponent.ttsOpenAI != null)
//        {
//            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
//        }
//    }
//}



using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UXF;

public class ExperimentController : MonoBehaviour
{
    public Session session;
    public FlagQuizManager flagQuizManager;
    public STT_OpenAI sttController;

    [Header("Participant Info")]
    public string participantId = "001";

    [Header("Scene-Specific Settings")]
    public string interactionMethod = "Controller"; // Set this for each scene in Inspector

    [Header("Debug")]
    public bool verboseLogging = true;
    public bool safeModeEnabled = true; // Enable this to prevent UXF from interfering with UI

    private bool experimentStarted = false;
    private bool inActiveClue = false; // Flag to track if we're in the middle of a clue
    private bool inOptionSelection = false; // Track when user is selecting options
    private bool inFeedbackScreen = false; // Track when showing correct/incorrect feedback
    private bool inFinalSummary = false; // Track when in final summary screen

    void Awake()
    {
        // Fix multiple EventSystems if present
        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystems.Length > 1)
        {
            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - keeping only one");
            for (int i = 1; i < eventSystems.Length; i++)
            {
                eventSystems[i].enabled = false;
            }
        }
    }

    void Start()
    {
        if (verboseLogging)
            Debug.Log("[ExperimentController] Start called");

        if (session == null)
        {
            session = FindObjectOfType<Session>();
            Debug.LogWarning("[ExperimentController] Session was auto-assigned via FindObjectOfType");
        }

        // Safety check
        if (flagQuizManager == null)
        {
            flagQuizManager = FindObjectOfType<FlagQuizManager>();

            if (flagQuizManager == null)
            {
                Debug.LogError("[ExperimentController] No FlagQuizManager found!");
                return;
            }
            else
            {
                Debug.Log("[ExperimentController] FlagQuizManager auto-assigned");
            }
        }

        // Auto-detect the current interaction method from the scene name if not set
        if (string.IsNullOrEmpty(interactionMethod))
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            if (currentSceneName.Contains("Controller"))
                interactionMethod = "Controller";
            else if (currentSceneName.Contains("EyeGaze"))
                interactionMethod = "EyeGaze";
            else if (currentSceneName.Contains("WakeWord"))
                interactionMethod = "WakeWord";
            else if (currentSceneName.Contains("VoiceActivation"))
                interactionMethod = "VoiceActivation";

            Debug.Log("[ExperimentController] Auto-detected interaction method: " + interactionMethod);
        }

        // Setup session events
        session.onTrialBegin.AddListener(OnUXFTrialBegin);
        session.onTrialEnd.AddListener(OnUXFTrialEnd);

        // Find and connect to the TTS component
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            // Add our speech completion listener
            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
            llmComponent.ttsOpenAI.OnSpeechCompleted += OnAgentFinishedSpeaking;

            if (verboseLogging)
                Debug.Log("[ExperimentController] Connected to TTS speech completion event");
        }
        else
        {
            Debug.LogWarning("[ExperimentController] Could not find LLM_OpenAI or TTS component");
        }

        // Get participant ID from ParticipantSessionConfig if available
        if (ParticipantSessionConfig.instance != null)
        {
            participantId = ParticipantSessionConfig.instance.participantID;
            Debug.Log("[ExperimentController] Using participant ID from ParticipantSessionConfig: " + participantId);
        }
    }

    // This method tracks when agent finishes speaking
    private void OnAgentFinishedSpeaking()
    {
        if (verboseLogging)
            Debug.Log("[ExperimentController] Agent finished speaking");

        inActiveClue = false;

        // Check if we're on the last clue
        CheckIfLastClue();

        // Forward the event to flag quiz manager
        if (flagQuizManager != null)
        {
            flagQuizManager.OnAgentFinishedSpeaking();
        }
    }

    // Helper method to check if we're on the last clue
    private void CheckIfLastClue()
    {
        // Check if we're on the last clue index
        if (flagQuizManager.currentClueIndex >= 3) // Assuming 4 clues (0-3)
        {
            inOptionSelection = true;
            if (verboseLogging)
                Debug.Log("[ExperimentController] Final clue complete - now in option selection phase");
        }
    }

    // Called by FlagQuizManager.OnStartButtonClicked()
    public void StartExperiment()
    {
        if (experimentStarted)
            return;

        experimentStarted = true;

        if (verboseLogging)
            Debug.Log("[ExperimentController] Starting experiment");

        // Store current UI state
        bool currentAgentResponded = flagQuizManager.agentHasResponded;
        int currentClueIndex = flagQuizManager.currentClueIndex;

        // Create participant details
        Dictionary<string, object> participantDetails = new Dictionary<string, object>
        {
            { "date", System.DateTime.Now.ToString("yyyy-MM-dd") },
            { "interactionMethod", interactionMethod },
            { "participantId", participantId }
        };

        // Create block with 1 flag (or however many you want in this scene)
        session.CreateBlock(1);
        session.blocks[0].settings.SetValue("interactionMethod", interactionMethod);

        // Begin session with scene-specific name
        try
        {
            string sessionName = "FlagQuiz_" + interactionMethod;
            session.Begin(sessionName, participantId, 1, participantDetails);
            Debug.Log("[ExperimentController] UXF Session started: " + sessionName);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error starting session: " + e.Message);
        }

        // Configure for this specific interaction method
        ConfigureInteractionMethod(interactionMethod);

        // Begin first trial
        try
        {
            session.FirstTrial.Begin();
            Debug.Log("[ExperimentController] First trial started");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error beginning first trial: " + e.Message);
        }

        // Restore original UI state if needed
        if (currentClueIndex > 0 || currentAgentResponded)
        {
            if (verboseLogging)
                Debug.Log($"[ExperimentController] Restoring UI state: clueIndex={currentClueIndex}, agentResponded={currentAgentResponded}");

            flagQuizManager.agentHasResponded = currentAgentResponded;
            flagQuizManager.currentClueIndex = currentClueIndex;
        }
    }

    // Enhanced configuration method
    private void ConfigureInteractionMethod(string method)
    {
        // First find the STT controller if not assigned
        if (sttController == null)
        {
            sttController = FindObjectOfType<STT_OpenAI>();
            if (sttController == null)
            {
                Debug.LogError("No STT_OpenAI component found in scene!");
                return;
            }
        }

        Debug.Log($"Configuring for interaction method: {method}");

        // Enable quiz mode for all methods
        sttController.ToggleQuizMode(true);

        // Configure method-specific settings
        switch (method)
        {
            case "Controller":
                // Find STT_Input_Controller
                var controllerSTT = FindObjectOfType<STT_Input_Controller>();
                if (controllerSTT != null)
                {
                    Debug.Log("Found and configured Controller STT");
                }
                break;

            case "EyeGaze":
                // Find Eye Gaze STT
                var eyeGazeSTT = FindObjectOfType<STT_Input_EyeGaze>();
                if (eyeGazeSTT != null)
                {
                    Debug.Log("Found and configured EyeGaze STT");
                }
                break;

            case "WakeWord":
                // Find Wake Word STT
                var wakeWordSTT = FindObjectOfType<STT_Input_WakeWord>();
                if (wakeWordSTT != null)
                {
                    Debug.Log("Found and configured WakeWord STT");
                }
                break;

            case "VoiceActivation":
                // Find Voice Detection STT
                var voiceActivationSTT = FindObjectOfType<STT_Input_VoiceActivation>();
                if (voiceActivationSTT != null)
                {
                    Debug.Log("Found and configured VoiceActivation STT");
                }
                break;

            default:
                Debug.LogWarning($"Unknown interaction method: {method}");
                break;
        }
    }

    public void OnUXFTrialBegin(Trial trial)
    {
        if (verboseLogging)
            Debug.Log($"[ExperimentController] OnUXFTrialBegin - trial #{trial.number}");

        // CRITICAL: Never reset UI state if we're in the middle of interactive flows
        if ((inActiveClue || inOptionSelection || inFeedbackScreen || inFinalSummary) && safeModeEnabled)
        {
            Debug.LogWarning("[ExperimentController] In active UI state - preserving all UI state!");
            return;
        }

        // Store the current state before making changes
        int previousClueIndex = flagQuizManager.currentClueIndex;
        bool previousAgentResponded = flagQuizManager.agentHasResponded;
        int previousCluesProvided = flagQuizManager.totalCluesProvided;

        if (verboseLogging)
            Debug.Log($"[ExperimentController] Before changes - clueIndex: {previousClueIndex}, " +
                  $"agentResponded: {previousAgentResponded}, cluesProvided: {previousCluesProvided}");

        // Only reset UI state for the first trial
        if (trial.number == 1 && safeModeEnabled)
        {
            // Set up flag for initial trial
            flagQuizManager.currentDataFlagIndex = 0; // Start with the first flag

            // Only reset clue index if we're sure we're starting a new session
            if (previousClueIndex == 0)
            {
                flagQuizManager.currentClueIndex = 0;     // Reset clue index
                flagQuizManager.totalCluesProvided = 0;   // Reset clue tracking
                flagQuizManager.InitializePanels();
            }
            else
            {
                if (verboseLogging)
                    Debug.Log("[ExperimentController] Preserving non-zero clue index");
            }
        }
        else
        {
            // For subsequent trials, NEVER reset values that would affect the UI state
            if (verboseLogging)
                Debug.Log("[ExperimentController] Preserving UI state - not initial trial");
        }

        if (verboseLogging)
            Debug.Log($"[ExperimentController] After changes - clueIndex: {flagQuizManager.currentClueIndex}, " +
                  $"agentResponded: {flagQuizManager.agentHasResponded}, cluesProvided: {flagQuizManager.totalCluesProvided}");
    }

    public void OnUXFTrialEnd(Trial trial)
    {
        if (verboseLogging)
            Debug.Log($"[ExperimentController] OnUXFTrialEnd - trial #{trial.number}");

        // CRITICAL: Never end a trial if we're in any interactive UI state
        if ((inActiveClue || inOptionSelection || inFeedbackScreen) && safeModeEnabled && !inFinalSummary)
        {
            Debug.LogWarning("[ExperimentController] Prevented trial end during active UI state!");
            return;
        }

        // Only end the session if we're really at the last trial
        if (trial == session.CurrentBlock.lastTrial)
        {
            if (verboseLogging)
                Debug.Log("[ExperimentController] End of block reached - ending session");

            try
            {
                session.End();
                Debug.Log("[ExperimentController] Session ended successfully");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error ending session: " + e.Message);
            }
        }
        else
        {
            // Store important UI state before trial transition
            if (verboseLogging)
                Debug.Log("[ExperimentController] Moving to next trial");

            // Store current UI state before transitioning
            bool wasAgentResponded = flagQuizManager.agentHasResponded;
            int wasClueIndex = flagQuizManager.currentClueIndex;
            int wasCluesProvided = flagQuizManager.totalCluesProvided;

            // Begin next trial
            try
            {
                session.NextTrial.Begin();
                Debug.Log("[ExperimentController] Next trial started");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error beginning next trial: " + e.Message);
            }

            // Restore important UI state
            if (safeModeEnabled)
            {
                flagQuizManager.agentHasResponded = wasAgentResponded;
                flagQuizManager.currentClueIndex = wasClueIndex;
                flagQuizManager.totalCluesProvided = wasCluesProvided;

                if (verboseLogging)
                    Debug.Log($"[ExperimentController] Restored UI state after trial transition: " +
                          $"agentResponded={wasAgentResponded}, clueIndex={wasClueIndex}");
            }
        }
    }

    // Record data methods
    public void RecordCluePrompt(int clueNumber)
    {
        if (verboseLogging)
            Debug.Log($"[ExperimentController] Recording prompt for clue #{clueNumber}");

        // Mark that we're in an active clue
        inActiveClue = true;

        // Clear other interactive states
        inOptionSelection = false;
        inFeedbackScreen = false;
        inFinalSummary = false;

        // Make sure the session is initialized and has a current trial
        if (session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            try
            {
                // Record the prompt time
                session.CurrentTrial.result["prompt_time_" + clueNumber] = Time.time;
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error recording prompt time: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Can't record prompt - session not initialized or no current trial");
        }
    }

    public void RecordClueResponse(int clueNumber, float responseTime)
    {
        // Debug what's happening
        if (verboseLogging)
            Debug.Log($"[ExperimentController] Recording response for clue #{clueNumber} at time {responseTime}");

        // Store current state before recording
        bool wasAgentResponded = flagQuizManager.agentHasResponded;
        int wasClueIndex = flagQuizManager.currentClueIndex;

        // Make sure we have a valid session and trial
        if (session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            try
            {
                // Record the data
                session.CurrentTrial.result["response_time_" + clueNumber] = responseTime;

                if (session.CurrentTrial.result.ContainsKey("prompt_time_" + clueNumber))
                {
                    float promptTime = (float)session.CurrentTrial.result["prompt_time_" + clueNumber];
                    session.CurrentTrial.result["response_duration_" + clueNumber] = responseTime - promptTime;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error recording response time: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Can't record response - session not initialized or no current trial");
        }

        // Ensure we don't overwrite the UI state
        if (safeModeEnabled)
        {
            flagQuizManager.agentHasResponded = wasAgentResponded;
            flagQuizManager.currentClueIndex = wasClueIndex;

            if (verboseLogging)
                Debug.Log($"[ExperimentController] After recording, preserved state: agentHasResponded={flagQuizManager.agentHasResponded}, clueIndex={flagQuizManager.currentClueIndex}");
        }
    }

    public void RecordAnswer(int selectedOption, bool isCorrect)
    {
        if (verboseLogging)
            Debug.Log($"[ExperimentController] Recording answer: option={selectedOption}, correct={isCorrect}");

        // Store current state
        bool wasAgentResponded = flagQuizManager.agentHasResponded;

        // Make sure we have a valid session and trial
        if (session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            try
            {
                // Record the response data
                session.CurrentTrial.result["selected_option"] = selectedOption;
                session.CurrentTrial.result["correct_answer"] = isCorrect;

                // Also record flag name for better data analysis
                if (flagQuizManager.dataFlagManager != null &&
                    flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
                {
                    session.CurrentTrial.result["flag_name"] =
                        flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error recording answer: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Can't record answer - session not initialized or no current trial");
        }

        // Restore state
        if (safeModeEnabled)
            flagQuizManager.agentHasResponded = wasAgentResponded;

        // We're done with option selection, now enter feedback screen state
        inOptionSelection = false;
        inFeedbackScreen = true;

        if (verboseLogging)
            Debug.Log("[ExperimentController] Option selection complete, now in feedback screen");
    }

    // Call this when the "Next Flag" button is pressed
    public void CompleteCurrentTrial()
    {
        if (verboseLogging)
            Debug.Log("[ExperimentController] CompleteCurrentTrial called");

        // Only complete trial if not in an interactive UI state
        if ((inActiveClue || inOptionSelection) && safeModeEnabled && !inFinalSummary)
        {
            Debug.LogWarning("[ExperimentController] Prevented trial completion during active UI state!");
            return;
        }

        // Now we're leaving the feedback screen
        inFeedbackScreen = false;

        // Only try to end the trial if the session is valid
        if (session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            try
            {
                // Just force a save by ending the trial
                session.CurrentTrial.End();
                if (verboseLogging)
                    Debug.Log("[ExperimentController] Trial ended - data should be saved automatically");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error ending trial: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Can't complete trial - session not initialized or no current trial");
        }
    }

    // You can call this from FlagQuizManager to notify when Next Flag is clicked
    public void OnNextFlagButtonClicked()
    {
        if (verboseLogging)
            Debug.Log("[ExperimentController] Next Flag button clicked");

        // Reset all UI state flags as we're moving to a new flag
        inActiveClue = false;
        inOptionSelection = false;
        inFeedbackScreen = false;
        inFinalSummary = false;
    }

    // You can call this from FlagQuizManager to notify when entering final summary
    public void OnEnterFinalSummary()
    {
        if (verboseLogging)
            Debug.Log("[ExperimentController] Entered final summary screen");

        // Set final summary state
        inFinalSummary = true;

        // Clear other states
        inActiveClue = false;
        inOptionSelection = false;
        inFeedbackScreen = false;
    }

    // Add this method to make it accessible from FlagQuizManager
    public void SetInOptionSelection(bool value)
    {
        inOptionSelection = value;
        if (verboseLogging)
            Debug.Log($"[ExperimentController] Option selection state set to: {value}");
    }

    // Called by FlagQuizManager.OnFinalInteractionButtonClicked()
    public void OnFinalInteractionButtonClicked(string nextSceneName)
    {
        if (verboseLogging)
            Debug.Log($"[ExperimentController] Final interaction button clicked, loading scene: {nextSceneName}");

        // Make sure UXF session is properly ended if it exists and is initialized
        if (Session.instance != null && Session.instance.hasInitialised)
        {
            try
            {
                Debug.Log("Ending UXF session and saving data...");
                Session.instance.End();
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error ending session: " + e.Message);
            }
        }

        // Wait a moment to ensure data saving is complete
        StartCoroutine(LoadNextSceneAfterDelay(nextSceneName));
    }

    // Helper coroutine to load next scene after a short delay
    private IEnumerator LoadNextSceneAfterDelay(string nextSceneName)
    {
        // Wait to ensure data is flushed to storage
        Debug.Log("Waiting before loading next scene...");
        yield return new WaitForSeconds(1.5f);

        Debug.Log("Loading next scene: " + nextSceneName);
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name not set!");
        }
    }

    private void OnDestroy()
    {
        // Clean up event listeners
        LLM_OpenAI llmComponent = FindObjectOfType<LLM_OpenAI>();
        if (llmComponent != null && llmComponent.ttsOpenAI != null)
        {
            llmComponent.ttsOpenAI.OnSpeechCompleted -= OnAgentFinishedSpeaking;
        }

        // Clean up session events
        if (session != null)
        {
            session.onTrialBegin.RemoveListener(OnUXFTrialBegin);
            session.onTrialEnd.RemoveListener(OnUXFTrialEnd);
        }
    }
}
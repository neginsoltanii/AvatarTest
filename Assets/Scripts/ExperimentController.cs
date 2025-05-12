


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
//    public string interactionMethod = "Controller";

//    [Header("Debug")]
//    public bool verboseLogging = true;
//    public bool useUXF = true; // Toggle UXF on/off for testing
//    public bool safeModeEnabled = true;

//    private bool experimentStarted = false;

//    // Simple data collection without complex trial management
//    private Dictionary<string, object> sessionData = new Dictionary<string, object>();
//    private List<Dictionary<string, object>> flagResults = new List<Dictionary<string, object>>();
//    private Dictionary<string, object> currentFlagData = new Dictionary<string, object>();

//    // Track which flag we're on
//    private int totalFlagsInScene = 0;
//    private bool sessionCompleted = false;

//    void Awake()
//    {
//        // Fix multiple EventSystems - critical for VR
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

//        // Auto-assign components
//        if (session == null)
//            session = FindObjectOfType<Session>();

//        if (flagQuizManager == null)
//            flagQuizManager = FindObjectOfType<FlagQuizManager>();

//        // Auto-detect interaction method
//        if (string.IsNullOrEmpty(interactionMethod))
//        {
//            string currentSceneName = SceneManager.GetActiveScene().name;
//            if (currentSceneName.Contains("Controller"))
//                interactionMethod = "Controller";
//            else if (currentSceneName.Contains("EyeGaze"))
//                interactionMethod = "EyeGaze";
//            else if (currentSceneName.Contains("WakeWord"))
//                interactionMethod = "WakeWord";
//            else if (currentSceneName.Contains("VoiceActivation"))
//                interactionMethod = "VoiceActivation";
//        }

//        // Get participant ID
//        if (ParticipantSessionConfig.instance != null)
//        {
//            participantId = ParticipantSessionConfig.instance.participantID;
//        }

//        // Get total number of flags for this scene
//        if (flagQuizManager != null && flagQuizManager.dataFlagManager != null)
//        {
//            totalFlagsInScene = flagQuizManager.dataFlagManager.quizFlags.Count;
//            Debug.Log($"[ExperimentController] Found {totalFlagsInScene} flags in this scene");
//        }

//        // Initialize session data
//        sessionData["interaction_method"] = interactionMethod;
//        sessionData["participant_id"] = participantId;
//        sessionData["start_time"] = System.DateTime.Now.ToString();
//        sessionData["unity_scene"] = SceneManager.GetActiveScene().name;
//        sessionData["total_flags_in_scene"] = totalFlagsInScene;
//    }

//    // Simple experiment start - minimal UXF impact
//    public void StartExperiment()
//    {
//        if (experimentStarted)
//            return;

//        experimentStarted = true;
//        Debug.Log("[ExperimentController] Starting experiment");

//        if (useUXF && session != null)
//        {
//            try
//            {
//                // Create ONLY ONE block with ONE trial for the entire scene
//                // This trial will contain data for ALL flags in this scene
//                session.CreateBlock(1);

//                Dictionary<string, object> participantDetails = new Dictionary<string, object>
//                {
//                    { "interaction_method", interactionMethod },
//                    { "participant_id", participantId },
//                    { "scene_name", SceneManager.GetActiveScene().name },
//                    { "total_flags", totalFlagsInScene }
//                };

//                session.Begin("FlagQuiz_" + interactionMethod, participantId, 1, participantDetails);
//                session.FirstTrial.Begin();

//                // Store initial trial info
//                session.CurrentTrial.result["trial_type"] = "full_scene";
//                session.CurrentTrial.result["scene_name"] = SceneManager.GetActiveScene().name;
//                session.CurrentTrial.result["interaction_method"] = interactionMethod;

//                Debug.Log("[ExperimentController] UXF Session started - ONE trial for entire scene");
//            }
//            catch (System.Exception e)
//            {
//                Debug.LogError("UXF Error (non-critical): " + e.Message);
//                useUXF = false; // Disable UXF if it causes issues
//            }
//        }

//        // Configure STT
//        ConfigureInteractionMethod(interactionMethod);

//        // Start first flag
//        StartNewFlag();
//    }

//    // Track flag starts
//    public void StartNewFlag()
//    {
//        currentFlagData.Clear();
//        currentFlagData["flag_index"] = flagQuizManager.currentDataFlagIndex;
//        currentFlagData["flag_start_time"] = Time.time;

//        if (flagQuizManager.dataFlagManager != null &&
//            flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
//        {
//            currentFlagData["flag_name"] = flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
//        }

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Started tracking flag {flagQuizManager.currentDataFlagIndex}");
//    }

//    // Simple recording methods that don't interfere with UI
//    public void RecordCluePrompt(int clueNumber)
//    {
//        currentFlagData[$"clue_{clueNumber}_prompt_time"] = Time.time;

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded prompt for clue {clueNumber}");
//    }

//    public void RecordClueResponse(int clueNumber, float responseTime)
//    {
//        currentFlagData[$"clue_{clueNumber}_response_time"] = responseTime;

//        if (currentFlagData.ContainsKey($"clue_{clueNumber}_prompt_time"))
//        {
//            float promptTime = (float)currentFlagData[$"clue_{clueNumber}_prompt_time"];
//            currentFlagData[$"clue_{clueNumber}_duration"] = responseTime - promptTime;
//        }

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded response for clue {clueNumber}");
//    }

//    public void RecordAnswer(int selectedOption, bool isCorrect)
//    {
//        currentFlagData["selected_option"] = selectedOption;
//        currentFlagData["correct_answer"] = isCorrect;
//        currentFlagData["answer_time"] = Time.time;

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded answer: {selectedOption}, correct: {isCorrect}");
//    }

//    public void RecordTranscribedSpeech(string text, int clueNumber)
//    {
//        string key = $"clue_{clueNumber}_transcription";
//        if (currentFlagData.ContainsKey(key))
//        {
//            currentFlagData[key] = currentFlagData[key] + " | " + text;
//        }
//        else
//        {
//            currentFlagData[key] = text;
//        }

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded transcription for clue {clueNumber}: {text}");
//    }

//    public void RecordLLMResponse(string response, int clueNumber)
//    {
//        string key = $"clue_{clueNumber}_response";
//        if (currentFlagData.ContainsKey(key))
//        {
//            currentFlagData[key] = currentFlagData[key] + " | " + response;
//        }
//        else
//        {
//            currentFlagData[key] = response;
//        }

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded LLM response for clue {clueNumber}: {response}");
//    }

//    // Complete flag (called when clicking Next Flag)
//    public void CompleteCurrentFlag()
//    {
//        currentFlagData["flag_end_time"] = Time.time;

//        if (currentFlagData.ContainsKey("flag_start_time"))
//        {
//            float startTime = (float)currentFlagData["flag_start_time"];
//            currentFlagData["flag_duration"] = Time.time - startTime;
//        }

//        // Store flag data
//        flagResults.Add(new Dictionary<string, object>(currentFlagData));

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Completed flag {currentFlagData["flag_index"]}");

//        // Update the single trial with current flag data
//        // Don't end the trial - just update it with the latest flag info
//        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
//        {
//            try
//            {
//                // Store this flag's data in the trial with a unique prefix
//                string flagPrefix = $"flag_{flagQuizManager.currentDataFlagIndex}_";
//                foreach (var pair in currentFlagData)
//                {
//                    session.CurrentTrial.result[flagPrefix + pair.Key] = pair.Value;
//                }

//                // Also update the count of completed flags
//                session.CurrentTrial.result["flags_completed_so_far"] = flagResults.Count;

//                if (verboseLogging)
//                    Debug.Log($"[ExperimentController] Updated trial with flag {flagQuizManager.currentDataFlagIndex} data");
//            }
//            catch (System.Exception e)
//            {
//                Debug.LogWarning("UXF save warning: " + e.Message);
//            }
//        }
//    }

//    // Called when all flags are done
//    public void CompleteSession()
//    {
//        if (sessionCompleted)
//        {
//            if (verboseLogging)
//                Debug.Log("[ExperimentController] Session already completed");
//            return;
//        }

//        sessionCompleted = true;
//        sessionData["end_time"] = System.DateTime.Now.ToString();
//        sessionData["total_flags"] = flagResults.Count;

//        if (verboseLogging)
//            Debug.Log("[ExperimentController] Completing session");

//        // Save final session data to the single trial
//        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
//        {
//            try
//            {
//                // Add session-level data
//                foreach (var pair in sessionData)
//                {
//                    session.CurrentTrial.result["session_" + pair.Key] = pair.Value;
//                }

//                // Save all flags data as JSON for easy analysis
//                string flagsJson = JsonUtility.ToJson(new FlagResultsWrapper { flags = flagResults });
//                session.CurrentTrial.result["all_flags_data"] = flagsJson;

//                // Mark session as complete
//                session.CurrentTrial.result["session_complete"] = true;

//                // NOW we can end the trial since we're done with all flags
//                session.CurrentTrial.End();
//                session.End();

//                if (verboseLogging)
//                    Debug.Log("[ExperimentController] UXF session and trial ended successfully");
//            }
//            catch (System.Exception e)
//            {
//                Debug.LogWarning("UXF end warning: " + e.Message);
//            }
//        }
//    }

//    // Simple activation tracking
//    private float activationStartTime;
//    private int activationCount = 0;

//    public void RecordAgentActivationStart()
//    {
//        activationStartTime = Time.time;
//        activationCount++;
//        currentFlagData[$"activation_{activationCount}_start"] = activationStartTime;

//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] Recorded activation start #{activationCount}");
//    }

//    public void RecordAgentActivationEnd()
//    {
//        if (activationStartTime > 0)
//        {
//            float duration = Time.time - activationStartTime;
//            currentFlagData[$"activation_{activationCount}_duration"] = duration;

//            if (verboseLogging)
//                Debug.Log($"[ExperimentController] Recorded activation end #{activationCount}, duration: {duration:F2}s");
//        }
//    }

//    // Simple configuration method
//    private void ConfigureInteractionMethod(string method)
//    {
//        if (sttController == null)
//            sttController = FindObjectOfType<STT_OpenAI>();

//        if (sttController != null)
//        {
//            sttController.ToggleQuizMode(true);
//            Debug.Log($"[ExperimentController] Configured for {method}");
//        }
//    }

//    // Legacy methods to maintain compatibility
//    public void CompleteCurrentTrial()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] CompleteCurrentTrial called (will complete session)");

//        CompleteSession();
//    }

//    public void OnNextFlagButtonClicked()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] OnNextFlagButtonClicked called");

//        // Don't do anything special - the flag switching is handled by CompleteCurrentFlag
//    }

//    public void OnEnterFinalSummary()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] OnEnterFinalSummary called");
//    }

//    public void OnFinalInteractionButtonClicked(string nextSceneName)
//    {
//        if (verboseLogging)
//            Debug.Log($"[ExperimentController] OnFinalInteractionButtonClicked: {nextSceneName}");
//    }

//    // Wrapper class for JSON serialization
//    [System.Serializable]
//    public class FlagResultsWrapper
//    {
//        public List<Dictionary<string, object>> flags;
//    }

//    // Clean up on destroy
//    private void OnDestroy()
//    {
//        if (verboseLogging)
//            Debug.Log("[ExperimentController] OnDestroy called");
//    }
//}




//Newest 9:08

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
    public string interactionMethod = "Controller";

    [Header("Debug")]
    public bool verboseLogging = true;
    public bool useUXF = true;
    public bool safeModeEnabled = true;

    private bool experimentStarted = false;
    private bool sessionStarted = false;
    private bool sessionEnded = false;

    // Track current trial data
    private Dictionary<string, object> currentTrialData = new Dictionary<string, object>();
    private int currentTrialNumber = 0;
    private int totalFlagsInScene = 0;

    void Awake()
    {
        // Fix multiple EventSystems
        var eventSystems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystems.Length > 1)
        {
            for (int i = 1; i < eventSystems.Length; i++)
            {
                eventSystems[i].enabled = false;
            }
        }
    }

    void Start()
    {
        // Auto-assign components
        if (session == null)
            session = FindObjectOfType<Session>();

        if (flagQuizManager == null)
            flagQuizManager = FindObjectOfType<FlagQuizManager>();

        // Auto-detect interaction method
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
        }

        // Get participant ID
        if (ParticipantSessionConfig.instance != null)
        {
            participantId = ParticipantSessionConfig.instance.participantID;
        }

        // Get total number of flags for this scene
        if (flagQuizManager != null && flagQuizManager.dataFlagManager != null)
        {
            totalFlagsInScene = flagQuizManager.dataFlagManager.quizFlags.Count;
        }
    }

    public void StartExperiment()
    {
        if (experimentStarted) return;

        experimentStarted = true;

        if (useUXF && session != null)
        {
            try
            {
                if (!sessionStarted)
                {
                    // Create a block with the number of trials equal to number of flags
                    session.CreateBlock(totalFlagsInScene);

                    Dictionary<string, object> participantDetails = new Dictionary<string, object>
                    {
                        { "interaction_method", interactionMethod },
                        { "participant_id", participantId },
                        { "scene_name", SceneManager.GetActiveScene().name },
                        { "total_flags", totalFlagsInScene }
                    };

                    session.Begin("FlagQuiz_" + interactionMethod, participantId, 1, participantDetails);
                    sessionStarted = true;
                }

                // Start first trial
                StartFirstTrial();
            }
            catch (System.Exception e)
            {
                useUXF = false;
            }
        }

        // Configure STT
        ConfigureInteractionMethod(interactionMethod);
    }

    private void StartFirstTrial()
    {
        if (useUXF && session != null && session.hasInitialised)
        {
            currentTrialNumber = 1;

            // Begin first trial
            session.FirstTrial.Begin();

            // Set up trial info
            session.CurrentTrial.result["trial_number"] = currentTrialNumber;
            session.CurrentTrial.result["flag_index"] = flagQuizManager.currentDataFlagIndex;
            session.CurrentTrial.result["interaction_method"] = interactionMethod;
            session.CurrentTrial.result["flag_start_time"] = Time.time;

            if (flagQuizManager.dataFlagManager != null &&
                flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
            {
                session.CurrentTrial.result["flag_name"] =
                    flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
            }
        }
    }

    public void StartNextTrial()
    {
        if (useUXF && session != null && session.hasInitialised)
        {
            currentTrialNumber++;

            // Begin next trial
            session.BeginNextTrial();

            // Set up trial info
            session.CurrentTrial.result["trial_number"] = currentTrialNumber;
            session.CurrentTrial.result["flag_index"] = flagQuizManager.currentDataFlagIndex;
            session.CurrentTrial.result["interaction_method"] = interactionMethod;
            session.CurrentTrial.result["flag_start_time"] = Time.time;

            if (flagQuizManager.dataFlagManager != null &&
                flagQuizManager.currentDataFlagIndex < flagQuizManager.dataFlagManager.quizFlags.Count)
            {
                session.CurrentTrial.result["flag_name"] =
                    flagQuizManager.dataFlagManager.quizFlags[flagQuizManager.currentDataFlagIndex].flagName;
            }
        }
    }

    public void RecordCluePrompt(int clueNumber)
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            session.CurrentTrial.result[$"clue_{clueNumber}_prompt_time"] = Time.time;
        }
    }

    public void RecordClueResponse(int clueNumber, float responseTime)
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            session.CurrentTrial.result[$"clue_{clueNumber}_response_time"] = responseTime;

            if (session.CurrentTrial.result.ContainsKey($"clue_{clueNumber}_prompt_time"))
            {
                float promptTime = (float)session.CurrentTrial.result[$"clue_{clueNumber}_prompt_time"];
                session.CurrentTrial.result[$"clue_{clueNumber}_duration"] = responseTime - promptTime;
            }
        }
    }

    public void RecordAnswer(int selectedOption, bool isCorrect)
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            session.CurrentTrial.result["selected_option"] = selectedOption;
            session.CurrentTrial.result["correct_answer"] = isCorrect;
            session.CurrentTrial.result["answer_time"] = Time.time;
            session.CurrentTrial.result["flag_end_time"] = Time.time;

            // Calculate flag duration
            if (session.CurrentTrial.result.ContainsKey("flag_start_time"))
            {
                float startTime = (float)session.CurrentTrial.result["flag_start_time"];
                session.CurrentTrial.result["flag_duration"] = Time.time - startTime;
            }
        }
    }

    public void RecordTranscribedSpeech(string text, int clueNumber)
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            string key = $"clue_{clueNumber}_transcription";
            if (session.CurrentTrial.result.ContainsKey(key))
            {
                session.CurrentTrial.result[key] = session.CurrentTrial.result[key] + " | " + text;
            }
            else
            {
                session.CurrentTrial.result[key] = text;
            }
        }
    }

    public void RecordLLMResponse(string response, int clueNumber)
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            string key = $"clue_{clueNumber}_response";
            if (session.CurrentTrial.result.ContainsKey(key))
            {
                session.CurrentTrial.result[key] = session.CurrentTrial.result[key] + " | " + response;
            }
            else
            {
                session.CurrentTrial.result[key] = response;
            }
        }
    }

    // Complete current trial (called when clicking Next Flag)
    public void CompleteCurrentTrial()
    {
        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            try
            {
                // End current trial
                session.CurrentTrial.End();
            }
            catch (System.Exception e)
            {
                // Continue even if there's an error
            }
        }
    }

    // Called when all flags are done
    public void CompleteSession()
    {
        if (useUXF && session != null && session.hasInitialised && !sessionEnded)
        {
            try
            {
                // End the session
                session.End();
                sessionEnded = true;
            }
            catch (System.Exception e)
            {
                // Continue even if there's an error
            }
        }
    }

    // Called when experiment is completely finished
    public void EndExperiment()
    {
        if (useUXF && session != null && session.hasInitialised && !sessionEnded)
        {
            try
            {
                // Make sure current trial is ended
                if (session.CurrentTrial != null)
                {
                    session.CurrentTrial.End();
                }

                // End the session
                session.End();
                sessionEnded = true;
            }
            catch (System.Exception e)
            {
                // Continue even if there's an error
            }
        }
    }

    // Simple activation tracking
    private float activationStartTime;
    private int activationCount = 0;

    public void RecordAgentActivationStart()
    {
        activationStartTime = Time.time;
        activationCount++;

        if (useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            session.CurrentTrial.result[$"activation_{activationCount}_start"] = activationStartTime;
        }
    }

    public void RecordAgentActivationEnd()
    {
        if (activationStartTime > 0 && useUXF && session != null && session.hasInitialised && session.CurrentTrial != null)
        {
            float duration = Time.time - activationStartTime;
            session.CurrentTrial.result[$"activation_{activationCount}_duration"] = duration;
        }
    }

    private void ConfigureInteractionMethod(string method)
    {
        if (sttController == null)
            sttController = FindObjectOfType<STT_OpenAI>();

        if (sttController != null)
        {
            sttController.ToggleQuizMode(true);
        }
    }

    // Legacy methods to maintain compatibility
    public void OnNextFlagButtonClicked()
    {
        // This method is called but doesn't need to do anything special
    }

    public void OnEnterFinalSummary()
    {
        // This method is called but doesn't need to do anything special
    }

    public void OnFinalInteractionButtonClicked(string nextSceneName)
    {
        // This method is called but doesn't need to do anything special
    }

    private void OnDestroy()
    {
        // Clean up if needed
    }
}
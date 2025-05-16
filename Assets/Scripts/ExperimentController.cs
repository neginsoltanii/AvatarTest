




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
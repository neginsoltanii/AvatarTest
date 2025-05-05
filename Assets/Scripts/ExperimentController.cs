using System.Collections.Generic;
using UnityEngine;
using UXF; // Make sure to add this namespace

public class ExperimentController : MonoBehaviour
{
    public Session session;
    public FlagQuizManager flagQuizManager;
    public STT_Input_Controller sttController;

    [Header("Participant Info")]
    public string participantId = "001";

    [Header("Experiment Settings")]
    public string[] interactionMethods = { "ButtonPress", "EyeGaze", "WakeWord", "Silence" };
    public int currentMethodIndex = 0;

    void Start()
    {
        // Setup session events
        session.onTrialBegin.AddListener(OnUXFTrialBegin);
        session.onTrialEnd.AddListener(OnUXFTrialEnd);
        session.onBlockEnd.AddListener(OnUXFBlockEnd);
    }

    public void StartExperiment()
    {
        // Create participant details
        Dictionary<string, object> participantDetails = new Dictionary<string, object>
        {
            { "date", System.DateTime.Now.ToString("yyyy-MM-dd") }
        };

        // Create initial block
        session.CreateBlock(1); // 3 trials for 3 flags
        session.blocks[0].settings.SetValue("interactionMethod", interactionMethods[currentMethodIndex]);

        // Begin session
        session.Begin("FlagQuizExperiment", participantId, 1, participantDetails);

        // Configure the current interaction method
        ConfigureInteractionMethod(interactionMethods[currentMethodIndex]);

        // Begin first trial
        session.FirstTrial.Begin();
    }

    private void ConfigureInteractionMethod(string method)
    {
        // Configure your STT controller based on interaction method
        switch (method)
        {
            case "ButtonPress":
                // Configure for button press mode
                sttController.ToggleQuizMode(true); // Set to quiz mode
                break;
            case "EyeGaze":
                // Configure for eye gaze mode
                // You would need to implement this in your STT controller
                break;
            case "WakeWord":
                // Configure for wake word mode
                break;
            case "Silence":
                // Configure for silence detection mode
                break;
        }
    }

    public void OnUXFTrialBegin(Trial trial)
    {
        // Set up flag for this trial
        flagQuizManager.currentDataFlagIndex = trial.number - 1;
        flagQuizManager.currentClueIndex = 0; // Reset clue index for new flag

        // Need to make this method public in FlagQuizManager
        flagQuizManager.InitializePanels();

        // Reset clue tracking
        flagQuizManager.totalCluesProvided = 0;
    }

    public void OnUXFTrialEnd(Trial trial)
    {
        if (trial == session.CurrentBlock.lastTrial)
        {
            // This was the last trial in the block
            Debug.Log("End of block reached");
        }
        else
        {
            // Move to next trial
            session.NextTrial.Begin();
        }
    }

    public void OnUXFBlockEnd(Block block)
    {
        currentMethodIndex++;

        if (currentMethodIndex < interactionMethods.Length)
        {
            // Create a new block for the next interaction method
            var newBlock = session.CreateBlock(1);
            newBlock.settings.SetValue("interactionMethod", interactionMethods[currentMethodIndex]);

            // Configure the new interaction method
            ConfigureInteractionMethod(interactionMethods[currentMethodIndex]);

            // Begin the first trial of the new block
            newBlock.trials[0].Begin();
        }
        else
        {
            // End of experiment
            Debug.Log("Experiment completed!");
            session.End();
        }
    }

    // Add methods to record data
    public void RecordCluePrompt(int clueNumber)
    {
        session.CurrentTrial.result["prompt_time_" + clueNumber] = Time.time;
    }

    public void RecordClueResponse(int clueNumber, float responseTime)
    {
        session.CurrentTrial.result["response_time_" + clueNumber] = responseTime;

        // Calculate response duration if we have the prompt time
        if (session.CurrentTrial.result.ContainsKey("prompt_time_" + clueNumber))
        {
            float promptTime = (float)session.CurrentTrial.result["prompt_time_" + clueNumber];
            session.CurrentTrial.result["response_duration_" + clueNumber] = responseTime - promptTime;
        }
    }

    public void RecordAnswer(int selectedOption, bool isCorrect)
    {
        // Record the response data
        session.CurrentTrial.result["selected_option"] = selectedOption;
        session.CurrentTrial.result["correct_answer"] = isCorrect;

        // Don't end the trial here - wait for user to continue to next flag
    }

    // Call this when the "Next Flag" button is pressed
    public void CompleteCurrentTrial()
    {
        session.CurrentTrial.End();
    }
}
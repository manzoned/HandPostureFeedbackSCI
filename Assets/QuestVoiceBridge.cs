using Meta.WitAi;
using Meta.WitAi.Json;
using Oculus.Voice;
using UnityEngine;
using System.Collections;
using UnityEngine.Android;

public class QuestVoiceBridge : MonoBehaviour
{
    [Header("Voice Component")]
    [SerializeField] private AppVoiceExperience voiceExperience;

    [Header("Clinical Controllers")]
    [SerializeField] private PostureController postureController;
    [SerializeField] private TrialNumberController trialNumberController;
    [SerializeField] private HandTracking1 handTracking;
    [SerializeField] private PalmPos palmPos;
    [SerializeField] private FeedbackScreen feedbackScreen;
    [SerializeField] private TargetPosturePanel targetPosturePanel;

    [Header("Target Grasp Controllers")]
   
    [SerializeField] private LargeDiameter largeDiameter;
    [SerializeField] private Lateral lateral;
    [SerializeField] private TipPinch tipPinch;
    [Header("Target Hand Rigs")]
    [SerializeField] private LargeDiameterRig largeDiameterRig;
    [SerializeField] private TipPinchRig tipPinchRig;
    [SerializeField] private LateralRig lateralRig;

    [Header("Scoring Engine")]
    [SerializeField] private ErrorScoreScript_v2 errorScoreScript;
    [Header("Posture Registration")]
    [SerializeField] private RegLateral regLateral;
    [SerializeField] private RegLargeDiameter regLargeDiameter;
    [SerializeField] private RegTipPinch regTipPinch;
    [SerializeField] private NewPositions newPositions;
    [SerializeField] private RegTherapistJoints regTherapistJoints;
    [SerializeField] private ActualRig actualRig;

    [Header("Hands-Free Voice")]
    [SerializeField] private bool autoStartVoice = true;
    [SerializeField] private float startupDelay = 3f;

    private Coroutine startupRoutine;
    private Coroutine restartRoutine;
  


    private void OnEnable()
    {
        if (voiceExperience != null && voiceExperience.VoiceEvents != null)
        {
            voiceExperience.VoiceEvents.OnResponse.AddListener(OnWitResponse);
            voiceExperience.VoiceEvents.OnPartialTranscription.AddListener(OnTranscription);
            voiceExperience.VoiceEvents.OnFullTranscription.AddListener(OnTranscription);
        }

        if (autoStartVoice)
        {
            startupRoutine = StartCoroutine(StartVoiceWhenReady());
        }
        voiceExperience.VoiceEvents.OnStoppedListening.AddListener(OnVoiceStopped);
    }

    private IEnumerator StartVoiceWhenReady()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
    if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
    {
        Debug.Log("[VoiceBridge] Requesting microphone permission.");

        Permission.RequestUserPermission(Permission.Microphone);

        float timeout = 30f;

        while (!Permission.HasUserAuthorizedPermission(Permission.Microphone)
               && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Debug.LogWarning(
                "[VoiceBridge] Microphone permission not granted."
            );
            yield break;
        }
    }
#endif

        yield return new WaitForSecondsRealtime(startupDelay);

        if (voiceExperience != null && !voiceExperience.Active)
        {
            Debug.Log("[VoiceBridge] Starting hands-free listening.");
            ActivateListening();
        }
    }
    private IEnumerator RestartListeningAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1.0f);

        while (voiceExperience != null && voiceExperience.Active)
        {
            yield return null;
        }

        if (autoStartVoice && isActiveAndEnabled && voiceExperience != null)
        {
            Debug.Log("[VoiceBridge] Restarting hands-free listening.");
            ActivateListening();
        }

        restartRoutine = null;
    }


    private void OnDisable()
    {
        if (voiceExperience != null && voiceExperience.VoiceEvents != null)
        {
            voiceExperience.VoiceEvents.OnResponse.RemoveListener(OnWitResponse);
            voiceExperience.VoiceEvents.OnPartialTranscription.RemoveListener(OnTranscription);
            voiceExperience.VoiceEvents.OnFullTranscription.RemoveListener(OnTranscription);
        }
        if (startupRoutine != null)
        {
            StopCoroutine(startupRoutine);
            startupRoutine = null;
        }
        voiceExperience.VoiceEvents.OnStoppedListening.RemoveListener(OnVoiceStopped);
        if (restartRoutine != null)
        {
            StopCoroutine(restartRoutine);
            restartRoutine = null;
        }
    }
    private void OnVoiceStopped()
    {
        Debug.Log("[VoiceBridge] Voice listening stopped.");

        if (autoStartVoice && restartRoutine == null)
        {
            restartRoutine = StartCoroutine(RestartListeningAfterDelay());
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            Debug.Log("[VoiceBridge] V KEY DETECTED!");

            if (voiceExperience == null)
            {
                Debug.LogError("[VoiceBridge] AppVoiceExperience is NULL!");
                return;
            }

            Debug.Log($"[VoiceBridge] Voice Active: {voiceExperience.Active}");

            ActivateListening();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("[VoiceBridge] T KEY DETECTED!");
            TestWitText("left hand");
        }
    }

    public void ActivateListening()
    {
        if (voiceExperience == null)
        {
            Debug.LogError("[VoiceBridge] AppVoiceExperience is NULL!");
            return;
        }

        if (voiceExperience.Active)
        {
            Debug.LogWarning(
                "[VoiceBridge] Previous voice session active. Deactivating..."
            );

            voiceExperience.Deactivate();
        }

        Debug.Log("[VoiceBridge] Requesting new voice session...");
        voiceExperience.Activate();

        Debug.Log("[VoiceBridge] Activate() requested.");
    }

    public void OnTranscription(string transcription)
    {
        string cleanText = transcription.Trim().ToLower();

        Debug.Log($"[VoiceBridge Live Transcription]: {cleanText}");

    }
    public void TestWitText(string text)
    {
        // Simulate a direct text request to Wit.ai
        if (voiceExperience != null)
        {
            voiceExperience.Activate(text);
            Debug.Log($"[VoiceBridge] Sent manual text query to Wit.ai: {text}");
        }
    }


    // --- Intent Router ---
    public void OnWitResponse(WitResponseNode response)
    {
        if (response == null) return;
        Debug.Log("[VoiceBridge] FINAL WIT RESPONSE: " + response.ToString());
        Debug.Log("[VoiceBridge] INTENTS: " + response["intents"]?.ToString());

        string intentName = "";

        // 1. Check if intent is present
        if (response["intents"] != null && response["intents"].Count > 0)
        {
            intentName = response["intents"][0]["name"].Value;
        }

        // 2. Fallback: If Wit.ai returned empty intents but extracted hand_side entity
        if (string.IsNullOrEmpty(intentName) && response["entities"]?["hand_side:hand_side"] != null)
        {
            intentName = "action_hand_select";
        }

        if (intentName == "action_hand_select")
        {
            // Extract hand entity value ("left" or "right")
            string handValue = response["entities"]?["hand_side:hand_side"]?[0]?["value"]?.Value?.ToLower();

            if (handValue == "left" || handValue == "2")
            {
                Debug.Log("[VoiceBridge] Selected Hand: LEFT");
                if (handTracking != null) handTracking.HandUsed = 2; // 2 = Left Hand
            }
            else if (handValue == "right" || handValue == "1")
            {
                Debug.Log("[VoiceBridge] Selected Hand: RIGHT");
                if (handTracking != null) handTracking.HandUsed = 1; // 1 = Right Hand
            }
        }
        Debug.Log($"[VoiceBridge] Processing Intent: {intentName}");
        // Fallback for calibration when Wit.ai transcribes correctly
        // but returns an empty intents array.
        if (string.IsNullOrEmpty(intentName))
        {
            string recognizedText =
                response["text"]?.Value?.Trim().ToLowerInvariant();

            switch (recognizedText)
            {
                case "calibrate":
                case "calibration":
                case "calibrate hand":
                case "calibrate system":
                case "start calibration":
                case "begin calibration":
                case "please calibrate":
                case "do calibration":
                case "align hand":
                    intentName = "action_calibrate";
                    Debug.Log(
                        "[VoiceBridge] Calibration recognized using text fallback."
                    );
                    break;
            }
        }
        if (string.IsNullOrEmpty(intentName))
        {
            string text = response["text"]?.Value?
                .Trim()
                .ToLowerInvariant() ?? "";

            switch (text)
            {
                case "block":
                case "marble":
                case "credit card":
                case "card":
                    intentName = "select_target_object";
                    break;

                case "ready":
                case "set":
                case "finished":
                case "complete":
                    intentName = "action_ready";
                    break;

                case "score":
                case "performance":
                    intentName = "action_score";
                    break;

                case "reset":
                case "next trial":
                case "new trial":
                    intentName = "action_reset";
                    break;

                case "redo":
                case "try again":
                case "repeat trial":
                    intentName = "action_redo";
                    break;

                case "home":
                case "main menu":
                case "go home":
                    intentName = "action_home";
                    break;
            }

            if (!string.IsNullOrEmpty(intentName))
            {
                Debug.Log("[VoiceBridge] Text fallback: " + intentName);
            }
        }

        if (intentName == "out_of_scope" || intentName == "wit$out_of_scope")
        {
            Debug.LogWarning("[VoiceBridge] Command classified as Out of Scope by Wit.ai.");
            return;
        }

        switch (intentName)
        {
            case "action_hand_select":
                OnHandSelected(response);
                break;
            case "select_target_object":
                OnObjectSelected(response);
                break;
            case "action_ready":
                OnReadyCommand();
                break;
            case "action_home":
                OnHomeCommand();
                break;
            case "action_score":
                OnScoreCommand();
                break;
            case "action_redo":
                OnRedoCommand();
                break;
            case "action_calibrate":
                OnCalibrateCommand();
                break;
            case "action_reset":
                OnResetCommand();
                break;
        }
       // ActivateListening();
    }

    public void OnHandSelected(WitResponseNode response)
    {
        if (response["entities"] == null) return;

        var handEntity = response["entities"]["hand_side:hand_side"];
        if (handEntity != null && handEntity.Count > 0)
        {
            string hand = handEntity[0]["value"].Value.ToLower();
            Debug.Log($"[VoiceBridge] Selected Hand: {hand}");

            if (handTracking != null)
            {
                if (hand.Contains("right")) handTracking.SelectRightHand();
                else if (hand.Contains("left")) handTracking.SelectLeftHand();
            }
        }
    }

    public void OnObjectSelected(WitResponseNode response)
    {
        string obj = response["text"]?.Value?.Trim().ToLowerInvariant();

        if (handTracking == null || handTracking.initialCal != 1)
        {
            Debug.LogWarning(
                "[VoiceBridge] Complete hand calibration before selecting a target."
            );
            return;
        }

        switch (obj)
        {
            case "block":
                if (largeDiameter != null)
                {
                    Debug.Log("[VoiceBridge] Activating Block target");
                    largeDiameter.Appear();
                    if (largeDiameterRig != null)
                    {
                        largeDiameterRig.Appear();

                        Debug.Log(
                            "[QuestVoiceBridge] Block rig state: " +
                            largeDiameterRig.GraspState +
                            ", Active: " +
                            largeDiameterRig.gameObject.activeInHierarchy
                        );
                    }
                    else
                    {
                        Debug.LogWarning(
                            "[QuestVoiceBridge] LargeDiameterRig not assigned."
                        );
                    }
                }

                else
                {
                    Debug.LogError("[VoiceBridge] LargeDiameter reference missing!");
                }
                break;

            case "credit card":
            case "card":
                if (lateral != null)
                {
                    Debug.Log("[VoiceBridge] Activating Credit Card target");
                    lateral.Appear();
                    if (lateralRig != null)
                    {
                        lateralRig.Appear();

                        Debug.Log("[QuestVoiceBridge] Credit Card rig state: "
                            + lateralRig.GraspState
                            + ", Active: "
                            + lateralRig.gameObject.activeInHierarchy);
                    }
                    else
                    {
                        Debug.LogWarning("[QuestVoiceBridge] LateralRig reference missing.");
                    }
                }
                else
                {
                    Debug.LogError("[VoiceBridge] Lateral reference missing!");
                }
                break;

            case "marble":
                if (tipPinch != null)
                {
                    Debug.Log("[VoiceBridge] Activating Marble target");
                    tipPinch.Appear();
                    if (tipPinchRig != null)
                    {
                        tipPinchRig.Appear();

                        Debug.Log("[QuestVoiceBridge] Marble rig state: "
                            + tipPinchRig.GraspState
                            + ", Active: "
                            + tipPinchRig.gameObject.activeInHierarchy);
                    }
                    else
                    {
                        Debug.LogWarning("[QuestVoiceBridge] TipPinchRig reference missing.");
                    }
                }
                else
                {
                    Debug.LogError("[VoiceBridge] TipPinch reference missing!");
                }
                break;

            default:
                Debug.LogWarning("[VoiceBridge] Unknown target object: " + obj);
                break;
        }
    }

    public void OnCalibrateCommand()
    {
        Debug.Log("[VoiceBridge] Calibrate Command Received");
        if (handTracking != null)
        {
            handTracking.Calibrate(); // Computes the wrist/knuckle distance and triggers Step 2 off / Step 3 on
        }
        else
        {
            Debug.LogWarning("[VoiceBridge] handTracking reference is missing on QuestVoiceBridge!");
        }
    }

    public void OnReadyCommand()
    {
        Debug.Log("[VoiceBridge] Ready Command Received");

        if (palmPos == null)
        {
            Debug.LogError("[VoiceBridge] PalmPos reference is missing!");
            return;
        }

        if (handTracking == null || handTracking.initialCal != 1)
        {
            Debug.LogWarning("[VoiceBridge] Calibration is not complete.");
            return;
        }

        palmPos.Set();
        if (errorScoreScript != null)
        {
            errorScoreScript.Set();
            errorScoreScript.TargetLabeling();

            Debug.Log("[QuestVoiceBridge] Scoring position set: "
                + errorScoreScript.positionset);

            Debug.Log("[QuestVoiceBridge] Target index tip: "
                + errorScoreScript.TargetIndexTipPos);
        }
        else
        {
            Debug.LogError("[QuestVoiceBridge] ErrorScoreScript reference missing.");
        }

        Debug.Log("[VoiceBridge] Set Posture requested.");
    }

    public void OnScoreCommand()
    {
        Debug.Log("[VoiceBridge] Score Command Received");

        if (palmPos == null || palmPos.NewPositionSet != 1)
        {
            Debug.LogWarning("[VoiceBridge] Posture not captured.");
            return;
        }

        if (regLateral == null ||
            regLargeDiameter == null ||
            regTipPinch == null ||
            errorScoreScript == null ||
            newPositions == null ||
            regTherapistJoints == null ||
            actualRig == null)
        {
            Debug.LogError("[VoiceBridge] Missing Score references.");
            return;
        }

        if (errorScoreScript.positionset != 1)
        {
            Debug.LogWarning("[VoiceBridge] Scoring not initialized.");
            return;
        }

        // Original HoloLens Score callback sequence
        regLateral.Align();
        regLargeDiameter.Align();
        regTipPinch.Align();

        errorScoreScript.AngleDifferences();

        newPositions.Align();
        regTherapistJoints.Align();
        actualRig.Appear();

        Debug.Log("[VoiceBridge] Calculated score: "
            + errorScoreScript.OverallScore100);

        Debug.Log("[VoiceBridge] Mean angular error: "
            + errorScoreScript.MeanAngleDiff);

        Debug.Log("[VoiceBridge] Actual rig state: "
            + actualRig.GraspState);

        Debug.Log("[VoiceBridge] Alignment started: "
            + palmPos.StartAlign);
    }

    public void OnHomeCommand()
    {
        Debug.Log("[VoiceBridge] Home Command Received"); //to be worked on

        if (feedbackScreen == null || trialNumberController == null)
        {
            Debug.LogError(
                "[VoiceBridge] Missing FeedbackScreen or TrialNumberController reference."
            );
            return;
        }

        // Close the feedback screen and restore its state.
        if (feedbackScreen.ScreenIsOn == 1)
        {
            feedbackScreen.ResetScreen();
        }

        // TODO: Connect to the original application's
        // home-screen navigation and session reset logic.

       // Debug.Log("[VoiceBridge] Trial reset completed.");
    }
    public void OnResetCommand()
    {
        Debug.Log("[VoiceBridge] Reset Command Received");

        if (feedbackScreen == null ||
            trialNumberController == null ||
            targetPosturePanel == null)
        {
            Debug.LogError("[VoiceBridge] Missing Reset controller reference.");
            return;
        }

        // Close the feedback screen.
        if (feedbackScreen.ScreenIsOn == 1)
        {
            feedbackScreen.ResetScreen();
        }

        // Clear the previous trial.
        trialNumberController.redoTrial();

        // Hide the old target posture screen.
        targetPosturePanel.ScreenOff();

        Debug.Log("[VoiceBridge] Reset completed. Choose another object.");
    }
    public void OnRedoCommand()
    {
        Debug.Log("[VoiceBridge] Redo Command Received");

        if (feedbackScreen == null || trialNumberController == null)
        {
            Debug.LogError("[VoiceBridge] Missing controller reference.");
            return;
        }

        if (feedbackScreen.ScreenIsOn == 1)
        {
            feedbackScreen.ResetScreen();
        }

        trialNumberController.redoTrial();

        Debug.Log("[VoiceBridge] Redo completed.");
    }
}
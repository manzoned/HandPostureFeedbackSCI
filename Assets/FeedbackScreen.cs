using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FeedbackScreen : MonoBehaviour
{
    public FeedbackScreen feedbackScreen;
    public MainCamera MainCamera;
    public FeedbackTest FeedbackTest;
    public HandTracking1 HandTracking;
    public RegTipPinch RegTipPinch;
    public RegTipPinchHolder RegTipPinchHolder;
    public TipPinch TipPinch;
    public RegLateral RegLateral;
    public RegLateralHolder RegLateralHolder;
    public Lateral Lateral;
    public RegLargeDiameter RegLargeDiameter;
    public RegLargeDiameterHolder RegLargeDiameterHolder;
    public LargeDiameter LargeDiameter;
    public NewPositions NewPositions;
    public NewPositionsHolder NewPositionsHolder;
    public ActualRig ActualRig;
    public TipPinchRig TipPinchRig;
    public LateralRig LateralRig;
    public LargeDiameterRig LargeDiameterRig;
    public Vector3 localPosActualRig;
    public Vector3 localPosTargetRig;
    public Vector3 localPosActualSkeleton;
    public Vector3 localPosTargetSkeleton;
    public Vector3 localScaleRig;
    public Quaternion localRotActualRig;
    public Quaternion localRotTargetRig;
    public Quaternion localRotActualSkeleton;
    public Quaternion localRotTargetSkeleton;
    public int ScreenIsOn;
    public int screenTime;

    public void ScreenOn()
    {
        gameObject.SetActive(true);
        ScreenIsOn = 1;
        //AttachtoScreen();
        FeedbackTest.gameObject.SetActive(false);
    }
    
    public void AttachtoScreen()
    {
        // attach everything to the screen
        ActualRig.transform.parent = feedbackScreen.transform;
        NewPositions.transform.parent = feedbackScreen.transform;
        if(TipPinch.GraspState == 1)
        {
            TipPinchRig.transform.parent = feedbackScreen.transform;
            RegTipPinch.transform.parent = feedbackScreen.transform;
            TipPinch.gameObject.SetActive(false);
        }
        if(Lateral.GraspState == 1)
        {
            LateralRig.transform.parent = feedbackScreen.transform;
            RegLateral.transform.parent = feedbackScreen.transform;
            Lateral.gameObject.SetActive(false);
        }
        if(LargeDiameter.GraspState == 1)
        {
            LargeDiameterRig.transform.parent = feedbackScreen.transform;
            RegLargeDiameter.transform.parent = feedbackScreen.transform;
            LargeDiameter.gameObject.SetActive(false);  
        }
        
        // set positions for everything on the screen space - might be different for every posture - might need to adjust rotations as well or reset them better

        if (HandTracking.HandUsed == 1)
        {
            localScaleRig = new Vector3(0.6f, 0.6f, 0.6f);
        }

        if(HandTracking.HandUsed == 2)
        {

            localScaleRig = new Vector3(-0.6f, 0.6f, 0.6f);

            localPosActualRig = new Vector3(-0.13f, -0.08f, 0.07f);
            localPosTargetRig = new Vector3(-0.04f, -0.08f, 0.07f);
            localPosActualSkeleton = new Vector3(0.13f, -0.02f, -0.25f);
            localPosTargetSkeleton = new Vector3(0.13f, -0.02f, -0.25f);

            
            

            // set the positions 

            if (TipPinch.GraspState == 1)
            {
                localRotActualRig.eulerAngles = new Vector3(11.2f, -180f, -48.9f);
                localRotTargetSkeleton = RegTipPinch.transform.rotation;
                localRotTargetRig.eulerAngles = new Vector3(-191.2f, -360f, -48.9f);
                RegTipPinch.transform.SetLocalPositionAndRotation(localPosTargetSkeleton, localRotTargetSkeleton);
                TipPinchRig.transform.SetLocalPositionAndRotation(localPosTargetRig, localRotTargetRig);
                TipPinchRig.transform.localScale = localScaleRig;
            }
            if (Lateral.GraspState == 1)
            {
                localRotActualRig.eulerAngles = new Vector3(11.2f, -180f, -48.9f);

                localRotTargetSkeleton = RegLateral.transform.rotation;
                localRotTargetRig = LateralRig.transform.rotation;
                RegLateral.transform.SetLocalPositionAndRotation(localPosTargetSkeleton, localRotTargetSkeleton);
                LateralRig.transform.SetLocalPositionAndRotation(localPosTargetRig, localRotTargetRig);
                LateralRig.transform.localScale = localScaleRig;
            }
            if (LargeDiameter.GraspState == 1)
            {
                localRotActualRig.eulerAngles = new Vector3(11.2f, -180f, -48.9f);

                localRotTargetSkeleton = RegLargeDiameter.transform.rotation;
                localRotTargetRig = LargeDiameterRig.transform.rotation;
                RegLargeDiameter.transform.SetLocalPositionAndRotation(localPosTargetSkeleton, localRotTargetSkeleton);
                LargeDiameterRig.transform.SetLocalPositionAndRotation(localPosTargetRig, localRotTargetRig);
                LargeDiameterRig.transform.localScale = localScaleRig;
            }

            localRotActualSkeleton = NewPositions.transform.rotation;
            NewPositions.transform.SetLocalPositionAndRotation(localPosActualSkeleton, localRotActualSkeleton);
            ActualRig.transform.SetLocalPositionAndRotation(localPosActualRig, localRotActualRig);
            ActualRig.transform.localScale = localScaleRig;
        }


    }

    public void ResetScreen()
    {
        gameObject.SetActive(false);
        ScreenIsOn = 0;
        screenTime = 0;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(ScreenIsOn == 1)
        {
            screenTime++;
        }
        if(screenTime == 5)
        {
            AttachtoScreen();
        }
        
    }
}

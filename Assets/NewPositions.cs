using Microsoft.MixedReality.Toolkit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewPositions : MonoBehaviour
{
    public NewPositions newPositions;
    public MainCamera MainCamera;
    public NewPositionsHolder NewPositionsHolder;
    public int newParented;
    public Vector3 localPos;
    public Quaternion localRot;
/*    public void Disappear()
    {
        gameObject.SetActive(false);
        
    }

    public void Set()
    {
        gameObject.SetActive(true);
    }*/

    public void Align()
    {
        newPositions.transform.parent = MainCamera.transform;
        newParented = 1;
    }

    public void Disappear()
    {
        newPositions.transform.parent = NewPositionsHolder.transform;
        transform.SetLocalPositionAndRotation(localPos, localRot);
        newParented = 0;
        

    }
    // Start is called before the first frame update
    void Start()
    {
        localPos = new Vector3(0f, 0f, 0f);
        localRot = new Quaternion(0f, 0f, 0f, 0);
        localRot.eulerAngles = new Vector3(0f, 0f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

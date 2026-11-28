using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class RequestMicPermission : MonoBehaviour // Must match RequestMicPermission.cs exactly
{
    void Awake()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
        }
#endif
    }
}
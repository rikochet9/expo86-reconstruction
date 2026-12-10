using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CalibrationPlayCheck
{
    const string Pending = "Expo86.CalibrationPlayCheck";

    static CalibrationPlayCheck()
    {
        if (SessionState.GetBool(Pending, false))
            EditorApplication.update += CheckWhenPlaying;
    }

    static void CheckWhenPlaying()
    {
        if (!EditorApplication.isPlaying || !Application.isPlaying) return;
        EditorApplication.update -= CheckWhenPlaying;
        Check();
    }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Calibration.unity");
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    static void Check()
    {
        SessionState.EraseBool(Pending);
        try
        {
            var player = UnityEngine.Object.FindAnyObjectByType<ExpoFirstPersonController>();
            Physics.SyncTransforms();
            var body = player.GetComponent<CharacterController>();
            for (int i = 0; i < 600 && player.transform.position.z < 9.95f; i++)
                player.Walk(Vector3.forward, 1f / 60);
            Vector3 corner = player.transform.position;
            if (Mathf.Abs(corner.z - 10) > 0.1f || Mathf.Abs(corner.y - 1) > 0.2f)
                throw new Exception("Route traversal failed at " + corner);
            for (int i = 0; i < 240; i++) player.Walk(Vector3.right, 1f / 60);
            Vector3 stop = player.transform.position;
            float blockFace = GameObject.Find("Calibration features/block").GetComponent<Collider>().bounds.min.x;
            if (Mathf.Abs(stop.x + body.radius - blockFace) > body.skinWidth + .02f || !body.isGrounded)
                throw new Exception("Block collision failed at " + stop);
            Debug.Log("Play Mode verified route end " + corner + " and block contact " + stop);
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }
}


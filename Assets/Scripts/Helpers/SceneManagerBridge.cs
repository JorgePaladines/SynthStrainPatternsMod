using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Adapter
/// This class serves as an adapter to allow UnityEvents in the Inspector to call methods on the SceneManager singleton.
/// Since UnityEvents cannot directly reference static methods or singletons, this "bridge" component provides instance methods that simply call the corresponding methods on the SceneManager singleton instance.
/// 
/// Though this Adapter doesn't contain the target object, it still acts as if it contained the wrapped object and used its methods accordingly.
/// </summary>
public class SceneManagerBridge : MonoBehaviour
{
    public void LoadSceneByName(string sceneName)
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.LoadSceneByName(sceneName);
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.LoadSceneByIndex(sceneIndex);
    }

    public void ResetCurrentScene()
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.ResetCurrentScene();
    }

    public void RespawnAtCheckpoint()
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.RespawnAtCheckpoint();
    }

    public void ClearCheckpoint()
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.ClearCheckpoint();
    }

    public void SetCheckpoint(Transform checkpointTransform)
    {
        if (SceneManager.Instance != null && checkpointTransform != null)
            SceneManager.Instance.SetCheckpoint(checkpointTransform.position);
    }

    public void SetCameraNoFollowNextScene()
    {
        if (SceneManager.Instance != null)
            SceneManager.Instance.SetCameraNoFollowNextScene();
    }
}
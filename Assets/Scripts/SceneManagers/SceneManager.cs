using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
using Unity.Cinemachine;
using UnityEngine.Events;

/// <summary>
/// DESIGN PATTERN: Singleton
/// This class uses a singleton pattern to make it easier for any scene to access scene management functionality without needing to reference specific objects.
/// It manages scene transitions with fade effects, handles player spawning at checkpoints, and allows for registering
/// callbacks to be executed before a scene is loaded.
/// </summary>
public class SceneManager : MonoBehaviour
{
    private static SceneManager instance;
    public static SceneManager Instance => instance;

    [Header("Fade Settings")]
    private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private Color fadeColor = Color.black;

    [Header("Player Spawn")]
    private Vector3 lastCheckpointPosition;
    private bool hasCheckpoint = false;
    private bool isTransitioning = false;
    [SerializeField] private bool startSceneNoFollowCamera = false;

    // Store reference to current callbacks to clean up properly
    private UnityEvent currentCallbacks = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFadeCanvas();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Fade in when the game starts
        StartCoroutine(FadeIn());
        StartCoroutine(CallEventsBeforeSceneLoad());
    }

    private void OnDestroy()
    {
        // Clean up callbacks when destroyed
        if (currentCallbacks != null)
        {
            currentCallbacks.RemoveAllListeners();
            currentCallbacks = null;
        }
    }

    /// <summary>
    /// Calls any events registered for the scene before loading
    /// </summary>
    private IEnumerator CallEventsBeforeSceneLoad()
    {
        EventsForScene eventsForScene = FindFirstObjectByType<EventsForScene>();
        if (eventsForScene != null)
        {
            if (eventsForScene.eventsCallDelay > 0f) yield return new WaitForSeconds(eventsForScene.eventsCallDelay);
            eventsForScene.eventsForScene?.Invoke();
        }
    }

    /// <summary>
    /// Creates a canvas with fade image if not provided
    /// </summary>
    private void InitializeFadeCanvas()
    {
        if (fadeImage != null) return;

        // Create canvas
        GameObject canvasObj = new GameObject("FadeCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; // Ensure it's on top
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create fade image
        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform, false);
        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = fadeColor;

        // Make it fullscreen
        RectTransform rect = fadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        // Start transparent
        Color color = fadeImage.color;
        color.a = 0;
        fadeImage.color = color;

        DontDestroyOnLoad(canvasObj);
    }

    /// <summary>
    /// Loads a scene by name with fade transition
    /// </summary>
    /// <param name="sceneName">The name of the scene to load</param>
    /// <param name="callbacks">Optional callbacks to execute before fade in</param>
    public void LoadScene(string sceneName, UnityEvent callbacks = null)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadSceneCoroutine(sceneName, callbacks));
    }

    /// <summary>
    /// Loads a scene by build index with fade transition
    /// </summary>
    /// <param name="sceneIndex">The build index of the scene to load</param>
    /// <param name="callbacks">Optional callbacks to execute before fade in</param>
    public void LoadScene(int sceneIndex, UnityEvent callbacks = null)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadSceneCoroutine(sceneIndex, callbacks));
    }

    /// <summary>
    /// Loads a scene by name - Unity Event compatible version (no callbacks)
    /// </summary>
    /// <param name="sceneName">The name of the scene to load</param>
    public void LoadSceneByName(string sceneName)
    {
        LoadScene(sceneName, null);
    }

    /// <summary>
    /// Loads a scene by build index - Unity Event compatible version (no callbacks)
    /// </summary>
    /// <param name="sceneIndex">The build index of the scene to load</param>
    public void LoadSceneByIndex(int sceneIndex)
    {
        LoadScene(sceneIndex, null);
    }

    /// <summary>
    /// Reloads the current scene with fade transition
    /// </summary>
    public void ResetCurrentScene(UnityEvent callbacks = null)
    {
        if (isTransitioning) return;
        hasCheckpoint = false; // Clear checkpoint when manually resetting
        StartCoroutine(LoadSceneCoroutine(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex, callbacks));
    }

    /// <summary>
    /// Reloads the current scene and spawns player at last checkpoint
    /// </summary>
    public void RespawnAtCheckpoint(UnityEvent callbacks = null)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadSceneCoroutine(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex, callbacks));
    }

    /// <summary>
    /// Sets the checkpoint position for respawning
    /// </summary>
    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpointPosition = position;
        hasCheckpoint = true;
    }

    /// <summary>
    /// Coroutine to load scene with fade transition
    /// </summary>
    private IEnumerator LoadSceneCoroutine(string sceneName, UnityEvent callbacks = null)
    {
        isTransitioning = true;

        // Fade out
        yield return StartCoroutine(FadeOut());

        // Load scene
        AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        // Wait for scene to load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Execute all callbacks before fade in
        ExecuteSceneLoadCallbacks(callbacks);
        yield return CallEventsBeforeSceneLoad();

        // Handle player spawn after scene loads
        yield return new WaitForEndOfFrame();
        yield return HandlePlayerSpawn();

        // Clean up callbacks after execution
        CleanupCallbacks();

        // Fade in
        yield return StartCoroutine(FadeIn());

        isTransitioning = false;
    }

    /// <summary>
    /// Coroutine to load scene by index with fade transition
    /// </summary>
    private IEnumerator LoadSceneCoroutine(int sceneIndex, UnityEvent callbacks = null)
    {
        isTransitioning = true;

        // Fade out
        yield return StartCoroutine(FadeOut());

        // Load scene
        AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneIndex);

        // Wait for scene to load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Execute all callbacks before fade in
        ExecuteSceneLoadCallbacks(callbacks);
        yield return CallEventsBeforeSceneLoad();

        // Handle player spawn after scene loads
        yield return new WaitForEndOfFrame();
        yield return HandlePlayerSpawn();

        // Clean up callbacks after execution
        CleanupCallbacks();

        // Fade in
        yield return StartCoroutine(FadeIn());

        isTransitioning = false;
    }

    /// <summary>
    /// Handles player spawn at checkpoint or first checkpoint in scene
    /// </summary>
    private IEnumerator HandlePlayerSpawn()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) yield break;

        CinemachineVirtualCameraBase vcam = FindFirstObjectByType<CinemachineVirtualCameraBase>();

        if (hasCheckpoint)
        {
            // Spawn at last checkpoint
            Vector3 oldPosition = player.transform.position;
            player.transform.position = lastCheckpointPosition;

            if (startSceneNoFollowCamera)
            {
                startSceneNoFollowCamera = false;
            }
            else if (vcam != null)
            {
                vcam.Follow = player.transform; // Reassign follow target
                vcam.OnTargetObjectWarped(player.transform, lastCheckpointPosition - oldPosition); // Notify camera of position change
            }
        }
        else
        {
            // Try to find first checkpoint in scene
            Checkpoint[] checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
            if (checkpoints.Length > 0)
            {
                // Find initial checkpoint
                foreach (Checkpoint cp in checkpoints)
                {
                    if (cp.IsInitialCheckpoint)
                    {
                        Vector3 oldPosition = player.transform.position;
                        player.transform.position = cp.transform.position;

                        if (startSceneNoFollowCamera)
                        {
                            startSceneNoFollowCamera = false;
                            break;
                        }
                        else if (vcam != null)
                        {
                            vcam.Follow = player.transform; // Reassign follow target
                            vcam.OnTargetObjectWarped(player.transform, cp.transform.position - oldPosition);
                        }
                        break;
                    }
                }
            }
            else if (vcam != null)
            {
                // No checkpoints found, just assign follow
                if(!startSceneNoFollowCamera) vcam.Follow = player.transform;
            }
        }

        yield return null;
    }

    /// <summary>
    /// Fades the screen to opaque
    /// </summary>
    private IEnumerator FadeOut()
    {
        if (fadeImage == null) yield break;

        float elapsed = 0f;
        Color color = fadeImage.color;
        color.a = 0;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1;
        fadeImage.color = color;
    }

    /// <summary>
    /// Fades the screen to transparent
    /// </summary>
    private IEnumerator FadeIn()
    {
        if (fadeImage == null) yield break;

        float elapsed = 0f;
        Color color = fadeImage.color;
        color.a = 1;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0;
        fadeImage.color = color;
    }

    /// <summary>
    /// Clears checkpoint data
    /// </summary>
    public void ClearCheckpoint()
    {
        hasCheckpoint = false;
    }

    /// <summary>
    /// Sets flag to start scene with camera not following player
    /// </summary>
    public void SetCameraNoFollowNextScene()
    {
        startSceneNoFollowCamera = true;
    }

    /// <summary>
    /// Executes all registered scene load callbacks in succession
    /// </summary>
    private void ExecuteSceneLoadCallbacks(UnityEvent eventsCallback)
    {
        if (eventsCallback == null) return;

        // Store reference for cleanup
        currentCallbacks = eventsCallback;

        try
        {
            eventsCallback.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error executing scene load callback: {e.Message}");
        }
    }

    /// <summary>
    /// Cleans up callback references to prevent memory leaks
    /// </summary>
    private void CleanupCallbacks()
    {
        if (currentCallbacks != null)
        {
            currentCallbacks.RemoveAllListeners();
            currentCallbacks = null;
        }
    }
}
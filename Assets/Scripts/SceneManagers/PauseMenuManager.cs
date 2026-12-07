using System;
using UnityEngine;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Pause Settings")]
    private PauseMenuUIController pauseMenuUI;
    private bool isPaused = false;
    public bool IsPaused => isPaused;
    private bool canPause = true;
    public bool CanPause => canPause;

    public event EventHandler PauseMenuOpened;
    public event EventHandler PauseMenuClosed;

    void Awake()
    {
        pauseMenuUI = GetComponent<PauseMenuUIController>();
        if (pauseMenuUI == null)
        {
            Debug.LogError("PauseMenuManager: PauseMenuUIController component not found!");
        }

        SubscribeToPauseEvent();
    }

    void Start()
    {
        isPaused = false;
    }

    void OnDestroy()
    {
        UnsubscribeToPauseEvent();
    }

    private void SubscribeToPauseEvent()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.PauseEvent += OnPauseEvent;
            InputController.Instance.CancelEvent += OnCancelEvent;
        }
    }

    public void EnablePause(){
        canPause = true;
    }

    public void DisablePause(){
        canPause = false;
    }

    private void UnsubscribeToPauseEvent()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.PauseEvent -= OnPauseEvent;
            InputController.Instance.CancelEvent -= OnCancelEvent;
        }
    }

    /// <summary>
    /// Handles pause event to toggle pause state
    /// </summary>
    private void OnPauseEvent(object sender, EventArgs e)
    {
        if(!canPause) return;
        if (!isPaused) Pause();
    }

    /// <summary>
    /// Handles cancel event to resume the game if paused
    /// </summary>
    private void OnCancelEvent(object sender, EventArgs e)
    {
        if(!canPause) return;
        if (isPaused) Resume();
    }

    /// <summary>
    /// Pauses the game
    /// </summary>
    private void Pause()
    {
        if(!canPause) return;

        PauseMenuOpened?.Invoke(this, EventArgs.Empty);

        isPaused = true;
        pauseMenuUI.ShowPauseMenu();

        // Pause time for everything except audio and rhythm
        Time.timeScale = 0f;

        // Stop player movement
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.rigidBody.linearVelocity = Vector2.zero;
            InputController.Instance.LockPlayerInput();
            player.DisableMovement();
        }
    }

    /// <summary>
    /// Resumes the game - called by UI
    /// </summary>
    public void Resume()
    {
        if(!canPause) return;

        PauseMenuClosed?.Invoke(this, EventArgs.Empty);

        isPaused = false;

        // Resume time
        Time.timeScale = 1f;

        // Re-enable player movement
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            InputController.Instance.UnlockPlayerInput();
            player.EnableMovement();
        }

        pauseMenuUI.HidePauseMenu();
    }

    /// <summary>
    /// Restarts the current scene - called by UI
    /// </summary>
    public void Restart()
    {
        if(!canPause) return;

        PauseMenuClosed?.Invoke(this, EventArgs.Empty);
        
        // Resume time before reloading
        Time.timeScale = 1f;

        SceneManager.Instance.ResetCurrentScene();
    }

    /// <summary>
    /// Returns to main menu - called by UI
    /// </summary>
    public void MainMenu()
    {
        if(!canPause) return;

        PauseMenuClosed?.Invoke(this, EventArgs.Empty);

        // Resume time before loading main menu
        Time.timeScale = 1f;

        SceneManager.Instance.LoadSceneByName("MainMenu");
    }
}

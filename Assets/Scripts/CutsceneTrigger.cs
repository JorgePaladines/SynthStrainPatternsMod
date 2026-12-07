using UnityEngine;
using UnityEngine.Events;

public class CutsceneTrigger : MonoBehaviour
{
    [SerializeField] private CutsceneSequence cutsceneSequence;
    [SerializeField] private UnityEvent onCutsceneEnd;

    public void TriggerCutscene()
    {
        if (CutsceneController.Instance != null && cutsceneSequence != null)
        {
            PauseMenuManager pauseMenuManager = FindFirstObjectByType<PauseMenuManager>();
            if (pauseMenuManager != null) pauseMenuManager.DisablePause();
            InputController.Instance.LockPlayerInput();
            InputController.Instance.UnlockPauseInput();
            InputController.Instance.LockInventoryInput();
            CutsceneController.Instance.StartCutscene(this, cutsceneSequence);
        }
    }

    /// <summary>
    /// Called when the cutscene ends
    /// </summary>
    public void CutsceneEnd()
    {
        onCutsceneEnd?.Invoke();
    }
}

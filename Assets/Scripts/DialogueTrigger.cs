using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueSequence dialogueSequence;
    private Interactor interactor;
    [SerializeField] private UnityEvent beforeDialogueStart;
    [SerializeField] private UnityEvent onDialogueEnd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        interactor = GetComponent<Interactor>();
    }

    private void OnEnable()
    {
        if (interactor != null)
        {
            interactor.OnInteract += TriggerDialogue;
        }
    }
    
    private void OnDisable()
    {
        if (interactor != null)
        {
            interactor.OnInteract -= TriggerDialogue;
        }
    }
    
    /// <summary>
    /// Triggers the dialogue sequence when the player interacts
    /// </summary>
    public void TriggerDialogue()
    {
        if (DialogueController.Instance != null && dialogueSequence != null)
        {
            PauseMenuManager pauseMenuManager = FindFirstObjectByType<PauseMenuManager>();
            if (pauseMenuManager != null) pauseMenuManager.DisablePause();
            InputController.Instance.LockPlayerInput();
            InputController.Instance.LockPauseInput();
            InputController.Instance.LockInventoryInput();
            beforeDialogueStart?.Invoke();
            DialogueController.Instance.StartDialogue(this, dialogueSequence);
        }
    }

    /// <summary>
    /// Called when the dialogue ends to unlock player input
    /// </summary>
    public void DialogueEnd()
    {
        PauseMenuManager pauseMenuManager = FindFirstObjectByType<PauseMenuManager>();
        if (pauseMenuManager != null) pauseMenuManager.EnablePause();
        InputController.Instance.UnlockPlayerInput();
        InputController.Instance.UnlockPauseInput();
        InputController.Instance.UnlockInventoryInput();
        onDialogueEnd?.Invoke();
    }
}
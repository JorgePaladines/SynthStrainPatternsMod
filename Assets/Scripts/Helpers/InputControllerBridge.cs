using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// DESIGN PATTERN: Adapter
/// This class serves as an adapter to allow UnityEvents in the Inspector to call methods on the InputController singleton.
/// Since UnityEvents cannot directly reference static methods or singletons, this "bridge" component provides instance methods that simply call the corresponding methods on the InputController singleton instance.
/// 
/// Though this Adapter doesn't contain the target object, it still acts as if it contained the wrapped object and used its methods accordingly.
/// </summary>
public class InputControllerBridge : MonoBehaviour
{
    public void UnlockPlayerInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockPlayerInput();
    }

    public void LockPlayerInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockPlayerInput();
    }

    public void UnlockUIInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockUIInput();
    }

    public void LockUIInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockUIInput();
    }

    public void UnlockMovement()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockMovement();
    }

    public void LockMovement()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockMovement();
    }

    public void UnlockJump()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockJump();
    }

    public void LockJump()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockJump();
    }

    public void UnlockAttack()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockAttack();
    }

    public void LockAttack()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockAttack();
    }

    public void LockPauseInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockPauseInput();
    }

    public void LockSubmitInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockSubmit();
    }

    public void LockSkipInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockSkip();
    }

    public void UnlockPauseInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockPauseInput();
    }

    public void LockInventoryInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.LockInventoryInput();
    }

    public void UnlockInventoryInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockInventoryInput();
    }

    public void UnlockSubmitInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockSubmit();
    }

    public void UnlockSkipInput()
    {
        if (InputController.Instance != null)
            InputController.Instance.UnlockSkip();
    }
}
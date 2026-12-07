using UnityEngine;

public class JumpAbstraction : Ability
{
    [field: SerializeField] public bool canJump { get; private set; } = true;
    private bool jumpPressed = false;
    public bool JumpPressed => jumpPressed;

    protected override void Update()
    {
        InputController.Instance.jump.started += ctx => jumpPressed = true;
        InputController.Instance.jump.canceled += ctx => jumpPressed = false;

        implementation.OnUpdate(player);
    }

    protected override void SubscribeToEvents()
    {
        implementation.SubscribeToEvents(player);
    }

    protected override void UnsubscribeFromEvents()
    {
        implementation.UnsubscribeFromEvents(player);
    }

    protected override void InitializeImplementation()
    {
        // Initialize the default implementation for this ability
        implementation = new JumpAndDoubleImplementation(this);
    }

    protected override bool CanActivate()
    {
        return canJump;
    }

    public void SetCanJump(bool value)
    {
        canJump = value;
    }
}
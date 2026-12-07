/// <summary>
/// DESIGN PATTERN: Bridge (Implementation Interface)
/// Defines how an ability executes its logic.
/// Different implementations can provide variations of the same ability.
/// </summary>
public interface IAbilityImplementation
{
    void SubscribeToEvents(PlayerController player);
    void UnsubscribeFromEvents(PlayerController player);
    bool CanExecute(PlayerController player);
    void OnAbilityStart(PlayerController player);
    void Execute(PlayerController player);
    void OnUpdate(PlayerController player);
    void OnAbilityEnd(PlayerController player);
}
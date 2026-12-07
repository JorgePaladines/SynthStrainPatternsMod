using System.Collections;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    PlayerController player;
    HealthBar healthBar;
    private EntityStats entityStats;
    private StatsCaretaker statsCaretaker; // For the Memento pattern to save and restore stats

    void Start()
    {
        player = GetComponent<PlayerController>();
        healthBar = GetComponent<HealthBar>();
        entityStats = GetComponent<EntityStats>();
        statsCaretaker = new StatsCaretaker();
    }
    
    public void Heal(float amount)
    {
        healthBar.Heal(amount);
    }

    public void ApplySpeedBoost(float amount, float duration)
    {
        StartCoroutine(SpeedBoostCoroutine(amount, duration));
    }

    public void ApplyAttackBoost(float amount, float duration)
    {
        StartCoroutine(AttackBoostCoroutine(amount, duration));
    }

    public void ApplyDefenseBoost(float amount, float duration)
    {
        StartCoroutine(DefenseBoostCoroutine(amount, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float amount, float duration)
    {
        statsCaretaker.SaveMemento(entityStats.SaveState());
        
        entityStats.SetSpeedModifier(amount);

        yield return new WaitForSeconds(duration);
        
        StatsMemento savedState = statsCaretaker.GetMemento();
        if (savedState != null)
        {
            entityStats.RestoreState(savedState);
        }
    }

    private IEnumerator AttackBoostCoroutine(float amount, float duration)
    {
        // Save state through caretaker (Memento Pattern)
        statsCaretaker.SaveMemento(entityStats.SaveState());

        entityStats.AddAttackModifier(amount);
        
        yield return new WaitForSeconds(duration);
        
        // Restore through caretaker (Memento Pattern)
        StatsMemento savedState = statsCaretaker.GetMemento();
        if (savedState != null)
        {
            entityStats.RestoreState(savedState);
        }
    }

    private IEnumerator DefenseBoostCoroutine(float amount, float duration)
    {
        // Save state through caretaker (Memento Pattern)
        statsCaretaker.SaveMemento(entityStats.SaveState());
        
        entityStats.AddDefenseModifier(amount);

        yield return new WaitForSeconds(duration);
        
        // Restore through caretaker (Memento Pattern)
        StatsMemento savedState = statsCaretaker.GetMemento();
        if (savedState != null)
        {
            entityStats.RestoreState(savedState);
        }
    }
}

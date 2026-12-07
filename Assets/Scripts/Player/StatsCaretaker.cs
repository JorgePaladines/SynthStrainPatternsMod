using System.Collections.Generic;

/// <summary>
/// DESIGN PATTERN: Memento (Caretaker)
/// Manages the history of stat states for EntityStats.
/// Responsible for storing and retrieving mementos without knowing their internal structure.
/// </summary>
public class StatsCaretaker
{
    private Stack<StatsMemento> mementoStack = new Stack<StatsMemento>();
    
    public void SaveMemento(StatsMemento memento)
    {
        mementoStack.Push(memento);
    }
    
    public StatsMemento GetMemento()
    {
        if (mementoStack.Count > 0)
        {
            return mementoStack.Pop();
        }
        return null;
    }
    
    public bool HasSavedStates()
    {
        return mementoStack.Count > 0;
    }
    
    public void Clear()
    {
        mementoStack.Clear();
    }
}
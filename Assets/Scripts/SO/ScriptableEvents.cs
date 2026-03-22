using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Events",fileName = "CallEvent")]
public class ScriptableEvents : ScriptableObject
{
    private readonly List<GameEventListeners> eventListeners = 
        new List<GameEventListeners>();

    public void Raise()
    {
        for (int i = eventListeners.Count - 1; i >= 0; i--) eventListeners[i].OnEventRaise();
    }
    public void RegisterListener(GameEventListeners listener)
    {
        if (!eventListeners.Contains(listener))
            eventListeners.Add(listener);
    }

    public void UnregisterListener(GameEventListeners listener)
    {
        if (eventListeners.Contains(listener))
            eventListeners.Remove(listener);
    }

}

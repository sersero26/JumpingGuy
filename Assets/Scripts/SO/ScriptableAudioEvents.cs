using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/AudioEvents",fileName = "CallEvent")]
public class ScriptableAudioEvents : ScriptableObject
{
    private readonly List<AudioEventListener> eventListeners = 
        new List<AudioEventListener>();

    public void Raise(AudioClip sound)
    {
        for (int i = eventListeners.Count - 1; i >= 0; i--) eventListeners[i].OnEventRaise(sound);
    }
    public void RegisterListener(AudioEventListener listener)
    {
        if (!eventListeners.Contains(listener))
            eventListeners.Add(listener);
    }

    public void UnregisterListener(AudioEventListener listener)
    {
        if (eventListeners.Contains(listener))
            eventListeners.Remove(listener);
    }
}

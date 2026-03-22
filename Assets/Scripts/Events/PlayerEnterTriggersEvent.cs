using System;
using UnityEngine;

public class PlayerEnterTriggersEvent : MonoBehaviour
{
    [SerializeField] private ScriptableEvents eventOnTrigger;
    [SerializeField] private ScriptableAudioEvents playSound;
    [SerializeField] private AudioClip sound;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            eventOnTrigger.Raise();
            playSound.Raise(sound);
        }
    }
}

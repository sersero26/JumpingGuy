using UnityEngine;

public class RandomFootSounds : MonoBehaviour
{
    [SerializeField] private ScriptableAudioEvents playVFX;
    [SerializeField] private AudioClip[] steps;

    public void PlayFootSound()
    {
        playVFX.Raise(steps[Random.Range(0,steps.Length -1)]);
    }
}

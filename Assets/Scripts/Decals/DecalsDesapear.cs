using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DecalsDesapear : MonoBehaviour
{
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        anim.SetTrigger("Restart");
    }
    
}

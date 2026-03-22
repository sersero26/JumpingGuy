using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour , IHitable
{
    [Header("Other Components")]
    private PlayerInput inputs;
    private bool invencibility = false;
    private Animator anim;
    
    [Header("Health")]
    [SerializeField] private float health;
    private float maxHealth;

    [Header("Events")] 
    [SerializeField] private ScriptableEvents looseHealth;
    [SerializeField] private UnityEvent onDeath;
    
    
    [Header("Stops")]
    [SerializeField] private float stopTime;
    [SerializeField] private float extraInvencibility;
    private void Start()
    {
        inputs = GetComponent<PlayerInput>();
        anim = GetComponentInChildren<Animator>();
        maxHealth = health;
    }

    public void Damage()
    {
        if (invencibility) return;
        invencibility = true;
        health--;
        anim.SetTrigger("Hit");
        inputs.DeactivateInput();

        if (health > 0)
        {
            StartCoroutine(OnHit());
               
        }

        else
        {
            StartCoroutine(OnDeath());
        }
    }

    private IEnumerator OnHit()
    {
        looseHealth.Raise();
        yield return new WaitForSeconds(stopTime);
        anim.SetTrigger("WakeUp");
        StartCoroutine(InvencibilityOut());
        inputs.ActivateInput();
    }

    private IEnumerator OnDeath()
    {
        looseHealth.Raise();
        yield return new WaitForSeconds(stopTime);
        onDeath.Invoke();
    }

    private IEnumerator InvencibilityOut()
    {
        yield return new WaitForSeconds(extraInvencibility);
        invencibility = false;
    }
}

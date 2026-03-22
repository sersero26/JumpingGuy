
using System.Collections;
using UnityEngine;

public class EnemyHealthLogic : MonoBehaviour , IHitable
{
    [SerializeField] private float wait;
    [SerializeField] private float extraInvencibility;
    [SerializeField] private Behaviour behaviour;
    private int health = 3;
    private bool invencibility = false;
    private Animator anim;

    public void Update()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void Damage()
    { 
        if (invencibility) return;
        invencibility = true;
        health--;
        anim.SetTrigger("Hit");
        behaviour.enabled = false;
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
        yield return new WaitForSeconds(wait);
        anim.SetTrigger("WakeUp");
        behaviour.enabled = true;
        StartCoroutine(InvencibilityOut());
    }

    private IEnumerator OnDeath()
    {
        yield return new WaitForSeconds(wait);
        this.gameObject.SetActive(false);
    }
    
    private IEnumerator InvencibilityOut()
    {
        yield return new WaitForSeconds(extraInvencibility);
        invencibility = false;
    }
    
}

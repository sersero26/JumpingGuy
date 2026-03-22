using System;
using System.Collections;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(ThirdPersonController))]
public class Character_SpacialMoves : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private Transform attackArea;
    [SerializeField] private float sphereRadious;
    [SerializeField] private LayerMask whatIsHitable;
    
    [Header("Dash")]
    [SerializeField] private float dashDistance;
    [SerializeField] private float dashTime;
    [SerializeField] private float dashCooldownTime;
    private bool dashActive;
    private bool dashCooldown;

    [Header("Others")] [SerializeField] private ScriptableEvents pauseGame;
    private PlayerInput action;
    private Animator anim;
    private CharacterController characterController;

    private void Awake()
    {
        action = GetComponent<PlayerInput>();
        characterController = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        action.actions["Dash"].started += DashEffect;
        action.actions["Attack"].started += AttackStarted;
        action.actions["PauseGame"].started += PauseTheGame;
    }
    private void OnDisable()
    {
        action.actions["Dash"].started -= DashEffect;
        action.actions["Attack"].started -= AttackStarted;
        action.actions["PauseGame"].started -= PauseTheGame;
    }


    void Update()
    {
        //Movimiento del dash, un enumerator abajo cambia el bool para que se realice durante el dash
        if (dashActive)
        {
            characterController.Move(transform.localRotation * Vector3.forward * (dashDistance * Time.deltaTime));
        }
        
    }
    private void DashEffect(InputAction.CallbackContext obj)
    {
        if (!dashCooldown) StartCoroutine(DashEnd());
    }

    private void AttackStarted(InputAction.CallbackContext obj)
    {
        anim.SetTrigger("attack");
    }

    public void AttackEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(attackArea.position, sphereRadious);
        Debug.Log("Aqui llega");
        foreach (var collider in colliders)
        {
                if (collider.TryGetComponent(out IHitable i))
                {
                    Debug.Log(colliders.Length);
                    i.Damage();
                }
        }
    }
    private void PauseTheGame(InputAction.CallbackContext obj)
    {
        pauseGame.Raise();
    }
    
    private IEnumerator DashEnd()
    {
        dashCooldown = true;
        dashActive = true;
        yield return new WaitForSeconds(dashTime);
        dashActive = false;
        yield return new WaitForSeconds(dashCooldownTime);
        dashCooldown = false;
    }
    
    private void OnDrawGizmos()
    {
        if (attackArea!= null)
        {
            Gizmos.DrawSphere(attackArea.position, sphereRadious);
        }
    }
    
    
}

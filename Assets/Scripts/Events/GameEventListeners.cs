using System;
using UnityEngine;
using UnityEngine.Events;

public class GameEventListeners : MonoBehaviour
{
  [SerializeField] private ScriptableEvents Event;
  [SerializeField] private UnityEvent Response;

  public void OnEnable()
  {
      Event.RegisterListener(this);
  }

  public void OnDisable()
  {
      Event.UnregisterListener(this);
  }

  public void OnEventRaise()
    {
      Response.Invoke();
    }
}

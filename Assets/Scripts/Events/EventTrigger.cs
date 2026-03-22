using UnityEngine;
using UnityEngine.Events;

public class EventTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent invokeEvents;

    public void EventInvoker()
    {
        invokeEvents.Invoke();
    }
}

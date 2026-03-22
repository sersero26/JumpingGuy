using UnityEngine;

public class AttackLogic : MonoBehaviour
{
    [SerializeField] private Transform attackArea;
    [SerializeField] private float sphereRadious;
    
    public void AttackEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(attackArea.position, sphereRadious);
        Debug.Log("Aqui llega");
        foreach (var collider in colliders)
        {
            if (collider.TryGetComponent(out IHitable i) && collider.gameObject != gameObject)
            {
                Debug.Log(colliders.Length);
                i.Damage();
            }
        }
    }
}

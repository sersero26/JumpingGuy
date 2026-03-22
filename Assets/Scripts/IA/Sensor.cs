using System;
using UnityEngine;

public class Sensor : MonoBehaviour
{
    [field: SerializeField] public float SensorRadious { get; private set; }
    [SerializeField] private LayerMask whatIsTarget;
    [SerializeField] private LayerMask whatIsObstacle;
    [SerializeField] private Color previewColor;
    
    private void FixedUpdate()
    {
        SearchTarget();
    }

    public GameObject SearchTarget()
    {
        Collider[] results = Physics.OverlapSphere(transform.position, SensorRadious, whatIsTarget);
        
        if (results.Length <= 0) return null; //algo esta en la zona
        Vector3 directionToTarget = (results[0].transform.position - transform.position);
        
        if (Physics.Raycast(transform.position, directionToTarget,
                directionToTarget.magnitude, whatIsObstacle)) return null; 
        //Aqui se ha invertido el if al darle click derecho
        return results[0].gameObject;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = previewColor;
        Gizmos.DrawSphere(transform.position, SensorRadious);
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool; //La biblioteca de la pool

public class CharacterFootPrints : MonoBehaviour
{
    private ObjectPool<GameObject> pool; //La propia pool en cuestion (aun vacia, pero que sera de gameobjects)
    [SerializeField] private GameObject pooledObject; //Los objetos que le dare a la pool
    [SerializeField] private Transform spawnPosition; //Donde los hare aparecer
    [SerializeField] private float pooledTime;
    [SerializeField] private float extraPosition;
    

    private void Awake()
    {
        pool = new ObjectPool<GameObject>(
            CreateItem, //Crea una función propia para crear los items
            //Aqui llama a funciones base de la función
             OnGet,
            OnRelease,
            //Esta no la creo necesitar
            //actionOnDestroy: OnDestroyItem,
            collectionCheck: true,   //Esta no la entiendo totalmente, pero parece evitar errores de doble spawneo
            //Capacidad final y maxima del pooleo
            defaultCapacity: 5,
            maxSize: 10
        );
    }
    

    //Esto de aqui es el evento de llamamiento
    public void ObjectPoolingAction()
    {
        GameObject gameObject = pool.Get();

        StartCoroutine(ReturnAfter(gameObject, pooledTime));
    }
    
    
    //Esto creara el nuevo game object, el tipo, su nombre en el editor y su estado
    private GameObject CreateItem()
    {
        return Instantiate(pooledObject, spawnPosition.position, spawnPosition.rotation);
    }
    
    //Este evento lo llamamos cuando se recoge un objeto de la pool
    private void OnGet(GameObject obj)
    {
        obj.transform.eulerAngles = spawnPosition.eulerAngles;
        obj.transform.position = spawnPosition.position + (spawnPosition.transform.right * extraPosition);
        extraPosition *= -1;
        obj.SetActive(true);
    }
    //Este evento lo llamamos cuando se devuelve un objeto a la pool
    private void OnRelease(GameObject obj)
    {
        obj.SetActive(false);
    }

    private IEnumerator ReturnAfter(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        pool.Release(obj);
    }

}

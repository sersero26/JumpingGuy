using UnityEngine;

public class MouseBasedScenes : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void HideMouse()
    {
        Debug.Log("¿hola?");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

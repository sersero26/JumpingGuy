using UnityEngine;

public class PauseMenu : MonoBehaviour
{
   [SerializeField] private GameObject pauseMenu;
   public void Pause()
   {
      pauseMenu.SetActive(!pauseMenu.activeSelf);
      Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
      if (Cursor.lockState == CursorLockMode.Locked)
      {
         Cursor.lockState = CursorLockMode.None;
         Cursor.visible = true;
      }
      else
      {
         Cursor.lockState = CursorLockMode.Locked;
         Cursor.visible = false;
      }
      
      /*Cursor.lockState == CursorLockMode.Locked
         ? Cursor.lockState = CursorLockMode.None
         : Cursor.lockState = CursorLockMode.Locked;*/
      //intente hacerlo con el interrogante, pero no me funciona
   }
}

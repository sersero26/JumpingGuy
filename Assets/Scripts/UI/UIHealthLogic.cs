
using UnityEngine;
using UnityEngine.UI;

public class UIHealthLogic : MonoBehaviour
{
   [SerializeField] private float health;
   private float maxHealth;
   private Image image;

   private void Start()
   {
      image = GetComponent<Image>();
      maxHealth = health;
   }

   public void HealthUp()
   {
      health++;
      if (health > 3) health = 3;
      
      image.fillAmount = health / maxHealth;
   }
   public void HealthDown()
   {
      health--;
      image.fillAmount = health / maxHealth;
      
      
   }
}

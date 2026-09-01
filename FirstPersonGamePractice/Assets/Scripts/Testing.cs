using UnityEngine;
using MyGame.Characters;
public class Testing : MonoBehaviour
{

    public Hero myHero;
    public Enemy myEnemy;
    public PotionData potionData;
    public InventoryItem invetoryItem;
   

   void Start()
    {
       // myHero.PrintHealth();
        Debug.Log(potionData.Name+ "is drunk for "+ potionData.Heal);
        Debug.Log(invetoryItem.ItemName + invetoryItem.ItemDescription + invetoryItem.ItemValue);
       
    }
}

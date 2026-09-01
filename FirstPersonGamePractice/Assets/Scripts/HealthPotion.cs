using UnityEngine;

public class HealthPotion : Potion
{
    public void Start()
    {
        Drink();
        RestoreHealth();   
    }

    public void RestoreHealth()
    {
        Debug.Log("It was slimey... but you start to feel better");
    }
}

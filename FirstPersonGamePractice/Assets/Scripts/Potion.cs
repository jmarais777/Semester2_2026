using UnityEngine;

public class Potion : MonoBehaviour
{
    public string PotionName;
    public string Potency;
    public float Volume;

    public void Drink()
    {
        Debug.Log("You just drank " + Volume + "of a " +  PotionName + ", it is " + Potency + "strong.");
    }
}

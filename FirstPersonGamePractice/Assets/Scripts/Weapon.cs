using UnityEngine;

public class Weapon : MonoBehaviour
{
    //Weapon properties
    public string Name;
    public int Damage;

    // Template attack method
    public virtual void Attack()
    {
        Debug.Log("This weapon is attacking!");
    }
}

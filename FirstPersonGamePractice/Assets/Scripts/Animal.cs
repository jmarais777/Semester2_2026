using UnityEngine;

public class Animal : MonoBehaviour
{
    [SerializeField] protected string _species;
    [SerializeField] protected int _numberOfLegs;
    [SerializeField] protected int _numberOfArms;
    public void AnimalInstantiated()
    {
        Debug.Log("Animal Created");
    }

    public Animal( string species, int legs, int arms)
    {
        _species = species;
        _numberOfLegs = legs;
        _numberOfArms = arms;
    }
}

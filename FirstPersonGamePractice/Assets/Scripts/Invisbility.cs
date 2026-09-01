using UnityEngine;

public class Invisbility : Potion
{
    
    public void Start()
    {
        Drink();
        BecomeInvisible();
    }

    public void BecomeInvisible()
    {
        Debug.Log("you have the compulsion to run naked through the streets... you resist");
    }
}

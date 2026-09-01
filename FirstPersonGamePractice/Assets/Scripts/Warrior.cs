using UnityEngine;

public class Warrior : Character
{
    public string Weapon = "HoA Meetings";

    public void Initialise(string name, string weapon)
    {
        base.Name = name;
        Weapon = weapon;
    }

}

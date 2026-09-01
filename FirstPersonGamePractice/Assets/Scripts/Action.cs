using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Action : MonoBehaviour
{

    void Start()
    {
        Sword sword = gameObject.AddComponent<Sword>();
        Bow bow = gameObject.AddComponent<Bow>();

        List<Weapon> weapons = new List<Weapon> { sword, bow };

        foreach (Weapon weapon in weapons)
        {
            weapon.Attack();
        }
    }

    

}

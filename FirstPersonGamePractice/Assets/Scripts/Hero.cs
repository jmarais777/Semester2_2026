using UnityEngine;

    namespace MyGame.Characters
{

    public class Hero : MonoBehaviour
    {
        public int Health = 100;

        public void PrintHealth()
        {
            Debug.Log("Your health is at " + Health + "%");
        }
    }

}


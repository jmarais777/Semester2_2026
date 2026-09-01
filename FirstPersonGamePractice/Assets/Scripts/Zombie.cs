using UnityEngine;

public class Zombie : MonoBehaviour
{
    [SerializeField] protected string _name;
    [SerializeField] protected int _numberOfLegs = 0;
    [SerializeField] protected int _numberOfArms = 0;

    public Zombie(string name, int numberOfLegs, int numberOfArms)
    {
        _name = name;
        _numberOfLegs = numberOfLegs;
        _numberOfArms = numberOfArms;
    }

    public void SetLegs(int NewLegs)
    {
        _numberOfLegs = NewLegs;
    }

    public int GetArms(int NewArms)
    {
        return _numberOfArms;
    }

    public int GetLegs(int NewLegs)
    {
        return _numberOfLegs;
    }
}

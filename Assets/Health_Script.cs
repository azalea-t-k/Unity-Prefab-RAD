using UnityEngine;

public class Health_Script : MonoBehaviour
{
    int MaxHP = 100;
    int CurrentHP = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    internal void takeDamage(int howMuchDamage)
    {
        CurrentHP -= howMuchDamage;
        if(CurrentHP<=0)
        {
            Destroy(gameObject);
        }
    }
}

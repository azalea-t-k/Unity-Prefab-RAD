using System.Collections.ObjectModel;
using UnityEngine;

public class Bullet_Code : MonoBehaviour
{
        // setting value for bullet speed //
        float bulletSpeed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Code to make bullet travel foward //
        transform.position += bulletSpeed * transform.forward * Time.deltaTime;    
    }

    private void OnCollisionEnter(Collision collision)
    {
        print("Yeowch!!!");
        Health_Script possibleTarget = collision.transform.GetComponent<Health_Script>();
        if (possibleTarget)
            possibleTarget.takeDamage(25);
    }
}

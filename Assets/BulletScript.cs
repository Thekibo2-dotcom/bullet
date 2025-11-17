using UnityEngine;

public class BulletScript : MonoBehaviour
{
    float bulletSpeed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += bulletSpeed * transform.forward * Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        print("Ouch");
        health possibleVictim = collision.transform.GetComponent<health>();
        if (possibleVictim)
        {
            possibleVictim.takeDamage(25);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletDT : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -20)
        {
            Destroy(gameObject);
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Destroy(gameObject);
        }
        if (other.tag == "PlayerBullet")
        {
            Destroy(gameObject);
        }
    }
}

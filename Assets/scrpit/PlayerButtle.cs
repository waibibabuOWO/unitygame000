using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerButtle : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //子弹移动
        transform.Translate(0,15f*Time. deltaTime,0, Space.World);
        //销毁子弹
        if (transform.position.y >16)
        {
            Destroy(gameObject);
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            Destroy(gameObject);
        }
        if (other.tag == "EnemyBullet")
        {
            Destroy(gameObject);
        }
    }

}

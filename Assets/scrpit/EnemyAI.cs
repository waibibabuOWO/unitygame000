using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    public int speed;
    void Start()
    {

    }

    void Update()
    {
        transform.Translate(0, -speed * Time.deltaTime, 0, Space.World);   
        OnTriggerEnter(GetComponent<Collider>());
        if (transform.position.y < -16)
        {
            Destroy(gameObject);
            Score.score -= Random.Range(10, 15);
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Destroy(gameObject);
            GameObject exp = Instantiate(Resources.Load("E1")) as GameObject;
            exp.transform.position = transform.position;
            other.SendMessage("Damange", Random.Range(10, 20), SendMessageOptions.DontRequireReceiver);
        }
        if (other.tag == "PlayerBullet")
        {
            Destroy(gameObject);
            GameObject exp = Instantiate(Resources.Load("E1")) as GameObject;
            exp.transform.position = transform.position;
            Score.score += Random.Range(10, 20);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public GameObject bulletPrefab; // 子弹预制体  
    public Transform[] firePositions; // 开炮位置数组  
    public float fireRate = 1.0f; // 开炮频率（每秒）  
    private float nextFireTime; // 下一次开炮时间  
    private int currentFirePositionIndex = 0; // 当前开炮位置索引  
    public float bulletSpeed = 13f; //20单位每秒

    void Start()
    {
        // 初始化下一次开炮时间  
        nextFireTime = Time.time + fireRate;
    }

    void Update()
    {
        // 检查是否到达下一次开炮时间  
        if (Time.time >= nextFireTime)
        {
            FireBullet();
            // 更新下一次开炮时间和开炮位置索引  
            nextFireTime = Time.time + fireRate;
            currentFirePositionIndex = (currentFirePositionIndex + 1) % firePositions.Length; // 循环使用开炮位置  
        }

    }

    void FireBullet()
    {
        // 获取当前开炮位置  
        Transform firePosition = firePositions[currentFirePositionIndex];

        // 实例化子弹并设置其位置和方向  
        Vector3 bulletVelocity = new Vector3(0, -1, 0);
        GameObject bullet = Instantiate(bulletPrefab, firePosition.position, firePosition.rotation);
        bullet.transform.rotation = Quaternion.identity;
        // 可以根据需要添加子弹的速度等属性  
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // 设置子弹的速度，确保z轴分量为0  
            rb.velocity = bulletVelocity * bulletSpeed; // bulletSpeed是你定义的子弹速度大小  
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            other.SendMessage("Damange", Random.Range(5,20),SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
        if (other.tag == "PlayerBullet")
        {
            Destroy(gameObject);
        }
    }
}

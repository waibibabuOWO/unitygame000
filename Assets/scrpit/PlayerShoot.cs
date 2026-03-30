using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject buttle;
    private float t = 0;
    public Transform trs;
    public int bulletNumber;
    public float angle;
    public float bulletspeed;
    bool isSkill = false;
    bool isReset = false;
    public AudioSource au;
    public string targetChildName;
    // Start is called before the first frame update
    void Start()
    {
        trs = GetComponent<Transform>();
        Transform targetChild = trs.Find(targetChildName);
    }

    // Update is called once per frame
    void Update()
    {
        Jineng1();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Transform targetChild = trs.GetChild(0);
            AudioSource audioSource = targetChild.GetComponent<AudioSource>();
            AudioSource.PlayClipAtPoint(audioSource.clip, trs.position);
            GameObject buttle = Instantiate(Resources.Load("bullet11")) as GameObject;
            buttle.transform.position = trs.position;
        }       



    }
    public void Jineng1()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !isSkill)
        {
            isSkill = true;
            au = GetComponent<AudioSource>();
            AudioSource.PlayClipAtPoint(au.clip, trs.position);
            for (int i = -bulletNumber / 2; i < bulletNumber / 2 + 1; i++)
            {
                GameObject buttle = Instantiate(Resources.Load("bullet11")) as GameObject;
                buttle.transform.position = trs.position;
                buttle.transform.eulerAngles = new Vector3(0, 0, angle * i);
                buttle.GetComponent<Rigidbody>().velocity = buttle.transform.up * bulletspeed;
            }
        }
        if (isSkill)
        {
            t += Time.deltaTime;
            if (t >= 30)
            {
                isSkill = false;
                t = 0;
            }
        }
    }
}
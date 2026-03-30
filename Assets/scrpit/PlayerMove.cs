using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    public float speed = 9f;
    public Sprite[] sprites=new Sprite[4];
    private int index = 0;
    public int score = 0;
    int hp = 50;
    public bool isSkill = false;
    public int MM = 3;
    public AudioSource au;
    public Transform trs;
    // Start is called before the first frame update
    void Start()
    {
        trs = GetComponent<Transform>();     

    }
    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, v, 0) * Time.deltaTime * 7f, Space.World);
        OnTriggerEnter(GetComponent<Collider>());
        #region ÏÞÖÆÒÆ¶¯·¶Î§
        if (transform.position.x >10)
        {
            transform.position = new Vector3(10, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -10)
        {
            transform.position = new Vector3(-10, transform.position.y, transform.position.z);
        }
        if (transform.position.y < -16)
        {
            transform.position = new Vector3(transform.position.x,-16,transform.position.z );
        }
        if (transform.position.y > 16)
        {
            transform.position = new Vector3(transform.position.x, 16,transform.position.z );
        }
        #endregion
        #region ÇÐ»»·É»úÍ¼Æ¬
        if (Input.GetKeyDown(KeyCode.L))
        {
            index++;
            if (index == 3)
            {
                index = 0;
            }
            GetComponent<SpriteRenderer>().sprite = sprites[index];
        }
        #endregion
    }
    public void Damange(int da)
    {
        if (hp > 0 )
        {
            hp -= da;
            if (hp <= 0)
            {
                if (MM == 0)
                {
                    Destroy(gameObject);
                    GameObject exp = Instantiate(Resources.Load("E1")) as GameObject;
                    exp.transform.position = transform.position;
                    playerHp.hp = 0;
                }
                else
                {
                    Jineng2();
                    playerHp.hp = hp;
                }
            }
            else
            {
                playerHp.hp = hp;
            }
        }
    }
    public void Jineng2()
    {
        if (!isSkill && MM!=0)
        {
            AudioSource.PlayClipAtPoint(au.clip, trs.position);
            isSkill = true;
            MM--;
            hp = 50;
        }
        if (isSkill)
        {
            if (MM!=0)
            {
                isSkill = false;
            }
        }
    }
    public void OnTriggerEnter(Collider other)
    {


    }
}

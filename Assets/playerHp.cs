using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerHp : MonoBehaviour
{
    public static int hp = 50;
    public Text textHp;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textHp.text = "Hp:" + hp;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerUI : MonoBehaviour
{
    public Text text ;
    public int index = 0;
    public float t = 0;
    public string s = "游戏结束,输入R键回到主菜单";
    void Start()
    {
        
    }


    void Update()
    {
        if (playerHp.hp <= 0)
        {
            GameOver();
        }

    }
    public void GameOver()
    {
        t += Time.deltaTime;
        if (t > 0.2f)
        {
            if (index < s.Length)
            {
                text.text = s.Substring(0, index);
                index++;
            }
            t = 0;
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("playUI");
                playerHp.hp = 50;
            }
        }
    }
}

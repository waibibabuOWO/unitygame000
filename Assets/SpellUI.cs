using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpellUI : MonoBehaviour
{
    Text text;
    float t = 0;
    int index = 0;
    string s= "飞  机  大  战\r\n大  招  版 ";
    void Start()
    {
        text = GetComponent<Text>();
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t > 0.3f)
        {   
            if (index < s.Length)
            {
            text.text = s.Substring(0, index);
            index++;
            }
            t = 0;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JiNeng : MonoBehaviour
{
    Image image;
    float t = 0;
    bool isSkill = false;
    void Start()
    {
        image = GetComponent<Image>();


    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !isSkill)
        {
            isSkill = true;
            image.fillAmount = 1;
        }
        if (isSkill)
        {
            t += Time.deltaTime;
            image.fillAmount = t / 30;
            if (t >= 30)
            {
                isSkill = false;
                t = 0;
            }
        }

    }
}

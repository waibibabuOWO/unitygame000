using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderUI : MonoBehaviour
{
    public Slider sliders;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        sliders.value = playerHp.hp;
    }
}

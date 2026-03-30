using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class ForButton : MonoBehaviour
{ 
    AudioSource au;
    public Toggle toggle;
    public Button button;
    public Slider slider;
    public GameObject gameObject;
    void Start()
    {
        au = GetComponent<AudioSource>();
    }
    //创建切换游戏场景的方法
    public void OnClickStrate()
    {
        SceneManager.LoadScene("play");
    }
    //让二级界面SettingUI显示
    public void OnClickSetting()
    {
        gameObject.SetActive(true);
    }
    public void OnClickClose()
    {
        gameObject.SetActive(false);
    }

    //public void OnClickSetting()
    void Update()
    {
        au.mute = toggle.isOn;
        au.volume = slider.value;
    }
}

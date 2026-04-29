using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioMixer audioMixer;

    public AudioSource bgm;
    public AudioSource enemy_die;
    public AudioSource enemy_attack;
    public AudioSource thunder;
    public AudioSource player_hunt;
    public AudioSource player_die;
    public AudioSource ui_click;
    public AudioSource swordThrow;

    public Slider bgm_slider;
    public Slider fx_slider;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        SetBgmValue(bgm_slider.value);
        SetFxValue(fx_slider.value);
    }


    private void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        bgm.loop = true;
        bgm.Play();
    }


    public void PlayAudioClip(AudioSource clip)
    {
        clip.Play();
    }

    public void SetBgmValue(float value)
    {
        SetGroupVolume("BGM_value", value);
    }

    public void SetFxValue(float value)
    {
        SetGroupVolume("FX_value", value);
    }

    private void SetGroupVolume(string paramName, float slider01)
    {
        float db;
        if (slider01 <= 0.0001f)
            db = -80f; // 静音
        else
            db = Mathf.Log10(slider01) * 20; // 线性转对数

        audioMixer.SetFloat(paramName, db);
    }

}

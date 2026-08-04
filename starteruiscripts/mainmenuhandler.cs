using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.LowLevelPhysics;
using UnityEngine.UI;

public class mainmenuhandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Canvas canvas;
    AudioSource bgmMusic;
    AudioSource clickSound;
    AudioSource effectSound01;

    GameObject IntroUI;

    Canvas BLACKSCREEN;

    
    void Start()
    {
        
        

        canvas = GetComponent<Canvas>();
        Image bg = canvas.transform.Find("bg").GetComponent<Image>();
        Button ngbtn = bg.transform.Find("newgamebtn").GetComponent<Button>();
        Button ctnbtn = bg.transform.Find("ctnbtn").GetComponent<Button>();
        Button optbtn = bg.transform.Find("optbtn").GetComponent<Button>();
        Button quitbtn = bg.transform.Find("quitbtn").GetComponent<Button>();
        GameObject Introui = GameObject.Find("IntroUI");
        
        Canvas blackscreen = GameObject.Find("BLACKSCREEN").GetComponent<Canvas>();

        GameObject audioHandler = GameObject.Find("AudioHandler");
        AudioSource bgm = audioHandler.transform.Find("BGM").GetComponent<AudioSource>();
        AudioSource click = audioHandler.transform.Find("btnClick").GetComponent<AudioSource>();
        AudioSource effect01 = audioHandler.transform.Find("effect01").GetComponent<AudioSource>();

        bgmMusic = bgm;
        clickSound = click;
        effectSound01 = effect01;
        IntroUI = Introui;
        BLACKSCREEN = blackscreen;

        canvas.GetComponent<CanvasGroup>().alpha = 1f;

        ngbtn.onClick.AddListener(()=>StartCoroutine(ngbtnClick(ngbtn)));
        

        

    }


    IEnumerator buttonAnimation(AudioSource click, Button btn)
    {
        
        click.Play();
        yield return new WaitForSeconds(0.02f);
        

        
        btn.GetComponent<Image>().color = Color.red;
        effectSound01.Play();
        yield return new WaitForSeconds(0.3f);
        btn.GetComponent<Image>().color = Color.white;
        effectSound01.Play();
        yield return new WaitForSeconds(0.3f);
        btn.GetComponent<Image>().color = Color.red;
        effectSound01.Play();
        yield return new WaitForSeconds(0.3f);
        btn.GetComponent<Image>().color = Color.white;
        effectSound01.Play();
        yield return new WaitForSeconds(0.7f);

        Debug.Log("animations over");

        
    } 
    
    IEnumerator ngbtnClick(Button btn)
    {  
        StartCoroutine(buttonAnimation(clickSound,btn));
        yield return new WaitForSeconds(1f);
        introHandler introScript = IntroUI.GetComponent<introHandler>();
        
        yield return new WaitForSeconds(0.2f);
        canvas.GetComponent<CanvasGroup>().alpha = 0f;
        BLACKSCREEN.GetComponent<CanvasGroup>().alpha = 1f;
        yield return new WaitForSeconds(1f);
        BLACKSCREEN.GetComponent<CanvasGroup>().alpha = 0f;
        introScript.introReady = true;
        bgmMusic.Play();

        Debug.Log("ngbtn clicked");
        
    }


    
}

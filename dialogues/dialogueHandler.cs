using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mono.Cecil.Cil;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
public class dialogueHandler : MonoBehaviour
{

    


    public static dialogueHandler Instance;

    GameObject nameArea;
    GameObject dialogueText;

    Canvas canvas;

    void Start()
    {
        nameArea = GameObject.Find("Image/nametext");
        dialogueText = GameObject.Find("Image/dialoguetext");
        canvas = gameObject.GetComponent<Canvas>();
    }

    void Awake()
    {
        Instance = this;
    }

    public async Task ShowDialogue(string ad, List<string> diyalog)
    {
        canvas.GetComponent<CanvasGroup>().alpha = 1f;
        nameArea.GetComponent<TMP_Text>().text = ad;

        foreach(string i in diyalog)
        {
            dialogueText.GetComponent<TMP_Text>().text = i;
            Debug.Log("Diyalog gösteriliyor. isim: " +ad+" içerik: "+i);
            await Task.Delay(2000);
        }

        canvas.GetComponent<CanvasGroup>().alpha = 0f;

        
        
        
    }

    
     

}



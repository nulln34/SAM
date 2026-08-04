using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class introHandler : MonoBehaviour
{

    GameObject uiCanvas;
    private CanvasGroup canvasGroup;

    TMP_Text headerText;

    public bool introReady = false;
    private bool hasBegun = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiCanvas = GameObject.Find("IntroUI");
        canvasGroup = uiCanvas.GetComponent<CanvasGroup>();
        headerText = uiCanvas.transform.Find("Image/header").GetComponent<TMP_Text>();
        
    }


    IEnumerator introAnimator()
    {
        while (canvasGroup.alpha < 1f)
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha,1f,Time.deltaTime*0.3f);
            yield return null;
        }

        yield return new WaitForSeconds(5f);

        headerText.text = "Chapter 1";

        yield return new WaitForSeconds(2f);
        headerText.text = "Prologue";
        
        yield return new WaitForSeconds(5f);

        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha,0f,Time.deltaTime*0.3f);
            yield return null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (introReady && !hasBegun)
        {
           hasBegun = true;
           StartCoroutine(introAnimator());
        
        }
    }

}

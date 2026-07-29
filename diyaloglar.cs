using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class diyaloglar : MonoBehaviour
{
    
    string talkName;
    

    bool canCollide = true;
    float cooldownTime = 5f;

    List<string> talkContent = new List<string>();


    void OnTriggerEnter2D(Collider2D other)
    {
            if  (!other.CompareTag("Player")||!canCollide)
            return;

        if (gameObject.name.StartsWith("dialogue"))
        {
            int plrMissionIndex = int.Parse(gameObject.name.Replace("dialogue",""));
            if(plrMissionIndex!=missionTracker.Instance.currentMission){return;}
        }

            canCollide = false;

            bool destroyAfter = transform.Find("DestroyDialogueAfter") != null;

            talkContent.Clear();
            foreach(Transform child in gameObject.transform)
            {
                if (child.name == "name")
                {
                    talkName = child.GetChild(0).name;
                }
                else if(child.name == "text")
                {
                    foreach(Transform chl in child.transform)
                    {
                        talkContent.Add(chl.name);
                    }
                }
                else if(child.name!="DestroyDialogueAfter")
                {
                    Debug.LogWarning("CHILD NAME IS NOT EQUAL TO NAME OR TEXT");
                }
            


            
        }

        dialogueHandler.Instance.ShowDialogue(talkName,talkContent);

        

        if(destroyAfter){
            
            if(gameObject.name.StartsWith("dialogue"))
            {
                missionTracker.Instance.currentMission++;
            }

            Destroy(gameObject);
            
            }

        else{StartCoroutine(DialogueCooldown());}

        IEnumerator DialogueCooldown()
        {
            yield return new WaitForSeconds(cooldownTime);
            canCollide = true;
        }
        
    }



}

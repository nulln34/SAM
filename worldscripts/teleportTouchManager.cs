using System.Collections;
using UnityEngine;

public class teleportTouchManager : MonoBehaviour
{
    public static bool canTeleport= true;


    void Start()
    {
        canTeleport = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!other.CompareTag("Player"))
            return;

        
        if (!canTeleport)
        {
            Debug.Log("could not teleport "+canTeleport);
             return;
        }
           
        
        
        canTeleport = false;
        StartCoroutine(teleportCooldown());
        string referenceTP = gameObject.name;

        
        GameObject targetTeleport;

        if (referenceTP.Contains(" (1)"))
        {
            targetTeleport = GameObject.Find(referenceTP.Replace(" (1)", ""));
        }
        else
        {
            targetTeleport = GameObject.Find(referenceTP + " (1)");
        }

        if (targetTeleport == null)
        {
            Debug.LogWarning("tp yok");
            canTeleport = true;
            return;
        }

        Debug.Log("teleporting "+other.name+" from "+referenceTP+" to "+targetTeleport.name);
        Debug.Log(canTeleport);
        StartCoroutine(tpAfterFrame(other,targetTeleport));
        
        return;
    }


    IEnumerator teleportCooldown()
    {
        yield return new WaitForSeconds(5f);
        canTeleport = true;
        Debug.Log(canTeleport);
    }
    IEnumerator tpAfterFrame(Collider2D other,GameObject targetTeleport)
    {
        yield return new WaitForFixedUpdate();
        other.transform.position = new Vector2(targetTeleport.transform.position.x, targetTeleport.transform.position.y);
    }
}
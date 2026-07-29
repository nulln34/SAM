using System.Collections;
using UnityEngine;

public class teleportHandler : MonoBehaviour
{
    private float teleportCooldown = 2f;

    private static float lastTeleportTime = -666f;

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!other.CompareTag("Player"))
            return;
        Debug.Log(Time.time < lastTeleportTime + teleportCooldown);
        Debug.Log(Time.time);
        Debug.Log(lastTeleportTime);
        if (Time.time < lastTeleportTime + teleportCooldown)
            return;
        
        
        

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
            return;
        }
        lastTeleportTime = Time.time;

        Debug.Log("teleporting "+other.name+" from "+referenceTP+" to "+targetTeleport.name);

        StartCoroutine(tpAfterFrame(other,targetTeleport));
        
        return;
    }

    IEnumerator tpAfterFrame(Collider2D other,GameObject targetTeleport)
    {
        yield return new WaitForFixedUpdate();
        other.transform.position = new Vector2(targetTeleport.transform.position.x, targetTeleport.transform.position.y + 10f);
    }
}
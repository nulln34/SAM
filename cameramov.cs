using UnityEngine;

public class cameramov : MonoBehaviour
{
    
    private Camera Cam;
    private Transform plr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         Camera cam = Camera.main;
         GameObject player = GameObject.FindGameObjectWithTag("Player");

         Cam = cam;
         plr = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Cam.transform.position = new Vector3(plr.position.x, plr.position.y, Cam.transform.position.z);
    }
}

using UnityEngine;

public class missionTracker : MonoBehaviour
{

    public static missionTracker Instance;
    public int currentMission = 1;

    void Awake()
    {
        Instance = this;
    }
}

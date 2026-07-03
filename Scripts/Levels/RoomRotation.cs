using UnityEngine;

public class RoomRotation : MonoBehaviour
{
    [System.Serializable]
    public class WallSwitch
    {
        public GameObject connected;
        public GameObject notConnected;

        public void SetState(bool isConnected)
        {
            if (connected != null) connected.SetActive(isConnected);
            if (notConnected != null) notConnected.SetActive(!isConnected);
        }
    }

    [Header("Стіни префабу")]
    public WallSwitch topWall;    
    public WallSwitch bottomWall; 
    public WallSwitch leftWall; 
    public WallSwitch rightWall;

    public void SetupWalls(bool worldTop, bool worldBottom, bool worldLeft, bool worldRight, float yRotation)
    {
        int rot = Mathf.RoundToInt(yRotation) % 360;
        if (rot < 0) rot += 360;

        bool localTop = false, localBottom = false, localLeft = false, localRight = false;

        if (rot == 0)
        {
            localTop = worldTop; localBottom = worldBottom;
            localLeft = worldLeft; localRight = worldRight;
        }
        else if (rot == 90)
        {
            localTop = worldRight;
            localBottom = worldLeft;
            localLeft = worldTop;
            localRight = worldBottom;
        }
        else if (rot == 180)
        {
            localTop = worldBottom; localBottom = worldTop;
            localLeft = worldRight; localRight = worldLeft;
        }
        else if (rot == 270)
        {
            localTop = worldLeft;
            localBottom = worldRight;
            localLeft = worldBottom;
            localRight = worldTop;
        }

        topWall.SetState(localTop);
        bottomWall.SetState(localBottom);
        leftWall.SetState(localLeft);
        rightWall.SetState(localRight);
    }
}

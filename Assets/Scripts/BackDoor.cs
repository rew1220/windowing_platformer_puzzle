using UnityEngine;

public class BackDoor : MonoBehaviour
{
    public GameObject connectedDoor;


    public Vector3 GetConnectedDoorPos()
    {
        return connectedDoor.transform.position;
    }
}

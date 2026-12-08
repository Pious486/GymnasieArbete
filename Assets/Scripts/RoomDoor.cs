
using UnityEngine;
using Assets.Scripts;

public class RoomDoor : MonoBehaviour
{
    public Transform room1;
    public Transform room2;

    private CameraController cameraController;

    private void Start()
    {
        cameraController = Camera.main.GetComponent<CameraController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (cameraController.currentRoom == room1)
        {
            cameraController.ChangeRoom(room2);
        }
        else if (cameraController.currentRoom == room2)
        {
            cameraController.ChangeRoom(room1);
        }
    }
}

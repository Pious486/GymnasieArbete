using UnityEngine;

namespace Assets.Scripts
{
    public class CameraController : MonoBehaviour
    {
        public Transform startingRoom;
        public Transform currentRoom;
        public float transitionSpeed = 5f;

        private Camera cam;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            currentRoom = startingRoom;

            if (currentRoom != null)
            {
                RoomCameraSettings settings =
                    currentRoom.GetComponent<RoomCameraSettings>();

                if (settings != null)
                {
                    cam.orthographicSize = settings.cameraSize;
                }

                transform.position = new Vector3(
                    currentRoom.position.x,
                    currentRoom.position.y,
                    -10f
                );
            }
        }

        private void LateUpdate()
        {
            if (currentRoom == null) return;

            // Flytta kameran till rummets position
            Vector3 targetPosition = new Vector3(
                currentRoom.position.x,
                currentRoom.position.y,
                -10f
            );

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                Time.deltaTime * transitionSpeed
            );

            // Hämta rummets egna kamerainställningar
            RoomCameraSettings settings =
                currentRoom.GetComponent<RoomCameraSettings>();

            if (settings != null)
            {
                cam.orthographicSize = Mathf.Lerp(
                    cam.orthographicSize,
                    settings.cameraSize,
                    Time.deltaTime * transitionSpeed
                );
            }
            else
            {
                Debug.LogError("RoomCameraSettings saknas på " + currentRoom.name);
            }
        }

        public void ChangeRoom(Transform newRoom)
        {
            currentRoom = newRoom;
        }

    }
}
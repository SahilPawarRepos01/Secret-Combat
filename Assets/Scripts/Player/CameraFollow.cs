using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    [SerializeField] private GameObject player;
    [SerializeField] private Transform camera;
    [SerializeField] private float movSpeed = 4;
    [SerializeField] private float minPlayerOffset;
    [SerializeField] private float maxPlayerOffset;

    private void Update()
    {
        // Vector3 cameraFolow = Camera.main.transform.position;
        Vector3 cameraFollow = new Vector3(player.transform.position.x, transform.position.y, 0);

        float distance;
        // camera.transform.position += cameraFollow;
        camera.transform.position += player.transform.position * movSpeed * Time.deltaTime;
    }
}

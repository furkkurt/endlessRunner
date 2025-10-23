using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform player;
    Vector3 offset;

    private void Start() {
        offset = transform.position - player.position;
    }

    private void Update() {
        transform.position = player.position + offset;
    }
    
}

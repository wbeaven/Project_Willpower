using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform player;

    void Start()
    {
        
    }

    void Update()
    {
        transform.position = Vector2.Lerp(transform.position, player.position, Time.deltaTime);
        
    }
}

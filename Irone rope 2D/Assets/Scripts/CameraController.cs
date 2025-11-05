
using UnityEngine;

[ExecuteInEditMode]
public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;
    public Vector2 offset;

    private void Update()
    {
        Vector3 newPos = new Vector3(player.position.x, player.position.y, transform.position.z);
        transform.position = newPos + (Vector3)offset;
    }
}

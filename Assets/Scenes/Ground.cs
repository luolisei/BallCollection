using UnityEngine;

public class DrawGroundBounds : MonoBehaviour
{
    public Vector3 groundScale = new Vector3(5f, 1f, 4f);

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        float width = 10f * groundScale.x;
        float length = 10f * groundScale.z;
        Vector3 size = new Vector3(width, 0.1f, length);
        Gizmos.DrawWireCube(transform.position, size);
    }
}
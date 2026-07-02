using UnityEngine;

public class ColliderAdjustment : MonoBehaviour
{
    private BoxCollider _collider;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider>();
    }
    public void AdjustCollider(Vector3 midpoint, float length)
    {
        _collider.center = midpoint;
        _collider.size = new Vector3(length, _collider.size.y, _collider.size.z);
    }
}

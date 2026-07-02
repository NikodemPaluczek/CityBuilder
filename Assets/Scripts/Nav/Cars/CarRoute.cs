using UnityEngine;

public class CarRoute : MonoBehaviour
{
    [SerializeField] private Transform[] points;

    public Transform[] Points => points;

    public bool IsValid => points != null && points.Length >= 2;

    public Transform StartPoint => points[0];
    
}
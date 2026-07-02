using UnityEngine;

public class CrosswalkPedestrianTrigger : MonoBehaviour
{
    [SerializeField] private IntersectionCrosswalkManager intersectionManager;

    private void Awake()
    {
        if (intersectionManager == null)
            intersectionManager = GetComponentInParent<IntersectionCrosswalkManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Citizen pedestrian = other.GetComponentInParent<Citizen>();

        if (pedestrian == null) return;

        intersectionManager.RegisterPedestrian(pedestrian);
    }

    private void OnTriggerExit(Collider other)
    {
        Citizen pedestrian = other.GetComponentInParent<Citizen>();

        if (pedestrian == null) return;

        intersectionManager.UnregisterPedestrian(pedestrian);
    }
}
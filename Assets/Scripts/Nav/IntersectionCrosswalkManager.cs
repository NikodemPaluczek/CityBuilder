using System.Collections.Generic;
using UnityEngine;

public class IntersectionCrosswalkManager : MonoBehaviour
{
    [SerializeField] private CarBlocker[] carBlockers;

    private readonly List<Citizen> pedestriansOnCrosswalk = new List<Citizen>();

    private void Awake()
    {
        if (carBlockers == null || carBlockers.Length == 0)
            carBlockers = GetComponentsInChildren<CarBlocker>();
    }

    public void RegisterPedestrian(Citizen pedestrian)
    {
        if (pedestrian == null) return;
        if (pedestriansOnCrosswalk.Contains(pedestrian)) return;

        pedestriansOnCrosswalk.Add(pedestrian);
        UpdateCarBlockers();
    }

    public void UnregisterPedestrian(Citizen pedestrian)
    {
        if (pedestrian == null) return;
        if (!pedestriansOnCrosswalk.Contains(pedestrian)) return;

        pedestriansOnCrosswalk.Remove(pedestrian);
        UpdateCarBlockers();
    }

    private void UpdateCarBlockers()
    {
        bool shouldBlockCars = pedestriansOnCrosswalk.Count > 0;

        for (int i = 0; i < carBlockers.Length; i++)
        {
            if (carBlockers[i] == null) continue;

            carBlockers[i].SetBlocking(shouldBlockCars);
        }
    }
}
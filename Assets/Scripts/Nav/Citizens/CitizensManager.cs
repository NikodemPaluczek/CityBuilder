using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CitizensManager : MonoBehaviour
{
    [SerializeField] private Transform[] points;

    [SerializeField] private List<Citizen> agents = new List<Citizen>();
    

    public void AssignNewTarget(Citizen agent)
    {
        if (agent.IsInBuilding) return;

        Transform target = points[Random.Range(0, points.Length)];
        agent.SetTarget(target.position);
    }
    
    public void OnAgentReachedTarget(Citizen agent)
    {
        AssignNewTarget(agent);
    }
}
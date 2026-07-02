using System;
using System.Collections.Generic;
using UnityEngine;

public class RoadBuildManager : MonoBehaviour
{
    [SerializeField] private List<RoadSplineBuilder> roads;
    
    public static Action OnRoadBuilt;

    public void StartBuild()
    {
        foreach (RoadSplineBuilder r in roads)
        {
            r.StartDoTween();
        }
    }
    
}

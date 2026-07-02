using Unity.AI.Navigation;
using UnityEngine;

public class SidewalkSurface : MonoBehaviour
{
    public static SidewalkSurface Instance { get; private set; }
    private NavMeshSurface _navMeshSurface;
    

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        _navMeshSurface = GetComponent<NavMeshSurface>();
    }
    
    private void OnEnable()
    {
        RoadBuildManager.OnRoadBuilt += RebuildNavmesh;
    }

    private void OnDestroy()
    {
        RoadBuildManager.OnRoadBuilt -= RebuildNavmesh;
    }


    public void RebuildNavmesh()
    {
        _navMeshSurface.RemoveData();
        _navMeshSurface.BuildNavMesh();
    }

}

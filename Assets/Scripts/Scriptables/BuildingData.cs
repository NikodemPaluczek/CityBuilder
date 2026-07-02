using UnityEngine;

public abstract class BuildingData : ScriptableObject
{
    public string BuildingName;
    public BuildingDuringPlacement PlacementPrefab;
    public FinishedBuilding FinishedBuildingPrefab;
    public float BuildingTime;
    public int SellPrice;
    public int BuyPrice;
}

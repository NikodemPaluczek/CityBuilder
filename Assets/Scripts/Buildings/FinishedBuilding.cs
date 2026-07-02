using UnityEngine;
using UnityEngine.Serialization;

public abstract class FinishedBuilding : InteractableBase
{

    public BuildingData buildingData;

    public abstract string Stat1 { get; }
    public abstract string Stat2 { get; }

    public virtual void Init(BuildingData data)
    {
        buildingData = data;
    }
    public override void Interact()
    {
        BuildingUI.Instance.OpenUI(this);
    }
}

using UnityEngine;

public class BuildingButton : MonoBehaviour
{
   [SerializeField] private BuildingData buildingType;

    public void Click()
    {
        PlacingBuildingsManager.Instance.ChooseBuilding(buildingType);
    }
}

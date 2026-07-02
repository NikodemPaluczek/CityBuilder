using System;
using UnityEngine;
using System.Collections.Generic;

public class PlacingBuildingsManager : MonoBehaviour
{
    public static PlacingBuildingsManager Instance;

    public static Action OnBuildingPlaced;
    
    [SerializeField] private BuildingData[] buildingsData;
    
    private BuildingData _selectedBuildingData;
    
    private BuildingDuringPlacement _currentBuildingBeingPlaced;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);
    }

    private void OnEnable()
    {
        BuildSwitch.TurnOnBuild += CancelPlacingBuilding;
    }

    private void Update()
    {
        if (_currentBuildingBeingPlaced != null)
        {
            _currentBuildingBeingPlaced.CanPlaceBuilding();

        }
    }
    
    public void ChooseBuilding(BuildingData buildingData)
    {
        if (_currentBuildingBeingPlaced != null)
        {
            Destroy(_currentBuildingBeingPlaced.gameObject);
        }
        
        _selectedBuildingData = buildingData;
        
        _currentBuildingBeingPlaced = Instantiate(_selectedBuildingData.PlacementPrefab, transform.position, transform.rotation);
        _currentBuildingBeingPlaced.Innit(_selectedBuildingData);
    }

    public void CancelPlacingBuilding(bool isOnBuildingMode)
    {
        if (!isOnBuildingMode && _currentBuildingBeingPlaced != null)
        {
            Destroy(_currentBuildingBeingPlaced.gameObject);
        }
    }
}

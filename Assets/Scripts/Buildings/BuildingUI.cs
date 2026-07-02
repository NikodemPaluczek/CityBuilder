using System;
using TMPro;
using UnityEngine;

public class BuildingUI : MonoBehaviour
{
    public static BuildingUI Instance;
    private CanvasGroup _canvasGroup;
    
    private FinishedBuilding _currentBuilding;
    
    [SerializeField] private TextMeshProUGUI buildingName;
    [SerializeField] private TextMeshProUGUI buildingStatistic1;
    [SerializeField] private TextMeshProUGUI buildingStatistic2;
    
    private bool _isOpen = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(this);
        
        _canvasGroup = GetComponent<CanvasGroup>();
        
        CloseUI();
    }

    public void OpenUI(FinishedBuilding building)
    {
        _isOpen = true;
        
        _canvasGroup.alpha = 1f;          
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
        
        _currentBuilding = building;
        buildingName.text = _currentBuilding.buildingData.BuildingName;
        buildingStatistic1.text = _currentBuilding.Stat1;
        buildingStatistic2.text = _currentBuilding.Stat2;
    }

    private void Update()
    {
        if (_isOpen)
        {
            buildingStatistic1.text = _currentBuilding.Stat1;
            buildingStatistic2.text = _currentBuilding.Stat2;
        }
    }
    
    public void CloseUI()
    {
        _isOpen = false;
        
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }
}

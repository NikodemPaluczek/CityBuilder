using System;
using UnityEngine;

public class BuildSwitch : MonoBehaviour
{
    public static BuildSwitch Instance;
    public static Action<bool> TurnOnBuild;
    private bool _isOn = true;

    [SerializeField] private GameObject buildCanvas;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);
    }

    private void OnEnable()
    {
        TurnOnBuild += SwitchCanvas;
    }

    private void Start()
    {
        SwitchBuildingMode();
    }

    public void SwitchBuildingMode()
    {
        _isOn = !_isOn;
        TurnOnBuild(_isOn);
    }

    private void SwitchCanvas(bool isOn)
    {
        buildCanvas.SetActive(isOn);
    }

    
}

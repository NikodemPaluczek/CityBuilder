using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class Residential : FinishedBuilding
{
    private ResidentialData _residentialData;
    private List<Citizen> _residentsToSpawn;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform parent;
    
    private int _spawnedResidents;
    
    private Citizen _currentResident;
    public override string Stat1 => $"Current residents: {_spawnedResidents}/{_residentialData.MaxResidents}";
    public override string Stat2 => $"Newcommers spawnrate: {_residentialData.ResidentsGenerationPerHour} per hour";

    public override void Init(BuildingData data)
    {
        base.Init(data);
        _residentialData = (ResidentialData)data;
        
        _residentsToSpawn = new List<Citizen>(_residentialData.Residents);
        StartCoroutine(SpawnFirstResidents());
    }

    private IEnumerator SpawnFirstResidents()
    {
        for (int i = 0; i < _residentialData.StartingResidents; i++)
        {
            _currentResident = Instantiate(_residentsToSpawn[i], spawnPoint.position, spawnPoint.rotation,
                parent);
            _residentsToSpawn.RemoveAt(i);

            _spawnedResidents++;
            yield return new WaitForSeconds(2f);
        }

        StartCoroutine(SpawnNewResidentsOverTime());
    }

    private IEnumerator SpawnNewResidentsOverTime()
    {
        while (_spawnedResidents < _residentialData.MaxResidents &&
               _residentsToSpawn.Count > 0)
        {
            _currentResident = _residentsToSpawn[0];

            Instantiate(_currentResident, spawnPoint.position, spawnPoint.rotation, parent);

            _residentsToSpawn.RemoveAt(0);
            _spawnedResidents++;

            yield return new WaitForSeconds(_residentialData.ResidentsGenerationPerHour);
        }
    }
    
}

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResidentialData", menuName = "Buildings/Residential")]
public class ResidentialData : BuildingData
{
    public int StartingResidents;
    public int MaxResidents;
    public int ResidentsGenerationPerHour;
    public List<Citizen> Residents;
}
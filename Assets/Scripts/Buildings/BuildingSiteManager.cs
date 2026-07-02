using System.Collections;
using TMPro;
using UnityEngine;

public class BuildingSiteManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    public void Innit(BuildingData buildingData)
    {
        StartCoroutine(BuildingInProgress(buildingData));
    }

    IEnumerator BuildingInProgress(BuildingData buildingData)
    {
        float timeLeft = buildingData.BuildingTime;

        while (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = timeLeft.ToString("F1");
            yield return null;
        }
        
        FinishedBuilding finishedBuilding = Instantiate(buildingData.FinishedBuildingPrefab, transform.position, transform.rotation);
        finishedBuilding.Init(buildingData);
        Destroy(gameObject);
    }
}

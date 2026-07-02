using QuestSystem;
using TMPro;
using UnityEngine;

public class QuestItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleLabel;
    [SerializeField] private ObjectiveItemUI objectiveItemPrefab;
    [SerializeField] private Transform objectivesParent;
    
    public void Init(QuestTemplate quest)
    {
        titleLabel.text = quest.title;

        foreach (QuestObjective objective in quest.objectives)
        {
            ObjectiveItemUI spawnedObjective = Instantiate(objectiveItemPrefab, objectivesParent);
            spawnedObjective.Init(objective);
        }
    }
}

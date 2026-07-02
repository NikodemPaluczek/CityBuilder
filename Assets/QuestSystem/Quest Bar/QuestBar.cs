using System;
using System.Collections.Generic;
using QuestSystem;
using UnityEngine;

public class QuestBar : MonoBehaviour
{
    [SerializeField] private QuestItemUI questItemPrefab;
    [SerializeField] private Transform itemsParent;

    private Dictionary<QuestTemplate, QuestItemUI> spawnedUIs = new();

    private void OnEnable()
    {
        QuestsManager.QuestStarted += OnQuestStarted;

    }

    private void OnDestroy() => QuestsManager.QuestStarted -= OnQuestStarted;

    private void OnQuestStarted(QuestTemplate quest)
    {
        QuestItemUI spawnedQuestItem = Instantiate(questItemPrefab, itemsParent);
        spawnedQuestItem.Init(quest);
        quest.Completed += OnQuestCompleted;
        spawnedUIs.Add(quest, spawnedQuestItem);
    }

    private void OnQuestCompleted(QuestTemplate quest)
    {
        quest.Completed -= OnQuestCompleted;
        Destroy(spawnedUIs[quest].gameObject);
        spawnedUIs.Remove(quest);
    }
}

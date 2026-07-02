 using System;
using QuestSystem;
using TMPro;
using UnityEngine;

public class ObjectiveItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI descriptionLabel;
    [SerializeField] private TextMeshProUGUI progressLabel;

    private QuestObjective _questObjective;
    
    public void Init(QuestObjective objective)
    {
        _questObjective = objective;
        
        descriptionLabel.text = _questObjective.description;
        _questObjective.OnUpdated += OnObjectiveUpdated;
        _questObjective.OnCompleted += OnCompleted;
        
        OnObjectiveUpdated(_questObjective);
    }

    private void OnDestroy()
    {
        _questObjective.OnUpdated -= OnObjectiveUpdated;
        _questObjective.OnCompleted -= OnCompleted;
    }
    
    private void OnObjectiveUpdated(QuestObjective obj)
    {
        progressLabel.text = _questObjective.GetProgressString();
    }

    private void OnCompleted(QuestObjective objective)
    {
        descriptionLabel.fontStyle = FontStyles.Strikethrough;
        descriptionLabel.color = Color.green;
    }
}

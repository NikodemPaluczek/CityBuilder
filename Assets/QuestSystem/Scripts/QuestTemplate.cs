using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuestSystem
{
    [CreateAssetMenu(fileName = "Quest Template", menuName = "Quest System/Quest Template")]
    public class QuestTemplate : ScriptableObject
    {
        public Action<QuestTemplate> Completed;
        public string title;
        public List<QuestObjective> objectives;

        public void Init()
        {
            foreach (var objective in objectives)
                objective.OnCompleted += OnObjectiveCompleted;
        }

        private void Dispose()
        {
            foreach (var objective in objectives)
                objective.OnCompleted -= OnObjectiveCompleted;
        }

        private void OnObjectiveCompleted(QuestObjective data)
        {
            foreach (var objective in objectives)
            {
                if (!objective.IsCompleted)
                    return;
            }
            
            Completed?.Invoke(this);
            Dispose();
        }

        public void Update()
        {
            foreach (QuestObjective objective in objectives)
            {
                if (objective.IsCompleted)
                    continue;
                
                objective.Update();
            }
        }
    }
}

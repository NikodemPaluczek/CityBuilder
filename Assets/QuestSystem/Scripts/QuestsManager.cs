using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuestSystem
{
    public class QuestsManager : MonoBehaviour
    {
        public static QuestsManager Instance { get; private set; }
        public static Action<QuestTemplate> QuestStarted;
        
        public QuestTemplate[] presetQuests;

        private List<QuestTemplate> _currentQuests = new();
        
        private int _currentQuestIndex = 0;
        

        private void Awake() => Instance = this;
        private void Start()
        {
            StartQuest(presetQuests[_currentQuestIndex]);
        }

        public void StartQuest(QuestTemplate quest)
        {
            quest = Instantiate(quest);

            for (var index = 0; index < quest.objectives.Count; index++)
            {
                quest.objectives[index] = Instantiate(quest.objectives[index]);
                var objective = quest.objectives[index];
                objective.Subscribe();
            }
            
            _currentQuests.Add(quest);
            QuestStarted?.Invoke(quest);
            quest.Completed += OnQuestCompleted;
            quest.Init();
        }
        private void StartNextQuest()
        {
            _currentQuestIndex++;

            if (_currentQuestIndex >= presetQuests.Length)
                return;

            StartQuest(presetQuests[_currentQuestIndex]);
        }
        
        private void OnQuestCompleted(QuestTemplate quest)
        {
            quest.Completed -= OnQuestCompleted;
            _currentQuests.Remove(quest);

            StartNextQuest();
        }

        private void Update()
        {
            foreach (QuestTemplate quest in new List<QuestTemplate>(_currentQuests))
            {
                quest.Update();
            }
        }
    }
}
using System;
using UnityEngine;

namespace QuestSystem
{
    public abstract class QuestObjective : ScriptableObject
    {
        public Action<QuestObjective> OnUpdated;
        public Action<QuestObjective> OnCompleted;

        [SerializeField] private bool isCompleted;
        public bool IsCompleted
        {
            get => isCompleted;
            protected set
            {
                isCompleted = value;
                OnCompleted?.Invoke(this);
            }
        }

        public string description;


        public abstract string GetProgressString();
        public virtual void Subscribe()
        {
            Debug.Log("Quest Objective Subscribed");
        }

        public virtual void Update()
        {
            
        }

        public virtual void Unsubscribe()
        {
            Debug.Log("Quest Objective Unsubscribed");
        }

        [ContextMenu("Reset Complete State")]
        private void ResetCompletion()
        {
            IsCompleted = false;
        }
    }
}
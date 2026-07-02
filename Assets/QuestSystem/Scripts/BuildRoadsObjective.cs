using UnityEngine;

namespace QuestSystem
{
    [CreateAssetMenu(fileName = "Build Roads Objective", menuName = "Quest System/Build Roads Objective")]
    public class BuildRoadsObjective : QuestObjective
    {
        
        public override string GetProgressString() => "";

        public override void Subscribe()
        {
            base.Subscribe();
            RoadBuildManager.OnRoadBuilt += OnRoadBuilt;
        }
        
        public override void Unsubscribe()
        {
            base.Unsubscribe();
            RoadBuildManager.OnRoadBuilt -= OnRoadBuilt;
        }

        public void OnRoadBuilt()
        {
            IsCompleted = true;
            Debug.Log("Road Built!");
            Unsubscribe();
        }
    }
}
using UnityEngine;

namespace QuestSystem
{
    [CreateAssetMenu(fileName = "Build Building Objective", menuName = "Quest System/Build Building Objective")]
    public class BuildBuildingObjective : QuestObjective
    {
        
        public override string GetProgressString() => "";

        public override void Subscribe()
        {
            base.Subscribe();
            PlacingBuildingsManager.OnBuildingPlaced += OnBuildingBuilt;
        }
        
        public override void Unsubscribe()
        {
            base.Unsubscribe();
            PlacingBuildingsManager.OnBuildingPlaced -= OnBuildingBuilt;
        }

        public void OnBuildingBuilt()
        {
            IsCompleted = true;
            Debug.Log("Bank Built");
            Unsubscribe();
        }
    }
}
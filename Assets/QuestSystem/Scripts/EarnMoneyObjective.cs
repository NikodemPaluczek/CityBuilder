using UnityEngine;

namespace QuestSystem
{
    [CreateAssetMenu(fileName = "Earn Money Objective", menuName = "Quest System/Earn Money Objective")]
    public class EarnMoneyObjective : QuestObjective
    {
        public int moneyToEarn;

        private int _moneyEarned = 0;

        public override string GetProgressString() => $"{_moneyEarned}/{moneyToEarn}";

        public override void Update()
        {
            base.Update();
            _moneyEarned = MoneyManager.Instance.moneyAmount;
            OnUpdated?.Invoke(this);
            if (_moneyEarned >= moneyToEarn)
                IsCompleted = true;
        }
    }
}
using System;
using System.Collections;
using UnityEngine;

public class Bank : FinishedBuilding
{
    private BankData _bankData;
    private int _moneyGenerated;
    
    public override string Stat1 => "Income per Minute: " + _bankData.incomePerMinute.ToString();
    public override string Stat2 => "Money generated: " + _moneyGenerated.ToString();

    public override void Init(BuildingData data)
    {
        base.Init(data);
        _bankData = (BankData)data;
    }

    private void OnEnable()
    {
        StartCoroutine(UpdateMoney());
    }

    IEnumerator UpdateMoney()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            MoneyManager.Instance.moneyAmount += _bankData.incomePerMinute;
            _moneyGenerated += _bankData.incomePerMinute;
        }
    }
}

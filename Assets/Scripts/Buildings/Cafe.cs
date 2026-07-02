using System.Collections;
using UnityEngine;

public class Cafe : FinishedBuilding
{
    private CafeData _cafeData;

    [SerializeField] private Transform insidePoint;
    [SerializeField] private Transform exitPoint;

    [SerializeField] private float minCustomerServiceTime = 10f;
    [SerializeField] private float maxCustomerServiceTime = 15f;
    [SerializeField] private float customerReenterCooldown = 5f;

    [Range(0f, 1f)]
    [SerializeField] private float customerEnterChance = 0.4f;

    private int _moneyGenerated;

    public override string Stat1 => $"Money per customer: {_cafeData.incomePerCustomer}";
    public override string Stat2 => $"Money generated: {_moneyGenerated}";

    public override void Init(BuildingData data)
    {
        base.Init(data);
        _cafeData = (CafeData)data;
    }

    public void ManageCustomer(Citizen customer)
    {
        if (customer.IsInBuilding) return;
        if (!customer.CanEnterCafe) return;

        bool shouldEnter = Random.value <= customerEnterChance;

        if (!shouldEnter)
        {
            customer.StartCafeCooldown(customerReenterCooldown);
            return;
        }

        StartCoroutine(ServeCustomer(customer));
    }

    private IEnumerator ServeCustomer(Citizen customer)
    {
        customer.EnterBuilding(insidePoint.position);

        float serviceTime = Random.Range(minCustomerServiceTime, maxCustomerServiceTime);
        yield return new WaitForSeconds(serviceTime);

        MoneyManager.Instance.moneyAmount += _cafeData.incomePerCustomer;
        _moneyGenerated += _cafeData.incomePerCustomer;

        customer.ExitBuilding(exitPoint.position, customerReenterCooldown);
    }
}
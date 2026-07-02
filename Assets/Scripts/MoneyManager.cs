using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance {get; private set;}

    public int moneyAmount;

    [SerializeField] private TextMeshProUGUI moneyText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        moneyText.text = $"Money: {moneyAmount}";
    }

    private void Update()
    {
        moneyText.text = $"Money: {moneyAmount}";
    }
    
}
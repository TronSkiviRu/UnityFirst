using System.Collections;
using System.Collections.Generic;
using TMPro; // для работы с текст мешь про и влияния на него
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public int NumberOfCoins;
    [SerializeField] TextMeshProUGUI _text; // потребует ссылку на текст в редакторе

    private void Start()
    {
        NumberOfCoins = Progress.Instance.Coins;
        _text.text = NumberOfCoins.ToString();
    }

    public void AddOne()
    {
        NumberOfCoins += 1;
        _text.text = NumberOfCoins.ToString();
    }
    public void SaveToProgress()
    {
        Progress.Instance.Coins = NumberOfCoins;
    }
    public void SpendMoney(int value)
    {
        NumberOfCoins -= value;
        _text.text = NumberOfCoins.ToString();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [SerializeField] CoinManager _coinManager;
    PlayerModifier _playerModifier;

    private void Start()
    {
        _playerModifier = FindAnyObjectByType<PlayerModifier>(); // о боже, зачем...
    }

    public void BuyWidth()
    {

        if (_coinManager.NumberOfCoins >= 5)
        {
            _coinManager.SpendMoney(5);
            Progress.Instance.Coins = _coinManager.NumberOfCoins;
            Progress.Instance.Width += 20;
            _playerModifier.SetWidth(Progress.Instance.Width);
        }
    }
    public void BuyHeight()
    {
        if (_coinManager.NumberOfCoins >= 5)
        {
            _coinManager.SpendMoney(5);
            Progress.Instance.Coins = _coinManager.NumberOfCoins;
            Progress.Instance.Height += 20;
            _playerModifier.SetHeight(Progress.Instance.Height);
        }
    }
}

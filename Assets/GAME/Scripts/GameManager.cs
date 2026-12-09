using System;
using UnityEngine;


// Le GameManager tient les comptes de la ville. Pour commencer : l'argent.
public class GameManager : MonoBehaviour
{
    [Header("Économie")]
    [SerializeField] private int _startMoney = 5000;
    private int _money;
    
    public event Action OnStatsChanged;
    private void Awake()
    {
        _money = _startMoney;
    }
    public int GetMoney()
    {
        return _money;
    }
    public void SetMoney(int money)
    {
        _money = money;
        OnStatsChanged?.Invoke();
    }
    // Renvoie true si on a payé, false si on n'avait pas assez d'argent
    public bool TrySpend(int cost)
    {
        if (_money < cost)
            return false;
        SetMoney(_money - cost);
        return true;
    }
    public void AddMoney(int amount)
    {
        SetMoney(_money + amount);
    }
}

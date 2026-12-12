using System;
using UnityEngine;


// Le GameManager tient les comptes de la ville : l'argent, les habitants, les emplois et les mois qui passent.
public class GameManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GridManager _grid;
    [Header("Économie")]
    [SerializeField] private int _startMoney = 5000;
    [Tooltip("Durée d'un mois de jeu, en secondes (à vitesse x1)")]
    [SerializeField] private float _monthDuration = 5f;
    private int _money;
    private int _population;
    private int _jobs;
    private int _month = 1;
    private int _lastIncome;
    private float _monthTimer;
    
    public event Action OnStatsChanged;
    private void Awake()
    {
        _money = _startMoney;
    }
    
    private void Start()
    {
        RefreshStats();
    }
    private void Update()
    {
        // Time.deltaTime suit la vitesse du jeu : x2 = les mois passent deux fois plus vite, pause = plus rien
        _monthTimer += Time.deltaTime;
        if (_monthTimer >= _monthDuration)
        {
            _monthTimer -= _monthDuration;
            PassMonth();
        }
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
    
    public int GetPopulation()
    {
        return _population;
    }
    public int GetJobs()
    {
        return _jobs;
    }
    public int GetMonth()
    {
        return _month;
    }
    public void SetMonth(int month)
    {
        _month = month;
        OnStatsChanged?.Invoke();
    }
    public int GetLastIncome()
    {
        return _lastIncome;
    }
    public float GetWorkerRatio()
    {
        if (_jobs == 0)
        {
            return 0f;
        }
        return Mathf.Min(1f, (float)_population / _jobs);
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
    // Recompte les habitants et les emplois de toute la ville
    public void RefreshStats()
    {
        _population = 0;
        _jobs = 0;
        foreach (Building building in _grid.GetBuildings())
        {
            _population += building.GetResidents();
            _jobs += building.GetJobs();
        }
        // "?." : on n'appelle l'événement que si quelqu'un s'y est abonné
        OnStatsChanged?.Invoke();
    }
    // Les comptes du mois : chaque bâtiment dit ce qu'il rapporte (ou coûte)
    private void PassMonth()
    {
        int income = 0;
        foreach (Building building in _grid.GetBuildings())
        {
            income += building.ComputeIncome(this);
        }
        _lastIncome = income;
        _month++;
        AddMoney(income);
    }
}

using TMPro;
using UnityEngine;

public class Hud : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameManager _gameManager;
    [Header("Textes")]
    [SerializeField] private TMP_Text _moneyText;
    private void OnEnable()
    {
        _gameManager.OnStatsChanged += RefreshStats;
    }
    private void OnDisable()
    {
        _gameManager.OnStatsChanged -= RefreshStats;
    }
    private void Start()
    {
        RefreshStats();
    }
    private void RefreshStats()
    {
        _moneyText.text = _gameManager.GetMoney() + " $";
    }
}

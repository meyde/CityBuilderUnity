using TMPro;
using UnityEngine;

// Les textes du haut de l'écran : argent, revenu du mois, habitants, emplois et mois.
// Ils se mettent à jour quand le GameManager prévient qu'une valeur a changé.
public class Hud : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameManager _gameManager;
    [Header("Textes")]
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _incomeText;
    [SerializeField] private TMP_Text _populationText;
    [SerializeField] private TMP_Text _jobsText;
    [SerializeField] private TMP_Text _monthText;
    [Header("Couleurs")]
    [SerializeField] private Color _positiveColor = new Color(0.25f, 0.7f, 0.3f);
    [SerializeField] private Color _negativeColor = new Color(0.85f, 0.25f, 0.2f);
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
        _populationText.text = "Habitants : " + _gameManager.GetPopulation();
        _jobsText.text = "Emplois : " + _gameManager.GetJobs();
        _monthText.text = "Mois " + _gameManager.GetMonth();
        int income = _gameManager.GetLastIncome();
        if (income >= 0)
        {
            _incomeText.text = "+" + income + " $ / mois";
            _incomeText.color = _positiveColor;
        }
        else
        {
            _incomeText.text = income + " $ / mois";
            _incomeText.color = _negativeColor;
        }
    }
}

using UnityEngine;


// La fiche d'un type de bâtiment : un fichier dans le projet (ScriptableObject), pas un objet de la scène.
// On en crée une par bâtiment : clic droit dans le Project > Create > City Builder > Building Data.
[CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/BuildingData")]
public class BuildingData : ScriptableObject
{
    [Header("Affichage")]
    [SerializeField] private string _displayName = "Bâtiment";
    [SerializeField] private Sprite _icon;
    [SerializeField] private Building _prefab;
    [Header("Argent")]
    [SerializeField] private int _cost = 100;
    [Tooltip("Ce que le bâtiment coûte chaque mois")]
    [SerializeField] private int _upkeep = 2;
    [Tooltip("Maison : impôt par habitant. Commerce et usine : revenu par mois")]
    [SerializeField] private int _income = 0;
    [Header("Ville")]
    [Tooltip("Habitants d'une maison au niveau 1")]
    [SerializeField] private int _residents = 0;
    [SerializeField] private int _jobs = 0;
    public string GetDisplayName()
    {
        return _displayName;
    }
    public Sprite GetIcon()
    {
        return _icon;
    }
    public Building GetPrefab()
    {
        return _prefab;
    }
    public int GetCost()
    {
        return _cost;
    }
    public int GetUpkeep()
    {
        return _upkeep;
    }
    public int GetIncome()
    {
        return _income;
    }
    public int GetResidents()
    {
        return _residents;
    }
    public int GetJobs()
    {
        return _jobs;
    }
}

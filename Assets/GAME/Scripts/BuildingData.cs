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
}

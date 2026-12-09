using UnityEngine;
// La barre de construction : elle crée un bouton par bâtiment de la liste.
// Pour ajouter un bâtiment au jeu, il suffit d'ajouter sa fiche (BuildingData) dans la liste.
public class BuildMenu : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private BuildManager _buildManager;
    [SerializeField] private BuildButton _buttonPrefab;
    [Tooltip("L'objet qui range les boutons (avec un Horizontal Layout Group)")]
    [SerializeField] private Transform _buttonsParent;
    [Header("Bâtiments en vente")]
    [SerializeField] private BuildingData[] _buildings;
    private void Start()
    {
        foreach (BuildingData data in _buildings)
        {
            BuildButton button = Instantiate(_buttonPrefab, _buttonsParent);
            button.Setup(data, _buildManager);
        }
    }
}
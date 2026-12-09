using TMPro;
using UnityEngine;
using UnityEngine.UI;
// Un bouton de la barre de construction. Ce script va sur le prefab du bouton : il remplit ses propres textes.
public class BuildButton : MonoBehaviour
{
    [Header("Éléments du bouton")]
    [SerializeField] private Button _button;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _costText;
    private BuildingData _data;
    private BuildManager _buildManager;
    // Appelée par le BuildMenu juste après avoir créé le bouton
    public void Setup(BuildingData data, BuildManager buildManager)
    {
        _data = data;
        _buildManager = buildManager;
        _nameText.text = data.GetDisplayName();
        _costText.text = data.GetCost() + " $";
        _iconImage.sprite = data.GetIcon();
        _iconImage.enabled = data.GetIcon() != null;
        // Le bouton est créé par le code : on branche son clic par le code, pas dans l'Inspector
        _button.onClick.AddListener(OnClick);
    }
    private void OnClick()
    {
        AudioManager.GetInstance().PlayClick();
        _buildManager.SelectBuilding(_data);
    }
}
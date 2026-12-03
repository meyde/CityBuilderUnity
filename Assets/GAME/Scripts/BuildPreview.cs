using UnityEngine;
using UnityEngine.Rendering;


// L'aperçu du bâtiment à poser : une copie transparente qui suit la souris, verte si on peut construire, rouge sinon.
// Une plaque (CellMarker), enfant de cet objet, montre aussi la case visée, même en mode bulldozer.
public class BuildPreview : MonoBehaviour
{
    [Header("Matériaux transparents")]
    [SerializeField] private Material _validMaterial;
    [SerializeField] private Material _invalidMaterial;
    
    private GameObject _ghost;
    private BuildingData _ghostData;
    
    private bool _isValid;
    private void Start()
    {
        SetVisible(false);
        ApplyMaterial(_validMaterial);
        _isValid = true;
    }
    public void SetData(BuildingData data)
    {
        if (data == _ghostData)
            return;
        if (_ghost != null)
            Destroy(_ghost);
        _ghostData = data;
        if (data == null)
            return;
        _ghost = Instantiate(data.GetPrefab().gameObject, transform);
        _ghost.transform.localPosition = Vector3.zero;
        // La copie ne doit rien faire : on retire ses scripts (la maison, la route...)
        foreach (Building building in _ghost.GetComponentsInChildren<Building>())
            Destroy(building);
        if (_isValid)
            ApplyMaterial(_validMaterial);
        else
            ApplyMaterial(_invalidMaterial);
    }
    public void SetVisible(bool isVisible)
    {
        gameObject.SetActive(isVisible);
    }
    public void SetPosition(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        if (_ghost != null)
            _ghost.transform.rotation = rotation;
    }
    public void SetValid(bool isValid)
    {

        if (isValid == _isValid)
            return;
        _isValid = isValid;
        if (isValid)
            ApplyMaterial(_validMaterial);
        else
            ApplyMaterial(_invalidMaterial);
    }

    
    private void ApplyMaterial(Material material)
    {
        foreach (Renderer meshRenderer in GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = new Material[meshRenderer.sharedMaterials.Length];
            for (int i = 0; i < materials.Length; i++)
                materials[i] = material;
            meshRenderer.sharedMaterials = materials;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}

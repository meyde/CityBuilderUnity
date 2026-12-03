using UnityEngine;
using UnityEngine.InputSystem;


// Construire et détruire à la souris. Clic gauche : poser ou détruire. R : tourner. B : bulldozer.
public class BuildManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GridManager _grid;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private BuildPreview _preview;
    [SerializeField] private Camera _camera;
    [Tooltip("Le parent des bâtiments posés, pour garder la Hierarchy rangée")]
    [SerializeField] private Transform _buildingsParent;
    
    [Header("Réglages")]
    [Tooltip("Part du prix rendue quand on détruit un bâtiment")]
    [Range(0f, 1f)]
    [SerializeField] private float _refundRatio = 0.5f;
    
    [Header("Ce qu'on construit")]
    [Tooltip("En attendant la barre de construction du module 6 : la fiche du seul bâtiment qu'on pose")]
    [SerializeField] private BuildingData _data;
    
    private bool _isBulldozing;
    private int _rotationSteps;
    
    private readonly Vector2Int _noCell = new Vector2Int(-1, -1);
    
    
    
    private void Start()
    {
        _preview.SetData(_data);
    }
    
    private void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        
        if (mouse == null || keyboard == null)
            return;
        
        if (keyboard.bKey.wasPressedThisFrame)
        {
            _isBulldozing = !_isBulldozing;
            if (_isBulldozing)
                _preview.SetData(null);
            else
                _preview.SetData(_data);
        }
        
        if (keyboard.rKey.wasPressedThisFrame)
            _rotationSteps = (_rotationSteps + 1) % 4;
            
        Vector2Int cell = GetMouseCell();
        if (!_grid.IsInside(cell))
        {
            _preview.SetVisible(false);
            return;
        }
        UpdatePreview(cell);
        
        if (mouse.leftButton.wasPressedThisFrame)
            if (_isBulldozing)
                Demolish(cell);
            else
                Place(cell);
    }
    private void Place(Vector2Int cell)
    {
        if (!_grid.IsFree(cell))
            return;
        
        if (!_gameManager.TrySpend(_data.GetCost()))
            return;
        Building building = Instantiate(_data.GetPrefab(), _grid.CellToWorld(cell), GetRotation(), _buildingsParent);
        building.Init(_data, _grid, cell);
        _grid.SetBuilding(cell, building);
    }
    
    private void UpdatePreview(Vector2Int cell)
    {
        bool canAct;
        if (_isBulldozing)
            canAct = _grid.GetBuilding(cell) != null;
        else
            canAct = _grid.IsFree(cell) && _gameManager.GetMoney() >= _data.GetCost();
        _preview.SetVisible(true);
        _preview.SetPosition(_grid.CellToWorld(cell), GetRotation());
        _preview.SetValid(canAct);
    }
    
    private void Demolish(Vector2Int cell)
    {
        Building building = _grid.GetBuilding(cell);
        if (building == null)
        {
            return;
        }
        int refund = Mathf.RoundToInt(building.GetData().GetCost() * _refundRatio);
        _grid.RemoveBuilding(cell);
        Destroy(building.gameObject);
        _gameManager.AddMoney(refund);
    }
    // On lance un rayon depuis la caméra, à travers la souris, jusqu'au sol (un plan horizontal à la hauteur de la grille)
    private Vector2Int GetMouseCell()
    {
        Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane ground = new Plane(Vector3.up, _grid.transform.position);
        if (ground.Raycast(ray, out float distance))
            return _grid.WorldToCell(ray.GetPoint(distance));
        
        return _noCell;
    }
    
    private Quaternion GetRotation()
    {
        return Quaternion.Euler(0f, _rotationSteps * 90f, 0f);
    }
}

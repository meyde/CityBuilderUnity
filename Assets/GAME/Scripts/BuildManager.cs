using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


// Construire et détruire à la souris.
// Clic gauche : poser (on peut glisser pour en poser plusieurs). R : tourner. Clic droit : annuler.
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
    
    private BuildingData _selectedData;
    private bool _isBulldozing;
    private int _rotationSteps;
    
    private Vector2Int _lastActionCell;
    private readonly Vector2Int _noCell = new Vector2Int(-1, -1);
    
    
    private void Awake()
    {
        _lastActionCell = _noCell;
    }
    
    public void SelectBuilding(BuildingData data)
    {
        _selectedData = data;
        _isBulldozing = false;
        _preview.SetData(data);
    }
    // Appelée par le bouton bulldozer
    public void SelectBulldozer()
    {
        _selectedData = null;
        _isBulldozing = true;
        _preview.SetData(null);
    }
    public void CancelSelection()
    {
        _selectedData = null;
        _isBulldozing = false;
        _preview.SetData(null);
        _preview.SetVisible(false);
    }
    
    private void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        
        if (mouse == null || keyboard == null)
            return;
        
        if (_selectedData == null && !_isBulldozing)
        {
            return;
        }
        if (mouse.rightButton.wasPressedThisFrame)
        {
            CancelSelection();
            return;
        }
        
        if (keyboard.rKey.wasPressedThisFrame)
            _rotationSteps = (_rotationSteps + 1) % 4;
        if (!mouse.leftButton.isPressed)
            _lastActionCell = _noCell;
        
        if (IsPointerOverUI())
        {
            _preview.SetVisible(false);
            return;
        }
        
        Vector2Int cell = GetMouseCell();
        if (!_grid.IsInside(cell))
        {
            _preview.SetVisible(false);
            return;
        }
        UpdatePreview(cell);

        if (mouse.leftButton.isPressed && cell != _lastActionCell)
        {
            _lastActionCell = cell;
            if (_isBulldozing)
                Demolish(cell);
            else
                Place(cell);
        }
    }
    private void Place(Vector2Int cell)
    {
        if (!_grid.IsFree(cell))
            return;
        
        if (!_gameManager.TrySpend(_selectedData.GetCost()))
        {
            AudioManager.GetInstance().PlayError();
            return;
        }
        Building building = Instantiate(_selectedData.GetPrefab(), _grid.CellToWorld(cell), GetRotation(), _buildingsParent);
        building.Init(_selectedData, _grid, cell);
        _grid.SetBuilding(cell, building);
        _grid.RefreshAround(cell);
        _gameManager.RefreshStats();
        AudioManager.GetInstance().PlayBuild();
    }
    
    private void UpdatePreview(Vector2Int cell)
    {
        bool canAct;
        if (_isBulldozing)
            canAct = _grid.GetBuilding(cell) != null;
        else
            canAct = _grid.IsFree(cell) && _gameManager.GetMoney() >= _selectedData.GetCost();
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
        _grid.RefreshAround(cell);
        _gameManager.AddMoney(refund);
        _gameManager.RefreshStats();
        AudioManager.GetInstance().PlayDemolish();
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
    
    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
    
    private Quaternion GetRotation()
    {
        return Quaternion.Euler(0f, _rotationSteps * 90f, 0f);
    }
}

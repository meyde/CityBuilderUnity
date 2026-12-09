using System.Collections.Generic;
using UnityEngine;



// La grille de la ville : elle découpe le sol en cases et retient ce qui est construit sur chacune.
// Le coin en bas à gauche de la grille est la position de ce GameObject.
public class GridManager : MonoBehaviour
{
    [Header("Taille de la grille")]
    [SerializeField] private int _width = 40;
    [SerializeField] private int _height = 40;
    [SerializeField] private float _cellSize = 1f;
    
    [Header("Affichage dans la vue Scene")]
    [SerializeField] private Color _gizmoColor = new Color(1f, 1f, 1f, 0.25f);

    private Building[,] _cells;
    
    private List<Building> _buildings = new List<Building>();
    
    private void Awake()
    {
        _cells = new Building[_width, _height];
    }
    public float GetCelleSize()
    {
        return _cellSize;
    }
    
    public List<Building> GetBuildings()
    {
        return _buildings;
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;
        int x = Mathf.FloorToInt(localPosition.x / _cellSize);
        int y = Mathf.FloorToInt(localPosition.z / _cellSize);
        return new Vector2Int(x, y);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        float x = (cell.x + 0.5f) * _cellSize;
        float z = (cell.y + 0.5f) * _cellSize;
        return transform.position + new Vector3(x, 0f, z);
    }
    
    public Vector3 GetWorldMin()
    {
        return transform.position;
    }
    
    public Vector3 GetWorldMax()
    {
        return transform.position + new Vector3(_width * _cellSize, 0f, _height * _cellSize);
    }
    
    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < _width && cell.y >= 0 && cell.y < _height;
    }
    
    public bool IsFree(Vector2Int cell)
    {
        return IsInside(cell) && _cells[cell.x, cell.y] == null;
    }
    
    public Building GetBuilding(Vector2Int cell)
    {
        if (!IsInside(cell))
            return null;
        
        return _cells[cell.x, cell.y];
    }
    public void SetBuilding(Vector2Int cell, Building building)
    {
        _cells[cell.x, cell.y] = building;
        _buildings.Add(building);
    }
    public void RemoveBuilding(Vector2Int cell)
    {
        Building building = GetBuilding(cell);
        if (building == null)
            return;
        _cells[cell.x, cell.y] = null;
        _buildings.Remove(building);
    }
    public Building GetNeighbor(Vector2Int cell, Direction direction)
    {
        return GetBuilding(cell + DirectionUtils.ToOffset(direction));
    }
    
    public void RefreshAround(Vector2Int cell)
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Building building = GetBuilding(cell + new Vector2Int(x, y));
                if (building != null)
                {
                    building.OnNeighborChanged();
                }
            }
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = _gizmoColor;
        Vector3 origin = transform.position;
        for (int x = 0; x <= _width; x++)
        {
            Vector3 start = origin + new Vector3(x * _cellSize, 0f, 0f);
            Vector3 end = start + new Vector3(0f, 0f, _height * _cellSize);
            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= _height; y++)
        {
            Vector3 start = origin + new Vector3(0f, 0f, y * _cellSize);
            Vector3 end = start + new Vector3(_width * _cellSize, 0f, 0f);
            Gizmos.DrawLine(start, end);
        }
    }
}

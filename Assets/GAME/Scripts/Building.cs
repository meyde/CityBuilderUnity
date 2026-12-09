using UnityEngine;


// Un bâtiment posé sur la grille : il retient sa fiche (BuildingData) et sa case.
public class Building : MonoBehaviour
{
    private BuildingData _data;
    private GridManager _grid;
    private Vector2Int _cell;
    
    public void Init(BuildingData data, GridManager grid, Vector2Int cell)
    {
        _data = data;
        _grid = grid;
        _cell = cell;
    }
    public BuildingData GetData()
    {
        return _data;
    }
    public Vector2Int GetCell()
    {
        return _cell;
    }
    
    protected GridManager GetGrid()
    {
        return _grid;
    }
    public virtual void OnNeighborChanged()
    {
    }
}

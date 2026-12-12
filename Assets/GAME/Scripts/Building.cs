using UnityEngine;


// Un bâtiment posé sur la grille. C'est le parent de House, Shop, Factory et Road :
// chacun redéfinit (override) ce qui le rend différent.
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
    // La première route collée au bâtiment, ou null s'il n'y en a pas
    public Road GetAdjacentRoad()
    {
        for (int i = 0; i < 4; i++)
        {
            // "as Road" : si le voisin est une route on la récupère, sinon on obtient null
            Road road = _grid.GetNeighbor(_cell, (Direction)i) as Road;
            if (road != null)
            {
                return road;
            }
        }
        return null;
    }
    public bool IsConnectedToRoad()
    {
        return GetAdjacentRoad() != null;
    }
    // "virtual" : les enfants peuvent remplacer ces fonctions avec "override".
    // Par défaut, un bâtiment n'a ni habitants ni emplois, et coûte son entretien.
    public virtual int GetResidents()
    {
        return 0;
    }
    public virtual int GetJobs()
    {
        return 0;
    }
    // L'argent que le bâtiment rapporte (ou coûte, si c'est négatif) ce mois-ci
    public virtual int ComputeIncome(GameManager gameManager)
    {
        return -_data.GetUpkeep();
    }
    public virtual void OnNeighborChanged()
    {
    }
}

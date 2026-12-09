using UnityEngine;

public class Road : Building
{
    [Header("Modèles (enfants du prefab)")]
    [Tooltip("Relie le nord et le sud")]
    [SerializeField] private GameObject _straightModel;
    [Tooltip("Relie le nord et l'est")]
    [SerializeField] private GameObject _bendModel;
    [Tooltip("Relie le nord, l'est et le sud")]
    [SerializeField] private GameObject _junctionModel;
    [Tooltip("Relie les quatre côtés")]
    [SerializeField] private GameObject _crossroadModel;
    [Tooltip("Ouverte seulement vers le nord")]
    [SerializeField] private GameObject _endModel;
    public override void OnNeighborChanged()
    {
        RefreshModel();
    }
    // Y a-t-il une route sur la case voisine dans cette direction ?
    public bool HasRoad(Direction direction)
    {
        return GetGrid().GetNeighbor(GetCell(), direction) is Road;
    }
    public int CountRoads()
    {
        int count = 0;
        for (int i = 0; i < 4; i++)
        {
            if (HasRoad((Direction)i))
            {
                count++;
            }
        }
        return count;
    }
    // Choisit le modèle et son orientation selon les routes voisines
    private void RefreshModel()
    {
        int count = CountRoads();

        switch (count)
        {
            case 4: 
                ShowModel(_crossroadModel, Direction.North);
                break;
            case 3:
                Direction missing = FindDirection(false);
                ShowModel(_junctionModel, DirectionUtils.Next(missing));
                break;
            case 2:
                if (HasRoad(Direction.North) && HasRoad(Direction.South))
                {
                    ShowModel(_straightModel, Direction.North);
                }
                else if (HasRoad(Direction.East) && HasRoad(Direction.West))
                {
                    ShowModel(_straightModel, Direction.East);
                }
                else
                {
                    ShowModel(_bendModel, FindBendDirection());
                }
                break;
            case 1:
                ShowModel(_endModel, FindDirection(true));
                break;
            default:
                ShowModel(_endModel, Direction.North);
                break;
        }
        
    }
    // La première direction qui a (hasRoad = true) ou n'a pas (hasRoad = false) de route
    private Direction FindDirection(bool hasRoad)
    {
        for (int i = 0; i < 4; i++)
        {
            if (HasRoad((Direction)i) == hasRoad)
            {
                return (Direction)i;
            }
        }
        return Direction.North;
    }
    // Le virage relie deux côtés qui se suivent : nord+est, est+sud, sud+ouest ou ouest+nord.
    // On renvoie le premier des deux, c'est l'orientation à donner au modèle.
    private Direction FindBendDirection()
    {
        for (int i = 0; i < 4; i++)
        {
            Direction direction = (Direction)i;
            if (HasRoad(direction) && HasRoad(DirectionUtils.Next(direction)))
            {
                return direction;
            }
        }
        return Direction.North;
    }
    // Affiche un seul modèle et le tourne. On règle sa rotation dans le monde (rotation, pas localRotation)
    // pour que la route ignore la rotation choisie par le joueur avec R.
    private void ShowModel(GameObject model, Direction facing)
    {
        GameObject[] allModels = { _straightModel, _bendModel, _junctionModel, _crossroadModel, _endModel };
        foreach (GameObject current in allModels)
        {
            current.SetActive(current == model);
        }
        model.transform.rotation = Quaternion.Euler(0f, DirectionUtils.ToAngle(facing), 0f);
    }
}

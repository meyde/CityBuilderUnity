using System.Collections.Generic;
using UnityEngine;
// Le réseau routier : trouver un chemin de route en route, puis le transformer en points à suivre.
public class RoadNetwork : MonoBehaviour
{
    [SerializeField] private GridManager _grid;
    // Recherche en largeur (BFS) : on explore les routes "en vagues" autour du départ,
    // une case plus loin à chaque vague. La première fois qu'on touche l'arrivée, c'est par le plus court chemin.
    // Renvoie la liste des cases du départ à l'arrivée, ou une liste vide s'il n'y a pas de chemin.
    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        if (!IsRoad(start) || !IsRoad(goal))
        {
            return path;
        }
        // Les cases à explorer, dans l'ordre où on les a découvertes (premier arrivé, premier servi)
        Queue<Vector2Int> toVisit = new Queue<Vector2Int>();
        // Pour chaque case découverte : la case d'où on venait. Sert aussi à savoir si on l'a déjà vue.
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        toVisit.Enqueue(start);
        cameFrom[start] = start;
        while (toVisit.Count > 0)
        {
            Vector2Int current = toVisit.Dequeue();
            if (current == goal)
            {
                break;
            }
            for (int i = 0; i < 4; i++)
            {
                Vector2Int next = current + DirectionUtils.ToOffset((Direction)i);
                if (IsRoad(next) && !cameFrom.ContainsKey(next))
                {
                    cameFrom[next] = current;
                    toVisit.Enqueue(next);
                }
            }
        }
        // L'arrivée n'a jamais été découverte : les deux routes ne sont pas reliées
        if (!cameFrom.ContainsKey(goal))
        {
            return path;
        }
        // On remonte de l'arrivée jusqu'au départ grâce à cameFrom, puis on retourne la liste
        Vector2Int step = goal;
        while (step != start)
        {
            path.Add(step);
            step = cameFrom[step];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }
    // Transforme les cases du chemin en points dans le monde : le centre de chaque case
    public List<Vector3> BuildPoints(List<Vector2Int> path)
    {
        List<Vector3> points = new List<Vector3>();
        foreach (Vector2Int cell in path)
        {
            points.Add(_grid.CellToWorld(cell));
        }
        return points;
    }
    private bool IsRoad(Vector2Int cell)
    {
        return _grid.GetBuilding(cell) is Road;
    }
}
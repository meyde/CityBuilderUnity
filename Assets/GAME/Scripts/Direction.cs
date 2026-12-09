using UnityEngine;
// Les quatre directions de la grille, dans le sens des aiguilles d'une montre.
// Le nord est vers +Z dans le monde, l'est vers +X.
public enum Direction
{
    North,
    East,
    South,
    West
}
// Petites fonctions utiles sur les directions.
// "static" : on les appelle sans créer d'objet, par exemple DirectionUtils.ToOffset(Direction.North)
public static class DirectionUtils
{
    // Le décalage en cases quand on fait un pas dans cette direction
    public static Vector2Int ToOffset(Direction direction)
    {
        switch (direction)
        {
            case Direction.North:
                return new Vector2Int(0, 1);
            case Direction.East:
                return new Vector2Int(1, 0);
            case Direction.South:
                return new Vector2Int(0, -1);
            default:
                return new Vector2Int(-1, 0);
        }
    }
    // La direction suivante dans le sens des aiguilles d'une montre (North -> East -> South -> West -> North)
    public static Direction Next(Direction direction)
    {
        return (Direction)(((int)direction + 1) % 4);
    }
    // L'angle autour de l'axe Y pour regarder dans cette direction (North = 0, East = 90...)
    public static float ToAngle(Direction direction)
    {
        return (int)direction * 90f;
    }
}
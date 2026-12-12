using System.Collections.Generic;
using UnityEngine;
// Le chef d'orchestre de la circulation : de temps en temps, il fait partir une voiture
// d'une maison vers un lieu de travail (ou l'inverse).
public class TrafficManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GridManager _grid;
    [SerializeField] private RoadNetwork _roadNetwork;
    [Tooltip("Le parent des voitures, pour garder la Hierarchy rangée")]
    [SerializeField] private Transform _roadUsersParent;
    [Header("Voitures")]
    [SerializeField] private Car[] _carPrefabs;
    [Tooltip("Secondes entre deux départs de voiture")]
    [SerializeField] private float _carSpawnInterval = 1.5f;
    [SerializeField] private int _maxCars = 30;
    private List<Car> _cars = new List<Car>();
    private float _carTimer;
    private void Update()
    {
        _carTimer += Time.deltaTime;
        if (_carTimer >= _carSpawnInterval)
        {
            _carTimer = 0f;
            if (_cars.Count < _maxCars)
            {
                TrySpawnCar();
            }
        }
    }
    // Appelée par une voiture qui disparaît
    public void OnCarRemoved(Car car)
    {
        _cars.Remove(car);
    }
    private void TrySpawnCar()
    {
        Building house = GetRandomBuilding(true);
        Building workplace = GetRandomBuilding(false);
        if (house == null || workplace == null)
        {
            return;
        }
        // Une fois sur deux, on rentre à la maison
        Building from = house;
        Building to = workplace;
        if (Random.value < 0.5f)
        {
            from = workplace;
            to = house;
        }
        List<Vector2Int> path = _roadNetwork.FindPath(from.GetAdjacentRoad().GetCell(), to.GetAdjacentRoad().GetCell());
        if (path.Count < 2)
        {
            return;
        }
        List<Vector3> points = _roadNetwork.BuildPoints(path);
        Car prefab = _carPrefabs[Random.Range(0, _carPrefabs.Length)];
        Car car = Instantiate(prefab, points[0], Quaternion.identity, _roadUsersParent);
        car.Init(points, this);
        _cars.Add(car);
    }
    // Une maison habitée (wantHouse = true) ou un bâtiment qui emploie (false), reliés à une route.
    // Renvoie null s'il n'y en a aucun.
    private Building GetRandomBuilding(bool wantHouse)
    {
        List<Building> candidates = new List<Building>();
        foreach (Building building in _grid.GetBuildings())
        {
            if (!building.IsConnectedToRoad())
            {
                continue;
            }
            if (wantHouse && building is House && building.GetResidents() > 0)
            {
                candidates.Add(building);
            }
            else if (!wantHouse && building.GetJobs() > 0)
            {
                candidates.Add(building);
            }
        }
        if (candidates.Count == 0)
        {
            return null;
        }
        return candidates[Random.Range(0, candidates.Count)];
    }
}

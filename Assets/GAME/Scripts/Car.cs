using System.Collections.Generic;
using UnityEngine;
// Une voiture : elle suit une liste de points, de case en case, puis disparaît à l'arrivée.
public class Car : MonoBehaviour
{
    [Header("Déplacement")]
    [Tooltip("Vitesse en cases par seconde")]
    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private float _arrivalDistance = 0.02f;
    private List<Vector3> _points;
    private int _targetIndex;
    private TrafficManager _trafficManager;
    // Appelée par le TrafficManager juste après l'Instantiate
    public void Init(List<Vector3> points, TrafficManager trafficManager)
    {
        _points = points;
        _trafficManager = trafficManager;
        _targetIndex = 0;
        transform.position = points[0];
        transform.LookAt(points[1]);
    }
    private void Update()
    {
        if (_points == null)
        {
            return;
        }
        Vector3 target = _points[_targetIndex];
        // MoveTowards avance vers la cible sans jamais la dépasser
        transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target) <= _arrivalDistance)
        {
            _targetIndex++;
            if (_targetIndex >= _points.Count)
            {
                Despawn();
                return;
            }
            // LookAt : la voiture se tourne d'un coup vers son prochain point
            transform.LookAt(_points[_targetIndex]);
        }
    }
    private void Despawn()
    {
        _points = null;
        _trafficManager.OnCarRemoved(this);
        Destroy(gameObject);
    }
}
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class StrategicMovement : MonoBehaviour
{
    [SerializeField] private List<Transform> waypoints; // Список точек для перемещения
    [SerializeField] private Transform enemy;
    [SerializeField] private Transform coverPoint;
    [SerializeField] private float health = 100f;
    [SerializeField] private float healthThreshold = 30f;
    
    private float _updateInterval = 0.3f;
    private float _waypointReachDistance = 1f;
    
    private NavMeshAgent _agent;
    private float _nextUpdateTime;
    private int _currentWaypointIndex;
    
    private enum Strategy { SHORTEST, AVOID_ENEMY, USE_COVER }
    private Strategy _currentStrategy;
    
    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
    }
    
    private void Update()
    {
        ChooseStrategy();
        
        if (Time.time >= _nextUpdateTime)
        {
            UpdatePath();
            _nextUpdateTime = Time.time + _updateInterval;
        }
        
        CheckWaypointReached();
    }
    
    private void ChooseStrategy()
    {
        if (health < healthThreshold)
        {
            _currentStrategy = Strategy.USE_COVER;
            return;
        }
        
        float distanceToEnemy = Vector3.Distance(transform.position, enemy.position);
        if (distanceToEnemy < 5f)
        {
            _currentStrategy = Strategy.AVOID_ENEMY;
            return;
        }
        
        _currentStrategy = Strategy.SHORTEST;
    }
    
    private void UpdatePath()
    {
        Transform targetWaypoint = GetCurrentWaypoint();
        if (targetWaypoint == null) return;
        
        switch (_currentStrategy)
        {
            case Strategy.SHORTEST:
                _agent.SetDestination(targetWaypoint.position);
                break;
                
            case Strategy.AVOID_ENEMY:
                Vector3 avoidPoint = GetAvoidPoint();
                if (avoidPoint != Vector3.zero)
                {
                    _agent.SetDestination(avoidPoint);
                    if (_agent.remainingDistance < 0.5f)
                    {
                        _agent.SetDestination(targetWaypoint.position);
                    }
                }
                else
                {
                    _agent.SetDestination(targetWaypoint.position);
                }
                break;
                
            case Strategy.USE_COVER:
                if (Vector3.Distance(transform.position, coverPoint.position) > 2f)
                {
                    _agent.SetDestination(coverPoint.position);
                }
                else
                {
                    _agent.SetDestination(targetWaypoint.position);
                    health += 20;
                }
                break;
        }
    }
    
    private Transform GetCurrentWaypoint()
    {
        if (waypoints == null || waypoints.Count == 0) return null;
        return waypoints[_currentWaypointIndex];
    }
    
    private void CheckWaypointReached()
    {
        Transform currentTarget = GetCurrentWaypoint();
        
        float distance = Vector3.Distance(transform.position, currentTarget.position);
        
        if (distance < _waypointReachDistance)
        {
            MoveToNextWaypoint();
        }
    }
    
    private void MoveToNextWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + 1) % waypoints.Count;
    }
    
    private Vector3 GetAvoidPoint()
    {
        Vector3 directionAwayFromEnemy = (transform.position - enemy.position).normalized;
        Vector3 avoidPosition = enemy.position + directionAwayFromEnemy * 4f;

        if (NavMesh.SamplePosition(avoidPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return Vector3.zero;
    }
}
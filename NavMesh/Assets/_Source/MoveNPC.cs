using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveNPC : MonoBehaviour
{
    [SerializeField] List<Transform> points = new List<Transform>();
    private int _index = 0;

    void Start()
    {
        GetComponent<NavMeshAgent>().SetDestination(points[0].position);
    }

    void Update()
    {
        if (!GetComponent<NavMeshAgent>().pathPending && 
            GetComponent<NavMeshAgent>().remainingDistance < 0.5f)
        {
            _index = (_index + 1) % points.Count;
            GetComponent<NavMeshAgent>().SetDestination(points[_index].position);
        }
    }
}
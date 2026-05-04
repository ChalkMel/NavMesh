using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;

public class CreateObstacle : MonoBehaviour
{
  [SerializeField] private GameObject obstaclePrefab;
  [SerializeField] private GameObject obstaclePrefab2;
  [SerializeField] private NavMeshSurface surface;
  private const float max_Distance = 100f;
  private void Start()
  {
    surface.UpdateNavMesh(surface.navMeshData);
  }

  void Update()
  {
    if (Input.GetKeyDown(KeyCode.Space))
    {
      Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
      if (Physics.Raycast(ray, out RaycastHit hit, max_Distance))
      {
        Instantiate(obstaclePrefab, hit.point, Quaternion.identity);
        StartCoroutine(UpdateNavMesh());
      }
    }

    if (Input.GetKeyDown(KeyCode.Return))
    {
      Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
      if (Physics.Raycast(ray, out RaycastHit hit, max_Distance))
      {
        Instantiate(obstaclePrefab2, hit.point, Quaternion.identity);
      }
    }

    if (Input.GetKeyDown(KeyCode.Backspace))
    {
      Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
      if (Physics.Raycast(ray, out RaycastHit hit, max_Distance))
      {
        if (hit.collider.CompareTag("Obstacle"))
        {
          Destroy(hit.collider.gameObject);
          StartCoroutine(UpdateNavMesh());
        }
      }
    }
  }
  
  IEnumerator UpdateNavMesh()
  {
     yield return null;
     surface.UpdateNavMesh(surface.navMeshData);
  }
}

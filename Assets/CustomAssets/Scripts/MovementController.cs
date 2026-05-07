using UnityEngine;
using UnityEngine.AI;

public class MovementController : MonoBehaviour
{
    [SerializeField] private GameObject target;
    private NavMeshAgent meshAgent;

    // Follow the main camera.
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("MainCamera");
        meshAgent = GetComponent<NavMeshAgent>();
    }

    // Make sure the destination is continually being set.
    void Update()
    {
        meshAgent.SetDestination(target.transform.position);
    }
}

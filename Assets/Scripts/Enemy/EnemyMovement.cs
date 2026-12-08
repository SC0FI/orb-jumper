using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class EnemyMovement : MonoBehaviour
{

    [SerializeField]
    private Transform player;

    private NavMeshAgent navMeshAgent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null && navMeshAgent != null && navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(player.position, out NavMeshHit hit, 100f, NavMesh.AllAreas))
            {
                navMeshAgent.SetDestination(hit.position);
            }
            else
            {
                navMeshAgent.SetDestination(player.position);
            }
        }
    }

    public void Pause(bool pause)
    {
        if (pause)
        {
            navMeshAgent.enabled = false;
        } else
        {
            navMeshAgent.enabled = true;
        }
    }
}

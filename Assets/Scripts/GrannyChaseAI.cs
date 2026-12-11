using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GrannyChaseAI : MonoBehaviour
{
    public Transform player;
    public float detectionDistance = 12f;
    NavMeshAgent agent;

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Update()
    {
        if (player == null) return;
        float d = Vector3.Distance(transform.position, player.position);
        agent.isStopped = d > detectionDistance;
        if (!agent.isStopped) agent.SetDestination(player.position);
    }
}
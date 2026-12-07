using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FlyingAttributeBehaviour : MonoBehaviour
{
    public float height = 1.0f;

    // agent controls enemy's next position
    private NavMeshAgent agent;
    private EnemyController enemy;
    public bool flying = false;
    private Vector3 increase;

    private void Awake()
    {
        // Get NavMeshAgent from current component of which this attribute is attached to.
        agent = GetComponent<NavMeshAgent>();

        enemy = GetComponent<EnemyController>();

        increase = new Vector3(0, height, 0);
    }
    private void OnEnable()
    {
        if (agent != null)
        {
            agent.updatePosition = false;
        }
        if (enemy != null)
        {
            enemy.Lifted += this.Ground;
        }

    }

    private void OnDisable()
    {
        if (agent != null)
        {
            agent.updatePosition = true;
        }

        if (enemy != null)
        {
            enemy.Lifted -= this.Ground;
        }
    }

    private void Update()
    {
        transform.position = (agent.nextPosition + increase);
    }

    public void Ground(EnemyController enemy)
    {
        increase = Vector3.zero;
    }
}

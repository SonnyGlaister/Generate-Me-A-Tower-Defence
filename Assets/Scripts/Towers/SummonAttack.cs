using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SummonAttack : TowerAttack
{
    [SerializeField] private GameObject summonPrefab;
    [SerializeField] private SummonType summonType;
    [SerializeField] private float spawnRadius;
    [SerializeField] private int positionAttempts = 10;

    public override bool TryAttack()
    {
        spawnRadius = Tower.TierData.stats.range;
        summonType = Tower.TierData.stats.summonType;
        summonPrefab = Tower.TierData.spawnPrefab;
        Debug.Log(summonPrefab);
        if (summonPrefab == null){ 
            Debug.Log("Attempted spawn but null");
            return false;
        }

        for (int i = 0; i < positionAttempts; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;

            Vector3 desiredPosition = transform.position + new Vector3(randomOffset.x, 0.01f, randomOffset.y);

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                desiredPosition,
                out hit,
                2f,
                NavMesh.AllAreas
            ))
            {
                SpawnSummon(hit.position);
                return true;
            }
        }

        return false;

    }

    private void SpawnSummon(Vector3 position)
    {
        for (int i = 0; i < Tower.TierData.stats.spawnAmount + 1; i++)
        {
            GameObject summon = Instantiate(summonPrefab, position, Quaternion.identity);
            SummonController controller = summon.GetComponent<SummonController>();

            if (controller != null)
            {
                controller.init(Tower.TierData.stats.summonType, Tower.TierData.stats.damage, Tower.TierData.stats.aoeRadius, Tower.TierData.stats.timer);
                Debug.Log($"Damage {Tower.TierData.stats.damage}");
                Debug.Log($"aoe {Tower.TierData.stats.timer}");
                Debug.Log($"timer {Tower.TierData.stats.aoeRadius}");

            }
        }

    }
}

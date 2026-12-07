using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ResistanceAuraBehaviour : MonoBehaviour
{
    public float radius = 1.0f;
    public float resistanceMultiplier = 2.0f;
    public GameObject visibleAura;
    private EnemyController enemy;
    // Start is called before the first frame update
    private HashSet<EnemyController> targetEnemies = new HashSet<EnemyController>(); //List of enemies in aura
    private bool hasAura = false; // Check initialisation
    private void Awake()
    {
        enemy = GetComponent<EnemyController>();
    }

    private void OnEnable()
    {
        if (enemy != null)
        {
            enemy.Spawned += this.Aura;
        }
    }

    private void OnDisable()
    {
        if (enemy != null)
        {
            enemy.Spawned -= this.Aura;
        }

        // Reset all enemy speeds and clear list
        foreach (EnemyController enemy in targetEnemies)
        {
            if (enemy != null)
            {
                enemy.applyResistanceBoost(1 / resistanceMultiplier);
            }
        }
        targetEnemies.Clear();

    }

    public void Aura(EnemyController enemy)
    {
        if (hasAura)
        {
            return;
        }

        hasAura = true;

        //Initialise aura (use visibleAura, attach to enemy GameObject)

        Vector3 position = enemy.transform.position;

        if (visibleAura != null)
        {
            // Attach aura object at correct position
            GameObject enemyAura = Instantiate(visibleAura, enemy.transform.position, Quaternion.identity, enemy.transform);
            // Should attach aura to bottom of the enemy
            enemyAura.transform.localPosition = new Vector3(0, enemy.transform.localScale.y * -0.45f, 0);
            // Sets the correct dynamic scale of the aura
            enemyAura.transform.localScale = new Vector3(radius * 2f, visibleAura.transform.localScale.y, radius * 2f);

            // Attach the trigger of the object to this script
            enemyAura.GetComponent<ResistanceAuraTrigger>().enemy = this;
        }


        // Apply boost to self
        ApplyAura(enemy);
        targetEnemies.Add(enemy);
    }

    // Aura object has a trigger attached
    public void OnTriggerEnter(Collider other)
    {
        EnemyController target = other.GetComponentInParent<EnemyController>();

        if (target == null)
        {
            return;
        }

        // Check if targetEnemies contains the target, if not, apply boost
        if (!targetEnemies.Contains(target))
        {
            targetEnemies.Add(target);
            ApplyAura(target);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        EnemyController target = other.GetComponentInParent<EnemyController>();

        if (target == null || !targetEnemies.Contains(target))
        {
            return;
        }

        targetEnemies.Remove(target);
        RemoveAura(target);
    }

    private void ApplyAura(EnemyController e)
    {
        e.applyResistanceBoost(resistanceMultiplier);
    }

    private void RemoveAura(EnemyController e)
    {
        e.applyResistanceBoost(1 / resistanceMultiplier);
    }
}
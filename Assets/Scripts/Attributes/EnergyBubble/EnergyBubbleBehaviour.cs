using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyBubbleBehaviour : MonoBehaviour
{
    public float radius = 1.0f;
    public GameObject bubblePrefab;
    public int bubbleHealth = 2;
    private EnemyController enemy;
    private bool hasBubble = false;
    private GameObject visibleBubble;
    private int currentHealth;

    private void Awake()
    {
        enemy = GetComponent<EnemyController>();
    }

    private void OnEnable()
    {
        if (enemy != null)
        {
            currentHealth = bubbleHealth;
            enemy.Spawned += this.Bubble;
        }
    }

    private void OnDisable()
    {
        if (enemy != null)
        {
            enemy.Spawned -= this.Bubble;
        }
    }

    private void Bubble(EnemyController e)
    {
        // Create instance of bubble object (will be passed to attribute
        // object will have trigger, trigger will have its own script, will mimic the radius script
        // Projectile objects that enter the bubble will be destroyed or have a chance to be destroyed?
        // Bubble size = radius

        if (hasBubble) return;


        hasBubble = true;


        if (bubblePrefab != null)
        {
            // Attach bubble object at correct position
            visibleBubble = Instantiate(bubblePrefab, enemy.transform.position, Quaternion.identity, enemy.transform);
            visibleBubble.transform.localPosition = new Vector3(0, 0, 0);
            // Sets the correct dynamic scale of the bubble
            visibleBubble.transform.localScale = new Vector3(radius * 2f, radius * 2f, radius * 2f);

            // Attach the trigger of the object to this script
            visibleBubble.GetComponent<EnergyBubbleTrigger>().enemy = this;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        ProjectileController projectile = other.GetComponent<ProjectileController>();
        SummonController summon = other.GetComponent<SummonController>();
        if (projectile != null)
        {
            Destroy(other.gameObject);
        }
        if (summon != null)
        {
            DamageBubble(summon, other);
        }
    }

    private void DamageBubble(SummonController summon, Collider other)
    {
        if (!hasBubble) return;

        int dmg = summon.GetDamage();
        // Damage the bubble and set hasBubble to false to allow for potential future changes to allow for more bubbles
        currentHealth -= dmg;
        if (currentHealth <= 0)
        {
            Destroy(visibleBubble);
            hasBubble = false;
        }
        SummonType type = summon.GetSummon();
        switch (type)
        {
            case SummonType.Spike:
                Destroy(other.gameObject);
                break;
            case SummonType.Mine:
                summon.Explode();
                break;
            case SummonType.Bomb:
                summon.Explode();
                break;
        }

    }


}

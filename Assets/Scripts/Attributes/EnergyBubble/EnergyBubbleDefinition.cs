using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Enemy Attributes/Energy Bubble")]
public class EnergyBubbleDefinition : EnemyAttributeDefinition
{
    public float radius;
    public int bubbleHealth;
    public GameObject bubblePrefab;

    public override void ApplyTo(EnemyController Enemy)
    {
        EnergyBubbleBehaviour behaviour = Enemy.gameObject.AddComponent<EnergyBubbleBehaviour>();
        behaviour.radius = radius;
        behaviour.bubblePrefab = bubblePrefab;
        behaviour.bubbleHealth = bubbleHealth;
    }
}

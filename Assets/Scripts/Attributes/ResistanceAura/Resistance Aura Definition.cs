using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[CreateAssetMenu(menuName = "Game/Enemy Attributes/Resistance Aura")]
// Instance of Enemy Attribute
public class ResistanceAuraDefinition : EnemyAttributeDefinition
{
    public float radius;
    public float resistanceMultiplier;
    public GameObject visibleAura;
    public override void ApplyTo(EnemyController enemy)
    {
        // addComponent associated to the relevant behaviour to the applied enemy.
        ResistanceAuraBehaviour behaviour = enemy.gameObject.AddComponent<ResistanceAuraBehaviour>();
        // Reassign the default values.
        behaviour.radius = radius;
        behaviour.resistanceMultiplier = resistanceMultiplier;
        behaviour.visibleAura = visibleAura;
    }
}

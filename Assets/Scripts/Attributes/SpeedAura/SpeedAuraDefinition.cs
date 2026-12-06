using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[CreateAssetMenu(menuName = "Game/Enemy Attributes/Speed Aura")]
// Instance of Enemy Attribute
public class SpeedAuraDefinition : EnemyAttributeDefinition
{
    public float radius;
    public float boostMultiplier;
    public GameObject visibleAura;
    public override void ApplyTo(EnemyController enemy)
    {
        // addComponent associated to the relevant behaviour to the applied enemy.
        SpeedAuraBehaviour behaviour = enemy.gameObject.AddComponent<SpeedAuraBehaviour>();
        // Reassign the default values.
        behaviour.radius = radius;
        behaviour.boostMultiplier = boostMultiplier;
        behaviour.visibleAura = visibleAura;
    }
}

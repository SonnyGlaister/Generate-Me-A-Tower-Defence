using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyBubbleTrigger : MonoBehaviour
{
    public EnergyBubbleBehaviour enemy;

    private void OnTriggerEnter(Collider other)
    {
        if (enemy != null)
        {
            enemy.OnTriggerEnter(other);
        }
    }
}

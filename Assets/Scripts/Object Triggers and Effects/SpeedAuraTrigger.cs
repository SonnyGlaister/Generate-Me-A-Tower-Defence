using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SpeedAuraTrigger : MonoBehaviour
{
    public SpeedAuraBehaviour enemy;

    private void OnTriggerEnter(Collider other)
    {
        if (enemy != null)
        {
            enemy.OnTriggerEnter(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (enemy != null)
        {
            enemy.OnTriggerExit(other);
        }
    }
}
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using Unity.Mathematics;

public class MagicAttack : TowerAttack
{
    public override bool TryAttack()
    {
        if (Tower.isLifting)
        {
            return false;
        }
        EnemyController target =
        Tower.FindTarget(e => e.CanBeLifted);

        if (target == null)
            return false;

        Tower.isLifting = true;
        Tower.currentLiftTarget = target;


        target.LiftEnemy(3f, Stats.liftTimer, Stats.liftCooldown, Stats.chancetoKILL, Tower);
        
        return true;
    }   



}

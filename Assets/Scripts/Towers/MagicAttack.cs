using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine;
using Unity.Mathematics;

public class MagicAttack : TowerAttack
{


    public override bool TryAttack()
    {
        EnemyController target =
    Tower.FindTarget(e => e.CanBeLifted);

        if (target == null)
            return false;

        target.LiftEnemy(3f, Stats.liftTimer, Stats.liftCooldown);

        return true;
    }   



}

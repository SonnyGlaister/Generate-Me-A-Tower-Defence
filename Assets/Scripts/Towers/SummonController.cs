using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public enum SummonType { None, Spike, Bomb, Mine }

public class SummonController : MonoBehaviour
{
    private Rigidbody rb;
    private int damage;
    private float aoeRadius;
    private float timer;
    private SummonType summonType;
    [SerializeField] private GameObject explosion;

    // Start is called before the first frame update

    private void Awake() => rb = GetComponent<Rigidbody>();
    public void init(SummonType newSummonType, int newDamage, float newAoeRadius, float newTimer)
    {
        summonType = newSummonType;
        damage = newDamage;
        aoeRadius = newAoeRadius;
        timer = newTimer;
    }
    void Start()
    {
        switch (summonType)
        {
            case SummonType.Spike:
                break;
            case SummonType.Bomb:
                StartCoroutine(BombTimer());
                break;
            case SummonType.Mine:
                break;
        }
    }

    private IEnumerator BombTimer()
    {
        yield return new WaitForSeconds(timer);

        Explode();
    }

    public void Explode()
    {
        // Collider[] hitObjects = Physics.OverlapSphere(
        //     transform.position,
        //     aoeRadius
        // );

        //Explosion effect

        GameObject exp = Instantiate(explosion,gameObject.transform.position,Quaternion.identity);
        ExplosionEffect ee = exp.GetComponent<ExplosionEffect>();
        ee.maxSize = aoeRadius;
        ee.duration = 0.3f;
        ee.Explode();

        foreach (EnemyController e in EnemyController.InRadius(transform.position, aoeRadius)) e.TakeDamage(damage);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (!other.CompareTag("Enemy")) return;

        switch (summonType)
        {
            case SummonType.Spike:
                EnemyController enemy = other.GetComponentInParent<EnemyController>();
                if (enemy == null)
                {
                    Debug.Log("Enemy not found");
                }
                if (enemy != null)
                {
                    Debug.Log("COLLISION WITH VALID ENEMY");
                }
       
                enemy.TakeDamage(damage);
                Destroy(gameObject);
                break;
            case SummonType.Mine:
                Explode();
                break;
        }
    }

    public int GetDamage()
    {
        return damage;
    }

    public SummonType GetSummon()
    {
        return summonType;
    }
}

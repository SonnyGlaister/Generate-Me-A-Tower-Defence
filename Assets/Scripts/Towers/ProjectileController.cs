using Unity.VisualScripting;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public float lifetime = 3f;
    public GameObject hitEffect;

    private Rigidbody rb;
    private int damage;
    private int piercing;
    private float aoeRadius;

    private void Awake() => rb = GetComponent<Rigidbody>();
    private void Start() => Destroy(gameObject, lifetime);

    public void Launch(Transform target, int newDamage, float speed, int newPiercing, float newAoeRadius)
    {
        damage = newDamage;
        piercing = newPiercing;
        aoeRadius = newAoeRadius;

        Vector3 direction = target != null ? target.position - transform.position : transform.forward;
        if (direction.sqrMagnitude < 0.0001f) direction = transform.forward;
        direction.Normalize();

        rb.velocity = direction * speed;
        transform.forward = direction;
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy == null || !enemy.IsAlive) return;
        if (other.gameObject.tag == "Bubble") return;
        if (hitEffect != null)
        {

            Vector3 hitDirection = rb.velocity;
            Transform arrowTip = transform.Find("ArrowTip");
            Vector3 hitPosition = transform.position;
            if (arrowTip != null)
            {
                hitPosition = arrowTip.transform.position;
            }

            Quaternion hitRotation = Quaternion.LookRotation(-hitDirection);
            GameObject effect = Instantiate(hitEffect, hitPosition, hitRotation);

            ExplosionEffect ee = effect.GetComponent<ExplosionEffect>();
            if (ee != null)
            {
                ee.maxSize = 0.2f;
                ee.duration = 0.2f;
                ee.Explode();
            }
           

            ParticleSystem particleEffect = effect.GetComponent<ParticleSystem>();
            particleEffect.Play();
            Destroy(effect, particleEffect.main.duration + particleEffect.main.startLifetime.constantMax);
        }

        if (aoeRadius > 0f)
            foreach (EnemyController e in EnemyController.InRadius(enemy.transform.position, aoeRadius)) e.TakeDamage(damage);
        else
            enemy.TakeDamage(damage);

        if (piercing > 0) piercing--;
        else Destroy(gameObject);
    }
}
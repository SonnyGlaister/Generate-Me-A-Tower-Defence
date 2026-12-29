
using UnityEngine;
using System.Collections;


// This script defines the animation for the spherical explosion effect for all exploding objects.
public class ExplosionEffect : MonoBehaviour
{
    public float maxSize = 3f;
    public float duration = 0.5f;

    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    public void Explode()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(ExplosionAnimation());
    }

    private IEnumerator ExplosionAnimation()
    {
        float elapsed = 0f;

        // Start small
        transform.localScale = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;

            // Expand, then shrink
            float scale = Mathf.Sin(progress * Mathf.PI) * maxSize;

            transform.localScale = Vector3.one * scale;

            yield return null;
        }

        Destroy(gameObject);
    }
}

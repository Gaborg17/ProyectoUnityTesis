using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveBArrel : MonoBehaviour, IDamageable
{
    [SerializeField] private GameObject Explosion;
    [SerializeField] private float effectDuration;
    [SerializeField] private int explosionDamage;
    [SerializeField] private LayerMask damageableGameObject;
    private Coroutine explosion;
    float duration;
    public void OnTakeDamage(int damage)
    {
        Explode();
    }

    public void Explode()
    {
        if (explosion != null) return;
        explosion = StartCoroutine(ExplosionEffect());
    }


    private IEnumerator ExplosionEffect()
    {
        duration = effectDuration;
        Explosion.SetActive(true);

        Transform explosionTransform = Explosion.transform;
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        float targetRadius = 7f;
        float lerpSpeed = 10f;

        while (duration > 0f)
        {
            duration -= Time.deltaTime;

            explosionTransform.localScale = Vector3.Lerp(explosionTransform.localScale,Vector3.one * targetRadius,1f - Mathf.Exp(-lerpSpeed * Time.deltaTime));
            Collider[] hits = Physics.OverlapSphere(explosionTransform.position, explosionTransform.localScale.x/2,damageableGameObject);

            foreach (Collider hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    if (damagedTargets.Add(damageable))
                    {
                        damageable.OnTakeDamage(explosionDamage);
                    }
                }
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        explosion = null;
        gameObject.SetActive(false);
    }
}

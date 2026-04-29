using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 2f;
    public int damage = 25;
    public LayerMask enemyLayer;

    public Animator animator;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        Collider[] enemiesHit = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);

        for (int i = 0; i < enemiesHit.Length; i++)
        {
            EnemyHealth enemyHealth = enemiesHit[i].GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }
}
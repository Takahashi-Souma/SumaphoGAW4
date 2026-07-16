using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    Animator animator;

    public Enemy enemy;

    public float attackInterval = 1.0f;

    private float nextAttackTime = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time < nextAttackTime)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");

            enemy.TakeDamage();

            nextAttackTime = Time.time + attackInterval;
        }
    }
}

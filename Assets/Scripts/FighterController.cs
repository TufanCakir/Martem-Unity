
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public enum CombatMode
{
    Manual,
    Auto
}

[RequireComponent(typeof(Animator))]
public class FighterController : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float attackPower = 1f;
    [SerializeField] private float damageVariation = 0.25f;
    [SerializeField] private float criticalChance = 0.15f;
    [SerializeField] private float criticalMultiplier = 2f;
    [Header("Collision Settings")]
    [SerializeField, Min(0.1f)]
    private float minimumDistance = 1.2f;

    [Header("Arena Bounds")]
    [SerializeField] private float minX = -2f;
    [SerializeField] private float maxX = 2f;

    [Header("Movement Settings")]
    [SerializeField] private Transform opponent;
    [SerializeField, Min(0.1f)] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 15f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attack2Range = 1.2f;

    [Header("Combat Settings")]
    [SerializeField] private CombatMode combatMode = CombatMode.Manual;
    [SerializeField] private float attackInterval = 2.5f;

    private Animator animator;
    private bool isAttacking;
    private float timer;

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int Attack2Hash =
        Animator.StringToHash("Attack2");

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;

        ResetAnimator();
    }

    private void Update()
    {
        if (opponent == null)
            return;

        if (!isAttacking)
            FaceOpponent();

        switch (combatMode)
        {
            case CombatMode.Auto:
                UpdateAutoMode();
                break;

            case CombatMode.Manual:
                UpdateManualMode();
                break;
        }
    }

    public void DealDamage(float baseDamage)
    {
        if (opponent == null || opponent == transform)
            return;

        FighterHealth ownHealth = GetComponent<FighterHealth>();
        FighterHealth enemyHealth = opponent.GetComponent<FighterHealth>();

        if (ownHealth == null || ownHealth.IsDead)
            return;

        if (enemyHealth == null || enemyHealth.IsDead)
            return;

        float variation = Random.Range(
            1f - damageVariation,
            1f + damageVariation
        );

        float damage = baseDamage * attackPower * variation;

        bool isCritical = Random.value < criticalChance;

        if (isCritical)
        {
            damage *= criticalMultiplier;
        }

        damage = Mathf.Round(damage);

        enemyHealth.TakeDamage(damage);

        Debug.Log($"{name}: {damage} DMG | Critical: {isCritical}");
    }

    private void UpdateAutoMode()
    {
        if (isAttacking)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
            Attack();
    }

    private void UpdateManualMode()
    {
        bool tapped =
            Touchscreen.current?.primaryTouch.press
                .wasPressedThisFrame == true;

        bool clicked =
            Mouse.current?.leftButton
                .wasPressedThisFrame == true;

        if (tapped || clicked)
            ManualAttack();
    }

    public void ManualAttack()
    {
        if (combatMode == CombatMode.Manual)
            Attack();
    }

    private void Attack()
    {
        if (isAttacking || opponent == null)
            return;

        if (animator.IsInTransition(0) || !IsIdle())
            return;

        StartCoroutine(PerformAttack());
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        timer = 0f;

        int attackIndex = Random.Range(0, 2);

        float range = attackIndex == 0
            ? attackRange
            : attack2Range;

        range = Mathf.Max(0.1f, range);

        // Run towards opponent
        yield return MoveToOpponent(range);

        if (opponent == null)
        {
            FinishAttack();
            yield break;
        }

        // Wait for run animation to return to idle
        float timeout = 2f;

        while ((!IsIdle() || animator.IsInTransition(0))
               && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (!IsIdle() || animator.IsInTransition(0))
        {
            FinishAttack();
            yield break;
        }

        FaceOpponent();

        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(Attack2Hash);

        // Play random kick
        animator.SetTrigger(
            attackIndex == 0
                ? AttackHash
                : Attack2Hash
        );

        // Wait for attack to start
        timeout = 2f;

        while (IsIdle() && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        // Wait for attack to finish
        timeout = 10f;

        while ((!IsIdle() || animator.IsInTransition(0))
               && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        FinishAttack();
    }

    private IEnumerator MoveToOpponent(float range)
    {
        float stopDistance = Mathf.Max(range, minimumDistance);
        float timeout = 5f;

        while (opponent != null && timeout > 0f)
        {
            Vector3 direction =
                opponent.position - transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance <= stopDistance + 0.01f)
                break;

            animator.SetBool(IsMovingHash, true);

            FaceOpponent();

            Vector3 targetPosition =
                opponent.position -
                direction.normalized * stopDistance;

            targetPosition.y = transform.position.y;

            Vector3 nextPosition = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            nextPosition.x = Mathf.Clamp(
                nextPosition.x,
                minX,
                maxX
            );

            transform.position = nextPosition;

            timeout -= Time.deltaTime;

            yield return null;
        }

        animator.SetBool(IsMovingHash, false);
    }

    private void FaceOpponent()
    {
        if (opponent == null)
            return;

        Vector3 direction =
            opponent.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private bool IsIdle()
    {
        return animator
            .GetCurrentAnimatorStateInfo(0)
            .IsName("Mma Idle");
    }

    private void FinishAttack()
    {
        ResetAnimator();
        isAttacking = false;
        timer = 0f;
    }

    private void ResetAnimator()
    {
        animator.SetBool(IsMovingHash, false);
        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(Attack2Hash);
    }

    public void SetAutoMode()
    {
        combatMode = CombatMode.Auto;
        timer = 0f;
    }

    public void SetManualMode()
    {
        combatMode = CombatMode.Manual;
        timer = 0f;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (animator != null)
            ResetAnimator();

        isAttacking = false;
        timer = 0f;
    }
}

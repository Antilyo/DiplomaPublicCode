using UnityEngine;

public class EnemyAttackState : EnemyState
{
    private float _attackTimer;
    private float _attackCooldown = 3f;

    public EnemyAttackState(EnemyController enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
    }

    public override void EnterState()
    {
        Debug.Log("Почав атаку!");

        enemy.Agent.isStopped = true;
        enemy.Agent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("Speed", 0f);

        _attackTimer = _attackCooldown;
    }

    public override void ExitState()
    {
        enemy.IsAttacking = false;
    }

    public override void FrameUpdate()
    {
        PlayerController playerScript = enemy.Player.GetComponent<PlayerController>();

        if (playerScript != null && playerScript.CurrentHealth <= 0) 
        {
            Debug.Log("Гравець мертвий. Повертаюсь до патрулювання.");
            enemy.StateMachine.ChangeState(enemy.PatrolState);
            return;
        }

        RotateTowardsPlayer(); //Поворот до гравця

        // якщо гравець відбіг
        float distance = Vector3.Distance(enemy.transform.position, enemy.Player.position);
        // Якщо гравець далі ніж радіус атаки
        if (distance > enemy.attackRadius + 0.5f)
        {
            // чекаємо завершення удару перед тим як бігти
            if (!enemy.IsAttacking)
            {
                enemy.StateMachine.ChangeState(enemy.ChaseState);
                return;
            }
        }

        _attackTimer += Time.deltaTime;
        if (_attackTimer >= _attackCooldown)
        {
            Attack();
            _attackTimer = 0f;
        }
    }

    private void Attack()
    {
        enemy.IsAttacking = true;
        enemy.Animator.SetInteger("AttackIndex", 1);
        enemy.Animator.SetTrigger("Attack");
        // Скидаємо прапорець через секунду
        enemy.StartCoroutine(ResetAttackFlag(1.0f));
    }

    System.Collections.IEnumerator ResetAttackFlag(float delay)
    {
        yield return new WaitForSeconds(delay);
        enemy.IsAttacking = false;
    }

    private void RotateTowardsPlayer()
    {
        Vector3 direction = (enemy.Player.position - enemy.transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }
}

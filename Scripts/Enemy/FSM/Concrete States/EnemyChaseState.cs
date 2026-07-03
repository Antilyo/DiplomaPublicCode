using UnityEngine;

public class EnemyChaseState : EnemyState
{
    public EnemyChaseState(EnemyController enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
    }

    public override void EnterState()
    {
        Debug.Log("ѕочав погоню!");
        enemy.Agent.speed = 5f; // швидн≥сть б≥гу
        enemy.Agent.isStopped = false;


        enemy.Animator.SetFloat("Speed", 1f);
        enemy.Animator.Play("Blend Tree");
    }

    public override void ExitState()
    {
        enemy.Agent.isStopped = true;
        enemy.Agent.velocity = Vector3.zero;

        // —кидаЇмо дистанц≥ю зупинки дл€ патрулюванн€
        enemy.Agent.stoppingDistance = 0f;

        enemy.Animator.SetFloat("Speed", 0f);
    }

    public override void FrameUpdate()
    {
        // якщо гравець мертвий - припин€Їмо погоню
        PlayerController playerScript = enemy.Player.GetComponent<PlayerController>();
        if (playerScript != null && playerScript.CurrentHealth <= 0)
        {
            enemy.StateMachine.ChangeState(enemy.PatrolState);
            return;
        }

        enemy.Agent.SetDestination(enemy.Player.position); // пост≥йне оновленн€ позиц≥њ гравц€
        float distance = Vector3.Distance(enemy.transform.position, enemy.Player.position); // дистанц≥€ м≥ж ворогом та гравцем 
        if (distance <= enemy.attackRadius) // д≥йшов до гравц€
        {
            enemy.StateMachine.ChangeState(enemy.AttackState);
            return;
        }

        if (distance > enemy.chaseRadius) // гравець вийшов з зони пересл≥дуванн€
        {
            enemy.StateMachine.ChangeState(enemy.AlertState);
            return;
        }
    }
}

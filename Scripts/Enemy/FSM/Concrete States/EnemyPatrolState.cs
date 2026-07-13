using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState : EnemyState
{
    private float _waitTimer;
    private float _waitTime = 2f;

    public EnemyPatrolState(EnemyController enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        Debug.Log("Почав патрулювання");
        enemy.Agent.speed = 2.5f;
        enemy.Agent.isStopped = false;

        enemy.Animator.SetFloat("Speed", 0.5f);

        SetRandomDestination();
    }

    public override void ExitState()
    {
        enemy.Agent.isStopped = true;
    }

    public override void FrameUpdate()
    {
        if (enemy.CheckPlayerInSight())
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
            return;
        }

        if (enemy.Agent.remainingDistance <= enemy.Agent.stoppingDistance && !enemy.Agent.pathPending)
        {
            enemy.Agent.isStopped = true;
            enemy.Agent.velocity = Vector3.zero;
            enemy.Animator.SetFloat("Speed", 0f);

            _waitTimer += Time.deltaTime;
            if (_waitTimer >= _waitTime)
            {
                SetRandomDestination();
                _waitTimer = 0f;
            }
        }
        else
        {
            enemy.Agent.isStopped = false;
            enemy.Animator.SetFloat("Speed", 0.5f);
        }
    }

    public override void OnDamage()
    {
        Debug.Log("Вдарили під час патрулювання!");
        enemy.StateMachine.ChangeState(enemy.ChaseState);
    }

    private void SetRandomDestination()
    {
        if (LevelGenerator.Instance != null && LevelGenerator.Instance.allPatrolPoints.Count > 0)
        {
            int randomIndex = Random.Range(0, LevelGenerator.Instance.allPatrolPoints.Count);
            Vector3 targetPoint = LevelGenerator.Instance.allPatrolPoints[randomIndex].position;
            enemy.Agent.SetDestination(targetPoint);
        }
        else
        {
            Debug.LogWarning("Ворог не може знайти LevelGenerator або список точок порожній!");
        }

        enemy.Agent.isStopped = false;
        enemy.Animator.SetFloat("Speed", 0.5f);
    }
}

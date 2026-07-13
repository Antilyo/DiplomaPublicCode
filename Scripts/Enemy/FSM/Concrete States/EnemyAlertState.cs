using System.Collections;
using UnityEngine;

public class EnemyAlertState : EnemyState
{
    private Coroutine _alertCoroutine;
    private float _defaultSightRadius;
    private Quaternion _defaultSensorRotation;

    public EnemyAlertState(EnemyController enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        Debug.Log("Стан: пошук");

        // Зупиняємось
        enemy.Agent.isStopped = true;
        enemy.Agent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("Speed", 0f);

        // Запам'ятовуємо нові радіуси й положення сенсора, щоб потім повернути
        _defaultSightRadius = enemy.sightRadius;
        _defaultSensorRotation = enemy.EyeSensor.localRotation;

        _alertCoroutine = enemy.StartCoroutine(AlertSequence());
    }

    public override void ExitState()
    {
        if (_alertCoroutine != null) // зупиняємо корутину, коли бачимо гравця
        {
            enemy.StopCoroutine(_alertCoroutine);
        }

        // скидаємо тригери, щоб анімація не продовжувала програватись
        enemy.Animator.ResetTrigger("LookLeft"); 
        enemy.Animator.ResetTrigger("LookRight");
        enemy.Animator.ResetTrigger("Return");

        // Відновлюємо обидва радіуси і положення сенсора до початкових значень
        enemy.sightRadius = _defaultSightRadius;
        enemy.EyeSensor.localRotation = _defaultSensorRotation;
    }

    public override void FrameUpdate()
    {
        if (enemy.CheckPlayerInSight())
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
            return;
        }
    }

    public override void OnDamage()
    {
        Debug.Log("Вдарили під час пошуку!");
        enemy.StateMachine.ChangeState(enemy.ChaseState);
    }

    private IEnumerator AlertSequence()
    {
        yield return new WaitForSeconds(1f);

        enemy.sightRadius += 5f;

        // Поворот вліво
        enemy.Animator.SetTrigger("LookLeft");
        yield return enemy.StartCoroutine(RotateSensor(-90f, 1f));
        yield return new WaitForSeconds(1.0f);

        // Поворот вліво (назад)
        enemy.Animator.SetTrigger("Return");
        yield return enemy.StartCoroutine(RotateSensor(0f, 1f));
        yield return new WaitForSeconds(1.5f);
        
        // Поворот вправо
        enemy.Animator.SetTrigger("LookRight");
        yield return enemy.StartCoroutine(RotateSensor(90f, 1f));
        yield return new WaitForSeconds(1.0f);

        // Поворот вправо (назад)
        enemy.Animator.SetTrigger("Return");
        yield return enemy.StartCoroutine(RotateSensor(0f, 1f));
        yield return new WaitForSeconds(1.0f);

        Debug.Log("Нікого не знайшов, повертаюсь до патрулювання.");
        enemy.StateMachine.ChangeState(enemy.PatrolState);
    }

    // поворот сенсору
    private IEnumerator RotateSensor(float targetAngle, float duration)
    {
        Quaternion startRot = enemy.EyeSensor.localRotation; //початково куди дивиться сенсор
        Quaternion endRot = _defaultSensorRotation * Quaternion.Euler(0, targetAngle, 0);

        float time = 0;
        while (time < duration)// поворот
        {
            // змінюємо кут
            enemy.EyeSensor.localRotation = Quaternion.Slerp(startRot, endRot, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        // фіксуємо погляд у цільовій точці після завершення часу
        enemy.EyeSensor.localRotation = endRot;
    }
}

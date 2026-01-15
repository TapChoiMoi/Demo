using UnityEngine;
using Demo.Core.StateMachine;
using Demo.Gameplay.Combat;
using Demo.Core;
using Demo.Gameplay.Player;

namespace Demo.AI.Zombie
{
    public class ZombieController : MonoBehaviour, IDamageable
    {
        public float MaxHealth = 100f;
        public float CurrentHealth = 100f;
        public float MoveSpeed = 2.5f;
        public float DetectionRange = 15f;
        public float AttackRange = 1.8f;
        public ZombieAttack Attack;
        public Demo.Data.ZombieData Data;
        Transform target;
        StateMachine fsm = new StateMachine();
        IState idleState;
        IState chaseState;
        IState attackState;

        void Start()
        {
            if (Data != null)
            {
                MaxHealth = Data.MaxHealth;
                CurrentHealth = MaxHealth;
                MoveSpeed = Data.MoveSpeed;
                DetectionRange = Data.DetectionRange;
                AttackRange = Data.AttackRange;
                if (Attack != null)
                {
                    Attack.Damage = Data.Damage;
                    Attack.Cooldown = Data.AttackCooldown;
                }
            }
            idleState = new ZombieIdleState(this);
            chaseState = new ZombieChaseState(this);
            attackState = new ZombieAttackState(this);
            fsm.SetState(idleState);
        }

        void Update()
        {
            fsm.Update();
        }

        public void ApplyDamage(float amount)
        {
            if (IsDead) return;
            CurrentHealth -= amount;
            if (CurrentHealth <= 0f)
            {
                CurrentHealth = 0f;
                EventBus.RaiseZombieDied(gameObject);
                Destroy(gameObject);
            }
        }

        public bool IsDead => CurrentHealth <= 0f;

        public Transform FindTarget()
        {
            if (target != null) return target;
            var player = FindObjectOfType<PlayerHealth>();
            if (player != null) target = player.transform;
            return target;
        }

        public bool InDetectionRange()
        {
            var t = FindTarget();
            if (t == null) return false;
            return Vector3.Distance(transform.position, t.position) <= DetectionRange;
        }

        public bool InAttackRange()
        {
            var t = FindTarget();
            if (t == null) return false;
            return Vector3.Distance(transform.position, t.position) <= AttackRange;
        }

        public void MoveTowardsTarget()
        {
            var t = FindTarget();
            if (t == null) return;
            var dir = (t.position - transform.position);
            dir.y = 0f;
            dir.Normalize();
            transform.rotation = Quaternion.LookRotation(dir);
            transform.position += dir * MoveSpeed * Time.deltaTime;
        }

        public void AttackTarget()
        {
            if (Attack != null) Attack.TryAttack(FindTarget());
        }

        public void SetIdle() { fsm.SetState(idleState); }
        public void SetChase() { fsm.SetState(chaseState); }
        public void SetAttack() { fsm.SetState(attackState); }
    }

    class ZombieIdleState : IState
    {
        readonly ZombieController z;
        public ZombieIdleState(ZombieController z) { this.z = z; }
        public void Enter() { }
        public void Update()
        {
            if (z.InDetectionRange()) z.SetChase();
        }
        public void Exit() { }
    }

    class ZombieChaseState : IState
    {
        readonly ZombieController z;
        public ZombieChaseState(ZombieController z) { this.z = z; }
        public void Enter() { }
        public void Update()
        {
            if (!z.InDetectionRange()) { z.SetIdle(); return; }
            if (z.InAttackRange()) { z.SetAttack(); return; }
            z.MoveTowardsTarget();
        }
        public void Exit() { }
    }

    class ZombieAttackState : IState
    {
        readonly ZombieController z;
        public ZombieAttackState(ZombieController z) { this.z = z; }
        public void Enter() { }
        public void Update()
        {
            if (!z.InDetectionRange()) { z.SetIdle(); return; }
            if (!z.InAttackRange()) { z.SetChase(); return; }
            z.AttackTarget();
        }
        public void Exit() { }
    }
}


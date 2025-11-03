using UnityEngine;

namespace Project.Code.Characters
{
    public class Enemy : Character
    {
        public Player Player;
        public float DistanceDamage = 0.5f, Cooldown = 1;
        public int Damage = 35;

        private float _currentCooldown;

        private void Update()
        {
            Vector3 targetPosition = Player.transform.position;

            if (IsCanAttack(targetPosition))
            {
                Attack();
            }
            else
            {
                Move(targetPosition);
            }

            ReduceCooldown();
        }

        private bool IsCanAttack(Vector3 targetPosition)
        {
            return Vector3.Distance(targetPosition, transform.position) < DistanceDamage;
        }

        private void Move(Vector3 targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 2.5f * Time.deltaTime);
        }

        private void Attack()
        {
            if (_currentCooldown <= 0)
            {
                Player.Damage(Damage);
                _currentCooldown = Cooldown;
            }
        }

        private void ReduceCooldown()
        {
            if (_currentCooldown > 0)
            {
                _currentCooldown -= Time.deltaTime;
            }
        }
    }
}
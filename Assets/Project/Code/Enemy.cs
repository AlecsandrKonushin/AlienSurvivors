using UnityEngine;

namespace Project.Code
{
    public class Enemy : MonoBehaviour
    {
        public Player Player;
        public float DistanceDamage = 0.5f, Cooldown = 1;
        public int Damage = 35;

        private float currentCooldown;

        private void Update()
        {
            Vector3 targetPosition = Player.transform.position;

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 2.5f * Time.deltaTime);

            if (Vector3.Distance(targetPosition, transform.position) < DistanceDamage)
            {
                Attack();
            }

            if (currentCooldown > 0)
            {
                currentCooldown -= Time.deltaTime;
            }
        }

        private void Attack()
        {
            if (currentCooldown <= 0)
            {
                Player.Damage(Damage);
                currentCooldown = Cooldown;
            }
        }
    }
}
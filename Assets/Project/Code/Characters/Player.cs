using UnityEngine;

namespace Project.Code.Characters
{
    public class Player : Character
    {
        [SerializeField] private int _damage = 10;
        [SerializeField] private Enemy _enemy;
        
        private void Update()
        {
            Move();
            Attack();
        }
        
        private void Move()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 movement = new Vector3(horizontal, vertical, 0);

            transform.position += movement * 5 * Time.deltaTime;
        }

        private void Attack()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _enemy.Damage(_damage);
            }
        }
    }
}
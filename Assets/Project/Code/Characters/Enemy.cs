using UnityEngine;

namespace Project.Code.Characters
{
    public class Enemy : Character
    {
        [SerializeField] private float DistanceDamage = 0.5f;
        
        private void Update()
        {
            if (_isDeath)
            {
                return;
            }
            
            Vector3 targetPosition = _target.transform.position;

            if (IsCanAttack(targetPosition))
            {
                _attackComponent.Attack();
            }
            else
            {
                Move(targetPosition);
            }
        }

        private bool IsCanAttack(Vector3 targetPosition)
        {
            return Vector3.Distance(targetPosition, transform.position) < DistanceDamage;
        }

        private void Move(Vector3 targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 2.5f * Time.deltaTime);
        }
    }
}
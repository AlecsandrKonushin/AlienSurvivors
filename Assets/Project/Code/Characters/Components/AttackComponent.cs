using UnityEngine;

namespace Project.Code.Characters.Components
{
    public class AttackComponent : MonoBehaviour
    {
        [SerializeField] private float _cooldown = 1;
        [SerializeField] private int _damage = 35;
        
        private Character _target;
         
        private float _currentCooldown;

        private void Update()
        {
            ReduceCooldown();
        }

        public void SetTarget(Character target)
        {
            _target = target;
        }

        public void Attack()
        {
            if (_currentCooldown <= 0)
            {
                _target.Damage(_damage);
                _currentCooldown = _cooldown;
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
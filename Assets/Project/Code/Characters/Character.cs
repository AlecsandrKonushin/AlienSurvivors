using Project.Code.Characters.Components;
using UnityEngine;

namespace Project.Code.Characters
{
    [RequireComponent(typeof(AttackComponent))]
    public abstract class Character : MonoBehaviour
    {
        [SerializeField] protected Character _target;
        [SerializeField] protected int _health = 100;

        protected AttackComponent _attackComponent;
        
        protected int _currentHealth;
        protected bool _isDeath;
        
        private void Start()
        {
            _attackComponent = GetComponent<AttackComponent>();
            _attackComponent.SetTarget(_target);
            
            _currentHealth = _health;
        }
        
        public void Damage(int value)
        {
            if (_isDeath)
                return;

            _currentHealth -= value;

            Debug.Log($"{gameObject.name} health: " + _currentHealth);

            if (_currentHealth <= 0)
            {
                _isDeath = true;
                Debug.Log($"{gameObject.name} death");
            }
        }

        public void AddHealth(int value)
        {
            if (_currentHealth + value > _health)
            {
                value = _health - _currentHealth;
            }

            _currentHealth += value;
            _isDeath = false;

            Debug.Log($"{gameObject.name} health: " + _currentHealth);
        }

        [ContextMenu("Test add health")]
        public void TestAddHealth()
        {
            AddHealth(50);
        }
    }
}
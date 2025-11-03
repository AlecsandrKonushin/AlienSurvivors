using UnityEngine;

namespace Project.Code.Characters
{
    public class Character : MonoBehaviour
    {
        [SerializeField] protected int _health = 100;

        protected int _currentHealth;
        
        private bool _isDeath;
        
        private void Start()
        {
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
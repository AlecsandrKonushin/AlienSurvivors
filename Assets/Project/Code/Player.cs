using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private int _health = 100;

    private int _currentHealth;
    private bool _isDeath;

    private void Start()
    {
        _currentHealth = _health;
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, vertical, 0);

        transform.position += movement * 5 * Time.deltaTime;
    }

    public void Damage(int value)
    {
        if(_isDeath)
            return;
        
        _currentHealth -= value;

        Debug.Log("Player health: " + _currentHealth);
        
        if (_currentHealth <= 0)
        {
            _isDeath = true;
            Debug.Log("Player death");
        }
    }

    public void AddHealth(int value)
    {
        if (_currentHealth + value > _health)
        {
            value = _health - _currentHealth;
        }
        
        _currentHealth += value;
        
        Debug.Log("Player health: " + _currentHealth);
    }

    [ContextMenu("Test add health")]
    public void TestAddHealth()
    {
        AddHealth(50);
    }
}
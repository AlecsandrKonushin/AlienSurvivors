using UnityEngine;

public class Player : MonoBehaviour
{
    public int Health = 100;

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, vertical, 0);

        transform.position += movement * 5 * Time.deltaTime;
    }

    public void Damage(int value)
    {
        Health -= value;

        Debug.Log("Player health: " + Health);
        
        if (Health <= 0)
        {
            Debug.Log("Player death");
        }
    }
}
using UnityEngine;

public class enemyHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private string enemyName;
    private int enemyHealth;
    private int enemyDamage;
    private float enemySpeed;
    void Start()
    {
        enemyName = gameObject.name;
        enemyHealth = 100;
        enemyDamage = 10;
        enemySpeed = 2.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        enemyHealth -= damage;
        Debug.Log(enemyName + " took " + damage + " damage! Remaining health: " + enemyHealth);
        if (enemyHealth <= 0)
        {
            Debug.Log(enemyName + " has been defeated!");
            Destroy(gameObject);
        }
        else
        {
            // Optionally, you can add some visual feedback for taking damage, like flashing the sprite.
            gameObject.GetComponent<SpriteRenderer>().color = Color.red;
            Invoke(nameof(ResetColor), 0.5f); // Reset color after a short delay
        }
    }

    private void ResetColor()
    {
        GetComponent<SpriteRenderer>().color = Color.white;
    }       
}

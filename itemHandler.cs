using UnityEngine;

public class itemHandler : MonoBehaviour
{
    private string itemName;
    private int itemHealth;
    void Start()
    {
        itemName = gameObject.name;
        itemHealth = 100;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        itemHealth -= damage;
        Debug.Log(itemName + " took " + damage + " damage! Remaining health: " + itemHealth);
        if (itemHealth <= 0)
        {
            Debug.Log(itemName + " has been defeated!");
            Destroy(gameObject);
        }
        else
        {
            // Optionally, you can add some visual feedback for taking damage, like flashing the sprite.
            gameObject.GetComponent<SpriteRenderer>().color = Color.yellow;
            Invoke(nameof(ResetColor), 0.5f); // Reset color after a short delay
        }
    }

    private void ResetColor()
    {
        GetComponent<SpriteRenderer>().color = Color.white;
    }  
}

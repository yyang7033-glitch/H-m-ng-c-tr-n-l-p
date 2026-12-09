using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public int healthRestoreAmount = 20;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           collision.GetComponent<Character>().TakeHealth(healthRestoreAmount);
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class Healer : MonoBehaviour, ICharacter
{
    void Start()
    {
        Move();
        Attack();
        TakeDamage(10);

    }
    public void Move()
    {
        Debug.Log("Healer moves carefully.");
    }
    public void Attack()
    {
        Debug.Log("Healer uses a magical attack.");
    }
    public void TakeDamage(int amount)
    {
        Debug.Log($"Healer takes {amount} damage but heals some of it.");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        
    }
}

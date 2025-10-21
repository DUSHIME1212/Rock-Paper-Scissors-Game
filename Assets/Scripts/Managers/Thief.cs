using UnityEngine;

public class Thief : MonoBehaviour, ICharacter
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Move();
        Attack();
        TakeDamage(15);

    }
    public void Move()
    {
        Debug.Log("Thief moves stealthily.");
    }
    public void Attack()
    {
        Debug.Log("Thief attacks from the shadows.");
    }
    public void TakeDamage(int amount)
    {
        Debug.Log($"Thief takes {amount} damage but evades some of it.");
    }
  

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;


public interface ICharacter
{
    void Move();
    void Attack();
    void TakeDamage(int amount);
}

public class Warrior : MonoBehaviour, ICharacter
{
    public void Move()
    {
        Debug.Log("warror move");
    }

    public void Attack()
    {
        Debug.Log("Warrior attacks");
    }

    public void TakeDamage(int amount)
    {
        Debug.Log($"Warrior akes {amount} damage.");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Move();
        Attack();
        TakeDamage(25);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

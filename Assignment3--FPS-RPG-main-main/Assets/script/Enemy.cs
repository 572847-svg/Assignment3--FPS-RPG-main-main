using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int Health = 100;

    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            Health -= 20;

            if (Health <= 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        rb.freezeRotation = false;
        transform.rotation = Quaternion.Euler
    }
}

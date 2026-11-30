using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Mouvements")]
    [SerializeField] private float speed = 10f;

    [Header("Dégâts")]
    [SerializeField] private int damage = 1;

    [SerializeField] private GameObject impactPrefab;

    private Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rigidbody.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Shot");
        //var hurtable = other.gameObject.GetComponent<IHurtable>();
        //if (hurtable != null) hurtable.Hurt(damage);

        //ObjectPools.Bullet.Release(this);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GetComponent<Player>() == null)
        {
            Instantiate(impactPrefab, transform.position, Quaternion.identity);
            ObjectPools.Bullet.Release(this);
        }
    }
}

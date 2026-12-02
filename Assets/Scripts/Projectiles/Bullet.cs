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
        //var hurtable = other.gameObject.GetComponent<IHurtable>();
        //if (hurtable != null) {
        //  hurtable.Hurt(damage);
        //  ObjectPools.BloodImpact.Place(transform.position, transform.rotation);
        //}

        ObjectPools.Bullet.Release(this);
        ObjectPools.BulletImpact.Place(transform.position, transform.rotation);
        //ObjectPools.BloodImpact.Place(transform.position, transform.rotation);
    }
}

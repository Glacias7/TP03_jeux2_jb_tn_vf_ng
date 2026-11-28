using UnityEngine;

public class BulletDeadZone : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        var bullet = collision.gameObject.GetComponent<Bullet>();
        if (bullet == null) return;

        ObjectPools.Bullet.Release(bullet);
    }
}

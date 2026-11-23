using UnityEngine;

public class Heart : MonoBehaviour
{
    private Pickup pickup;

    private void OnEnable()
    {
        pickup = GetComponent<Pickup>();
        pickup.DisappearRoutine(ObjectPools.PickupHealth);
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    var player = other.gameObject.GetComponent<Player>();
    //    if (player == null) return;

    //    player.MakeInvulnerable(5.0f);
    //    ObjectPools.CollectibleArmor.Release(this);
    //}
}

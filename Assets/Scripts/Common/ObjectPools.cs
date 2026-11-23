using UnityEngine;

public class ObjectPools : MonoBehaviour
{
    [Header("Entities")]
    

    [Header("Fx")]
    

    [Header("Collectibles")]
    [SerializeField] private ObjectPool pickupHealth;


    private static ObjectPools instance;
    private static ObjectPools Instance
    {
        get
        {
            if (instance == null) instance = Finder.ObjectPools;
            return instance;
        }
    }

    // Entities


    // Fx


    // Collectibles
    public static ObjectPool PickupHealth => Instance.pickupHealth;

}
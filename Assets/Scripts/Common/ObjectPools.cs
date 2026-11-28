using UnityEngine;

public class ObjectPools : MonoBehaviour
{
    [Header("Entities")]
    [SerializeField] private ObjectPool bullet;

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
    public static ObjectPool Bullet => Instance.bullet;

    // Fx


    // Collectibles

}
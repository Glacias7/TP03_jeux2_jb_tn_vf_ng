using UnityEngine;

public class ObjectPools : MonoBehaviour
{
    [Header("Entities")]
    [SerializeField] private ObjectPool bullet;

    [Header("Fx")]
    [SerializeField] private ObjectPool bulletImpact;
    [SerializeField] private ObjectPool bloodImpact;

    [Header("Collectibles")]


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
    public static ObjectPool BulletImpact => Instance.bulletImpact;
    public static ObjectPool BloodImpact => Instance.bloodImpact;

    // Collectibles

}
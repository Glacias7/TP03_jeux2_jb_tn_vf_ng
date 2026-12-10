using UnityEngine;

public class ObjectPools : MonoBehaviour
{
    [Header("Entities")]
    [SerializeField] private ObjectPool bullet;

    [Header("VFX")]
    [SerializeField] private ObjectPool bulletImpactFX;
    [SerializeField] private ObjectPool bloodImpactFX;
    [SerializeField] private ObjectPool explosionFX;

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
    public static ObjectPool BulletImpactFX => Instance.bulletImpactFX;
    public static ObjectPool BloodImpactFX => Instance.bloodImpactFX;
    public static ObjectPool ExplosionFX => Instance.explosionFX;

    // Collectibles

}
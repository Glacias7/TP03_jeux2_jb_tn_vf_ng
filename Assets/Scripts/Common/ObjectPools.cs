using UnityEngine;

public class ObjectPools : MonoBehaviour
{
    [Header("Entities")]
    

    [Header("Fx")]
    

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
    

    // Fx
    

    // Collectibles
    
}
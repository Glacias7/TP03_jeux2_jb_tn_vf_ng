using UnityEngine;
using System.Collections;

public class Pickup : MonoBehaviour
{
    [SerializeField] private float remainingAvailableTime = 6.0f;

    private void Awake()
    {
        
    }

    public void DisappearRoutine(ObjectPool objectPool)
    {
        IEnumerator Routine()
        {
            yield return new WaitForSeconds(remainingAvailableTime);

            if (objectPool != null && gameObject.activeSelf)
                objectPool.Release(this);
        }
        StartCoroutine(Routine());
    }
}

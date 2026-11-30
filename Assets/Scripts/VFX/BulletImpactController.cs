using UnityEngine;

public class BulletImpactController : MonoBehaviour
{
    private Animator animator;
    private float animationLength;
    void Start()
    {
        animator = GetComponent<Animator>();
        animationLength = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
        animator.Play("BulletImpactAnimation");
        Destroy(gameObject, animationLength);
    }
}

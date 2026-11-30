using UnityEngine;

public class BulletImpactController : MonoBehaviour
{
    private Animator animator;
    private float animationLength;
    void Start()
    {
        // https://damiandabrowski.medium.com/crafting-immersive-damage-visual-effects-with-animated-sprites-in-unity-4a32321b6c05
        animator = GetComponent<Animator>();
        animationLength = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
        animator.Play("BulletImpactAnimation");
        Destroy(gameObject, animationLength);
    }
}

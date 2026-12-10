using System.Collections;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private AnimationClip animationClip;

    private Animator animator;
    private float animationLength;
    public bool playingAnimation = false;

    void Awake()
    {
        // https://damiandabrowski.medium.com/crafting-immersive-damage-visual-effects-with-animated-sprites-in-unity-4a32321b6c05
        animator = GetComponent<Animator>();
        animationLength = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
    }

    private void OnEnable()
    {
        playingAnimation = true;
        animator.Play(animationClip.name);
        StartCoroutine(ReleaseAnimation());
    }

    private IEnumerator ReleaseAnimation()
    {
        yield return new WaitForSeconds(animationLength);

        playingAnimation = false;
        ObjectPools.BulletImpactFX.Release(this);
    }
}

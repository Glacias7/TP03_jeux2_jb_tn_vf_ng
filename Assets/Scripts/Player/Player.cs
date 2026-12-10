using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IHurtable
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int bullets = 10;

    [Header("Inputs")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference shootBulletAction;

    [Header("Sprites")]
    [SerializeField] Sprite loadedGun;
    [SerializeField] Sprite loadingGun;

    [Header("Sons")]
    [SerializeField] private AudioClip reloadClip;
    private AudioSource audioSource;

    private bool isReloading = false;
    private bool isAlive = true;
    private int bulletsAvailable;
    private Rigidbody2D rigidbody;
    private GameObject projectileSpawnPoint;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        bulletsAvailable = bullets;
        rigidbody = GetComponent<Rigidbody2D>();
        audioSource = gameObject.AddComponent<AudioSource>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        projectileSpawnPoint = transform.Find("ProjectileSpawnPoint").gameObject;
    }

    private void Update()
    {
        if (!isAlive)
        {
            rigidbody.linearVelocity = Vector2.zero;
            return;
        }
        
        if (Finder.PauseController.IsPaused) return;

        UpdatePlayerLook();
        UpdatePlayerMove();

        if (shootBulletAction.action.triggered && bulletsAvailable > 0 && !isReloading)
        {
            bulletsAvailable -= 1;
            ObjectPools.Bullet.Place(projectileSpawnPoint.transform.position, projectileSpawnPoint.transform.rotation);
        }

        if (bulletsAvailable <= 0 && !isReloading)
        {
            Reloading();
        }
    }

    void UpdatePlayerLook()
    {
        var lookInput = look.action.ReadValue<Vector2>();
        var rotation = rigidbody.rotation;

        //https://docs.unity3d.com/Packages/com.unity.inputsystem@1.0/manual/HowDoI.html
        if (Gamepad.all.Count > 0)
        {
            // Rotate with gamepad
            if (lookInput.sqrMagnitude < 0.01f) return;

            rotation = Mathf.Atan2(lookInput.y, lookInput.x);
        }
        else
        {
            // Rotate with mouse
            //https://gamedevbeginner.com/how-to-convert-the-mouse-position-to-world-space-in-unity-2d-3d/
            var worldPosition = Camera.main.ScreenToWorldPoint(lookInput);
            rotation = Mathf.Atan2(worldPosition.y - rigidbody.position.y, worldPosition.x - rigidbody.position.x);
        }

        rotation = rotation * Mathf.Rad2Deg;

        rigidbody.rotation = rotation;
    }

    void UpdatePlayerMove()
    {
        var moveInput = move.action.ReadValue<Vector2>();

        var velocity = rigidbody.linearVelocity;
        velocity = moveInput * moveSpeed;

        rigidbody.linearVelocity = velocity;
    }

    public Vector2 GetVelocity()
    {
        return rigidbody.linearVelocity;
    }

    private void Reloading()
    {
        IEnumerator Routine()
        {
            spriteRenderer.sprite = loadingGun;
            isReloading = true;
            audioSource.PlayOneShot(reloadClip);

            yield return new WaitForSeconds(3f);

            spriteRenderer.sprite = loadedGun;
            bulletsAvailable = bullets;
            isReloading = false;
        }

        StartCoroutine(Routine());
    }

    public void Hurt()
    {
        spriteRenderer.enabled = false;
        isAlive = false;
        var anim = ObjectPools.BloodImpactFX.Place(transform.position, transform.rotation);
        StartCoroutine(GameOver(anim.GetComponent<AnimationController>()));
    }

    private IEnumerator GameOver(AnimationController anim)
    {
        yield return new WaitUntil(() => !anim.playingAnimation);

        // Changer lorsque la gestion des niveau sera faite. Recommencer le niveau actuelle ou du debut?
        Finder.AppController.LoadLevel2();
    }
}

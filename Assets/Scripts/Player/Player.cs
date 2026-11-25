using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Inputs")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference shootBulletAction;

    private Rigidbody2D rigidbody;
    private GameObject projectileSpawnPoint;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        projectileSpawnPoint = GameObject.Find("ProjectileSpawnPoint");
    }

    private void Update()
    {
        UpdatePlayerLook();
        UpdatePlayerMove();

        if (shootBulletAction.action.triggered)
            ObjectPools.Bullet.Place(projectileSpawnPoint.transform.position, projectileSpawnPoint.transform.rotation);
    }

    void UpdatePlayerLook()
    {
        var lookInput = look.action.ReadValue<Vector2>();
        var rotation = rigidbody.rotation;

        //https://docs.unity3d.com/Packages/com.unity.inputsystem@1.0/manual/HowDoI.html
        if (Gamepad.all.Count > 0)
        {
            // Rotate with gamepad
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
}

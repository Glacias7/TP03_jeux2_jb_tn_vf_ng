using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;

    private void Update()
    {
        UpdatePlayerLook();
    }

    void UpdatePlayerLook()
    {
        
    }
}

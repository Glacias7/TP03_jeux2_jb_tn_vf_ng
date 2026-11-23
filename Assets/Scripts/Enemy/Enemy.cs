using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //Behaviour
    [SerializeField] private string currentState;
    private Stack<IEnemyState> stateStack;
    
    //Navigation
    
    private void Update()
    {
        currentState = stateStack.Peek().ToString();
        stateStack.Peek().Update();
    }
    
    // public void NavigateTo(IDestination destination)
    // {
    //     IEnumerator Routine()
    //     {
    //         // The NavMeshAgent needs time to initialize. Wait for it to be ready before issuing a command.
    //         while (!navAgent.FindPath()) yield return null;
    //
    //         // Issue the navigate command.
    //         navMeshAgent.SetDestination(destination.Position);
    //     }
    //
    //     StartCoroutine(Routine());
    // }
}

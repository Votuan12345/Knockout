using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NpcController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    
    public NpcStateMachine FSM { get; private set; }
    public NavMeshAgent Agent => agent;
    
    private void Awake()
    {
        FSM = new NpcStateMachine(this, animator, agent);
    }

    private void Start()
    {
        FSM.ChangeState(FSM.IdleState);
    }
}

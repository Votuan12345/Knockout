using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class NpcController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private List<GameObject> skins = new List<GameObject>();
    [SerializeField] private TextMeshPro nameTxt;
    
    public NpcStateMachine FSM { get; private set; }
    public NavMeshAgent Agent => agent;
    
    private void Awake()
    {
        FSM = new NpcStateMachine(this, animator, agent);
        agent.speed = moveSpeed;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
    }

    private void Start()
    {
        RandomSkin();
        FSM.ChangeState(FSM.IdleState);
    }

    private void Update()
    {
        FSM.OnUpdate();
    }

    private void RandomSkin()
    {
        if (skins.Count < 0) return;
        
        int index = UnityEngine.Random.Range(0, skins.Count);
        for (int i = 0; i < skins.Count; i++)
        {
            if(i == index) skins[i].SetActive(true);
            else skins[i].SetActive(false);
        }
    }
}

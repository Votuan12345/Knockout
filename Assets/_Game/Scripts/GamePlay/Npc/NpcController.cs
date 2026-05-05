using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class NpcController : MonoBehaviour, ICharacterActor
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private List<GameObject> skins = new List<GameObject>();
    [SerializeField] private TextMeshPro nameTxt;
    [SerializeField] private NpcHitReaction hitReaction;
    [SerializeField] private CharacterAttackController attackController;
    [SerializeField] private CharacterEvents events;
    [SerializeField] private AttackTrigger attackTrigger;
    [SerializeField] private List<Transform> targets;
    [SerializeField] private CharacterEvents characterEvents;
    
    private readonly List<Transform> targetsTemp = new List<Transform>();
    private Vector3 startPos;
    private Rigidbody rb;
    public bool IsPlayer { get; set; }
    public Transform Transform { get; }
    public bool CanAttack { get; set; }
    public StateMachine Fsm => FSM;
    
    public NpcStateMachine FSM { get; private set; }
    public NavMeshAgent Agent => agent;
    public CharacterActionController ActionController { get; }
    public NpcHitReaction HitReaction => hitReaction;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        FSM = new NpcStateMachine(this, animator, agent);
        agent.speed = moveSpeed;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;

        CanAttack  = true;
        IsPlayer = false;
        
        characterEvents.Init(this);
    }

    private void Start()
    {
        RandomSkin();
        
        startPos = transform.position;
        attackController.Init(this, transform);      
        hitReaction.Init(this, rb);
        
        attackController.SetAttackSource(new NpcAttackSource(attackTrigger));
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
    
    public void EndHit()
    {
        hitReaction.EndHit();
        DelayEndHit().Forget();
    }
    
    public void HitTaken(HitInfo hit)
    {
        CanAttack = true;
        attackController.ShowAttackEffect(false);
        FSM.ChangeState(FSM.HitState);
    }
    
    public async UniTask DelayEndHit()
    {
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: token);

            if (!agent.isOnNavMesh)
            {
                transform.position = startPos;
            }
            
            FSM.ChangeState(FSM.IdleState);
        }
        catch (OperationCanceledException) { }
    }
    
    public void ResetAttack()
    {
        FSM.ChangeState(FSM.IdleState);

        ResetAttackAsync().Forget();
    }
    
    private async UniTask ResetAttackAsync()
    {
        var token = this.GetCancellationTokenOnDestroy();

        if (CanAttack) return;

        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f), cancellationToken: token);
            CanAttack = true;
            attackController.ShowAttackEffect(false);
        }
        catch (OperationCanceledException) { }
    }
    
    public void TakeDamage()
    {
        attackController.Anim_OnAttack();
        attackController.ShowAttackEffect(true);
    }

    public bool CheckAttack()
    {
        if (FSM.CurrentState == FSM.HitState) return false;
        if(CanAttack == false) return false;
        
        return attackTrigger.HasTargets;
    }

    public Transform GetTarget()
    {
        targetsTemp.Clear();
        foreach (var t in targets)
        {
            if(!t.gameObject.activeSelf || t == transform) continue;
            targetsTemp.Add(t);
        }
        
        if (targetsTemp.Count == 0) return null;
        
        int index = UnityEngine.Random.Range(0, targetsTemp.Count);
        return targetsTemp[index];
    }
    
    private void OnEnable()
    {
        FSM.ChangeState(FSM.IdleState);
    }
    
    private void OnDisable()
    {
        CanAttack = true;
        attackController.ShowAttackEffect(false);
        
        if(FSM.CurrentState == FSM.HitState)
        {
            hitReaction.EndHit();
        }
    }

    [Button("Get State")]
    private void GetState()
    {
        Debug.Log("Get State: " + FSM.CurrentState.ToString());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConst.WallTag))
        {
            if (FSM.CurrentState == FSM.HitState)
            {
                EndHit();
            }
        }
    }
}

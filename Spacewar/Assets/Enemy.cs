using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// NavMesh 기반 순찰·추적·발사를 시험하는 적 컴포넌트입니다. HUD 테스트 씬에서 사용됩니다.
// 현재 갱신 메서드 이름이 Uodate이므로 Unity의 Update 콜백으로 자동 실행되지 않습니다.
public class Enemy : MonoBehaviour
{
    // 이동을 담당할 에이전트와 추적 대상, 지면·플레이어 감지 레이어입니다.
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround,whatIsPlayer;

    // 임의 순찰 목적지와 해당 목적지 선택 여부, 탐색 반경입니다.
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    // 발사 간격(초)과 다음 발사가 가능한지 나타내는 상태입니다.
    public float timeBetweenAttacks;
    bool alreadyAttacked;

    public GameObject projectile;

    public float health;

    // 시야·공격 반경 안에 플레이어 레이어의 콜라이더가 있는지 검사합니다.
    public float sightRange, attackRange;
    public bool playerInSightRange,playerInAttackRange;

    // 이름이 PlayerOnj인 오브젝트와 자신의 NavMeshAgent를 찾아 보관합니다.
    private void Awake(){
        player = GameObject.Find("PlayerOnj").transform;
        agent = GetComponent<NavMeshAgent>();
    }
    // 감지 범위에 따라 순찰·추적·공격을 고르는 로직입니다. 현재 이름 오타로 자동 갱신되지 않습니다.
    private void Uodate(){
        playerInSightRange = Physics.CheckSphere(transform.position,sightRange,whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position,attackRange,whatIsPlayer);

        if(!playerInSightRange && !playerInAttackRange) Patroling();
        if(playerInSightRange && !playerInAttackRange) ChasePlayer();
        if(playerInSightRange && playerInAttackRange) AttackPlayer();
    }

    // 목적지가 없으면 새로 선택하고 도착할 때까지 NavMeshAgent를 이동시킵니다.
    private void Patroling(){
        if(!walkPointSet) SearchWalkPoint();

        if(walkPointSet)
            agent.SetDestination(walkPoint);
        
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if(distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;

    }
    // 주변 임의 위치에서 아래로 레이캐스트해 지면이 있는 순찰 목적지를 선택합니다.
    private void SearchWalkPoint(){
        float randomZ = Random.Range(-walkPointRange,walkPointRange);
        float randomX = Random.Range(-walkPointRange,walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX,transform.position.y,transform.position.z+randomZ);

        if(Physics.Raycast(walkPoint,-transform.up,2f,whatIsGround))
             walkPointSet = true;
    }

    // 현재 플레이어 위치를 이동 목적지로 지정합니다.
    private void ChasePlayer(){
        agent.SetDestination(player.position);
    }
    // 이동을 멈추고 플레이어를 향한 뒤, 재사용 대기 상태가 아니면 탄환에 전방·상방 힘을 줍니다.
    private void AttackPlayer(){
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if(!alreadyAttacked){
            //Attack code here
            Rigidbody rb = Instantiate(projectile,transform.position,Quaternion.identity).GetComponent<Rigidbody>();
            rb.AddForce(transform.forward*32f,ForceMode.Impulse);
            rb.AddForce(transform.up*8f,ForceMode.Impulse);

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack),timeBetweenAttacks);
        }
    }

    // 발사 간격이 지난 뒤 다음 공격을 허용합니다.
    private void ResetAttack(){
        alreadyAttacked = false;
    }

    // 체력을 줄이고 0 이하가 되면 0.5초 뒤 제거를 예약합니다. 호출 연결은 별도로 필요합니다.
    public void TakeDamege(int damage){
        health -= damage;

        if(health <=0) Invoke(nameof(DestroyEnemy),0.5f);
    }
    // 적 오브젝트를 제거합니다.
    private void DestroyEnemy(){
        Destroy(gameObject);
    }
}   

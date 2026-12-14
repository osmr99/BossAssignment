using System.Collections;
using System.Timers;
using UnityEngine;
using UnityEngine.AI;

public class BossBehaviorScript : MonoBehaviour
{
    public enum EnemyStates
    {
        IDLE,
        CHASE,
        CHARGE,
        MELEE,
        JUMP,
        BARRAGE,
        RECOVER
    }

    [Header("References")]
    NavMeshAgent agent;
    public EnemyStates enemyStates = EnemyStates.IDLE;
    public float nextBarrageTime;
    public float chargeTime;
    public float jumpTime;
    Transform playerLocation;
    [SerializeField] Transform arenaCenter;
    [SerializeField] Transform arenaHigh;
    [SerializeField] Transform fireProjectileSpawn;
    [SerializeField] Rigidbody fireProjectile;
    Animator anim;

    [Header("Movement")]
    public float bossMoveSpeed;
    //public float bossTurnSpeed;

    [Header("Melee")]
    public float meleeRange;
    public int meleeDamage;
    public float meleePlayerChance;

    [Header("Charge")]
    //public float chargeRange;
    public float chargeWindupTime;
    public float chargeDuration;
    //public float chargeRate;
    public float chargePlayerChance;

    [Header("Jump and Fireball Barrage")]
    public float jumpInterval;
    public float jumpDuration;
    //public float jumpHeight;
    public float barrageAmount;
    public float barrageCooldown;
    public float originalFireballAmount;
    public float fireballAmount;
    public float angleSpread;
    public float barragePlayerChance;
    public int fireSpeed;

    [Header("Other")]
    public bool afterFirstCutscene = false;
    public GameObject meleeSphere;
    public bool chasingPlayer;
    public bool busy = true;
    public int attacksOrder;
    public float distRemaining;
    float elapsedTime;
    bool theCharge = false;
    Vector3 tempPlayerSpot;
    bool theJump = false;
    Rigidbody rb;
    AttackIndicatorScript indicator;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        playerLocation = GameObject.Find("Player").transform;
        anim = GetComponentInChildren<Animator>();
        agent.SetDestination(playerLocation.position);
        chasingPlayer = true;
        rb = GetComponent<Rigidbody>();
        indicator = FindFirstObjectByType<AttackIndicatorScript>();
    }

    private void Start()
    {
        meleeSphere.SetActive(false);
        StartCoroutine(FirstChase());
        fireballAmount = originalFireballAmount;
    }

    private void Update()
    {
        distRemaining = Vector3.Distance(transform.position, playerLocation.position);
        elapsedTime += Time.deltaTime;

        if(chasingPlayer)
        {
            agent.SetDestination(playerLocation.position);
            //enemyStates = EnemyStates.CHASE;
        }

        if (theCharge)
        {
            anim.SetBool("Chasing", true);
            anim.SetFloat("Speed", bossMoveSpeed);
            transform.position = Vector3.Lerp(transform.position, tempPlayerSpot, elapsedTime / chargeDuration);
        }

        if(theJump)
        {
            StopMoving();
            transform.position = Vector3.Lerp(transform.position, arenaHigh.position, elapsedTime / jumpDuration);
        }

        if(!afterFirstCutscene)
        {
            if(Vector3.Distance(transform.position, playerLocation.position) < meleeRange)
            {
                StartCoroutine(CloseMeleeAttack());
                chasingPlayer = false;
                afterFirstCutscene = true;
            }
        }
        else
        {
            Debug.Log("Am I stuck here 1?");
            if(enemyStates == EnemyStates.IDLE && !busy)
            {
                Debug.Log("Am I stuck here 2?");
                if (attacksOrder > 3)
                    attacksOrder = 1;
                switch (attacksOrder)
                {
                    case 1: // CHASING
                        Debug.Log("Am I stuck here 3?");
                        Walking();
                        if (Vector3.Distance(transform.position, playerLocation.position) < meleeRange)
                        {
                            StartCoroutine(CloseMeleeAttack());
                            chasingPlayer = false;
                        }
                        break;
                    case 2: // CHARGING
                        Debug.Log("Am I stuck here 4?");
                        StartCoroutine(Attack());
                        break;
                    case 3: // FIREBALLS
                        Debug.Log("Am I stuck here 5?");
                        StartCoroutine(JumpAndFireballAttack());
                        break;
                }
            }
        }
    }

    IEnumerator CloseMeleeAttack()
    {
        busy = true;
        enemyStates = EnemyStates.MELEE;
        StopMoving();
        FacePlayer();
        indicator.theIndicator(1);
        yield return new WaitForSeconds(0.5f);
        anim.SetTrigger("Melee");
        yield return new WaitForSeconds(1.3f + meleePlayerChance);
        DoneAttacking();
    }

    IEnumerator Attack()
    {
        busy = true;
        enemyStates = EnemyStates.CHARGE;
        StopMoving();
        FacePlayer();
        indicator.theIndicator(2);
        yield return new WaitForSeconds(chargeWindupTime);
        Charging();
        theCharge = true;
        elapsedTime = 0;
        yield return new WaitForSeconds(chargeDuration / 4);
        theCharge = false;
        StopMoving();
        yield return new WaitForSeconds(chargePlayerChance);
        agent.enabled = true;
        DoneAttacking();



    }

    IEnumerator JumpAndFireballAttack()
    {
        busy = true;
        enemyStates = EnemyStates.JUMP;
        agent.enabled = false;
        indicator.theIndicator(3);
        FaceCenter();
        yield return new WaitForSeconds(jumpInterval);
        elapsedTime = 0;
        theJump = true;
        yield return new WaitForSeconds(jumpDuration * 0.5f);
        theJump = false;
        StartFall();
        yield return new WaitForSeconds(jumpDuration * 0.5925f);
        StopFall();
        StartCoroutine(SpawningFireball());
    }

    IEnumerator SpawningFireball()
    {
        Rigidbody _fire;
        float angleStep = angleSpread / fireballAmount - 1;
        float startAngle = -angleSpread / 2f;
        for(int i = 0; i < barrageAmount; i++)
        {
            int rng = Random.Range(-15, 11);
            fireballAmount += rng;
            Debug.Log("Barrage # " + i + 1);
            for (int x = 0; x < fireballAmount; x++)
            {
                float _angle = startAngle + angleStep * x;
                Quaternion _rotation = Quaternion.AngleAxis(_angle, Vector3.up);
                Vector3 _direction = _rotation * transform.forward;
                _fire = Instantiate(fireProjectile, fireProjectileSpawn.position, Quaternion.LookRotation(_direction)) as Rigidbody;
                _fire.AddForce(_direction * fireSpeed);
            }
            Debug.Log("On Cooldown...");
            fireballAmount = originalFireballAmount;
            yield return new WaitForSeconds(barrageCooldown);
        }
        Debug.Log("Done barraging");
        yield return new WaitForSeconds(barragePlayerChance);
        agent.enabled = true;
        DoneAttacking();
    }

    public void FacePlayer()
    {
        Vector3 lookPosition = new Vector3(playerLocation.position.x, transform.position.y, playerLocation.position.z);
        transform.LookAt(lookPosition);
    }

    public void FaceCenter()
    {
        Vector3 lookPosition = new Vector3(arenaCenter.position.x, transform.position.y, arenaCenter.position.z);
        transform.LookAt(lookPosition);
    }

    void StartFall()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void StopFall()
    {
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void StopMoving()
    {
        Debug.Log("StopMoving");
        chasingPlayer = false;
        agent.speed = 0;
        anim.SetBool("Chasing", false);
        anim.SetFloat("Speed", 0);
    }

    void Walking()
    {
        Debug.Log("Walking");
        chasingPlayer = true;
        agent.speed = bossMoveSpeed;
        anim.SetBool("Chasing", true);
        anim.SetFloat("Speed", bossMoveSpeed);
    }

    void Charging()
    {
        Debug.Log("Charging");
        anim.SetTrigger("Melee");
        agent.enabled = false;
        tempPlayerSpot = playerLocation.position;
    }

    IEnumerator FirstChase()
    {
        yield return new WaitForSeconds(1.5f);
        FacePlayer();
        //enemyStates = EnemyStates.CHASE;
        Walking();
    }

    void DoneAttacking()
    {
        Debug.Log("Done attacking");
        chasingPlayer = false;
        busy = false;
        enemyStates = EnemyStates.IDLE;
        attacksOrder++;
    }
}

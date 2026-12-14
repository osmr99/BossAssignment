using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public struct ComboStep
{
    public string animTrigger;
    public AnimationClip clip;
    public float animSpeed;
    [Range(0.3f, 1)] public float lockPercent;
}

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] ComboStep[] combo;
    static readonly int attackHash = Animator.StringToHash("IsAttacking");

    public float comboWindow = 0.35f;
    PlayerController playerController;
    [SerializeField] Animator anim;

    [Header("Combo Step Controller")]
    public int[] triggerHashes;
    [SerializeField] int step;
    [SerializeField] private float lockTimer;
    [SerializeField] private float windowTimer;

    [SerializeField] Player_Inputs playerInputs;

    public bool isAttacking => lockTimer > 0;

    PlayerHealthScript healthScript;

    private void Awake()
    {
        playerInputs = new Player_Inputs();
        playerController = GetComponent<PlayerController>();
        anim = GetComponentInChildren<Animator>();
        triggerHashes = new int[combo.Length];
        for (int i = 0; i < triggerHashes.Length; i++)
            triggerHashes[i] = Animator.StringToHash(combo[i].animTrigger);
        healthScript = GetComponent<PlayerHealthScript>();
    }

    private void OnEnable()
    {
        playerInputs.Enable();
        playerInputs.Player.Attack.performed += OnAttack;
    }

    private void OnDisable()
    {
        playerInputs.Disable();
        playerInputs.Player.Attack.performed -= OnAttack;
    }


    private void Update()
    {
        if(isAttacking)
        {
            lockTimer -= Time.deltaTime;
            if(lockTimer <= 0)
            {
                anim.SetBool(attackHash, false);
                windowTimer = comboWindow;
            }

        }
        else if(windowTimer > 0)
        {
            windowTimer -= Time.deltaTime;
            if(windowTimer <= 0)
                step = 0;
        }

        if (healthScript.isDead)
            OnDisable();
    }
    void OnAttack(InputAction.CallbackContext ctx)
    {
        if (isAttacking) return;
        ComboStep cs = combo[step];
        float _speed = cs.animSpeed > 0 ? cs.animSpeed : 1;
        float _percent = cs.lockPercent > 0.3 ? cs.lockPercent : 1;

        anim.SetTrigger(triggerHashes[step]);
        anim.SetBool(attackHash, true);

        lockTimer = (cs.clip.length / _speed) * _percent;
        windowTimer = 0;

        step++;
        if(step >= combo.Length)
            step = 0;
    }
}

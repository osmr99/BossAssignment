using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem.Processors;

public class BossHealthScript : MonoBehaviour
{
    [SerializeField] Animator anim;
    public int bossMaxHealth;
    public int bossHealth;
    public int hitDamage;

    [Header("Skin Mesh Materials")]
    public SkinnedMeshRenderer skin;
    public Material baseMat;
    public Material hitFlashMat;

    [Header("Stun Timer")]
    public float stunTimer = 0.25f;
    [SerializeField] private float _stun;

    [Header("UI")]
    [SerializeField] Image hpBar;

    BossBehaviorScript behaviorScript;
    public float myDuration;
    float elapsedTime;
    float percentageComplete;
    public bool isDead = false;
    Manager manager;

    private void Awake()
    {
        skin = GetComponentInChildren<SkinnedMeshRenderer>();
        anim = GetComponentInChildren<Animator>();
        behaviorScript = GetComponent<BossBehaviorScript>();
        hpBar.fillAmount = 1;
        manager = FindFirstObjectByType<Manager>();
    }

    // Update is called once per frame
    void Update()
    {

        if(_stun > 0) _stun -= Time.deltaTime;
        else _stun = 0;

        elapsedTime += Time.deltaTime;
        percentageComplete = elapsedTime / myDuration;

        float hpMath = (float)bossHealth / (float)bossMaxHealth;
        float hpMathTwo = hpMath + (float)hitDamage / 100f;

        hpBar.fillAmount = Mathf.Lerp(hpMathTwo, hpMath, Mathf.SmoothStep(0, 1, percentageComplete));
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "SwordHitVolume" && _stun <= 0 && !isDead)
        {
            _stun = stunTimer;
            StartCoroutine(TakeDamage());
        }
    }

    IEnumerator TakeDamage()
    {
        elapsedTime = 0;
        bossHealth -= hitDamage;
        if(bossHealth > 0)
        {
            //behaviorScript.FacePlayer();
            skin.material = hitFlashMat;
            yield return new WaitForSeconds(0.1f);
            skin.material = baseMat;
        }

        else
        {
            isDead = true;
            anim.SetTrigger("Dead");
            yield return new WaitForSeconds(0.25f);
            manager.ReloadScene(true);
        }
    }
}

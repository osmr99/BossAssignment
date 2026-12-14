using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthScript : MonoBehaviour
{
    public int maxHP;
    public int currentHP;
    public bool isDead = false;
    public float invTime;
    public float invTimeReal;
    BossBehaviorScript bossBehaviorScript;
    BossHealthScript bossHealthScript;
    public float myDuration;
    public Image hpBar;
    float elapsedTime;
    float percentageComplete;
    float theNum;
    Manager manager;

    private void Awake()
    {
        bossBehaviorScript = FindFirstObjectByType<BossBehaviorScript>();
        bossHealthScript = FindFirstObjectByType<BossHealthScript>();
        manager = FindFirstObjectByType<Manager>();
    }

    private void Start()
    {
        invTimeReal = 0;
        hpBar.fillAmount = 1;
    }

    private void Update()
    {
        if(invTimeReal >= 0)
            invTimeReal -= Time.deltaTime;

        elapsedTime += Time.deltaTime;
        float percentageComplete = elapsedTime / myDuration;

        float hpMath = (float)currentHP / (float)maxHP;
        float hpMathTwo = hpMath + theNum / 100f;

        hpBar.fillAmount = Mathf.Lerp(hpMathTwo, hpMath, Mathf.SmoothStep(0, 1, percentageComplete));


    }

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "MeleeSphere" && invTimeReal < 0 && !bossHealthScript.isDead)
        {
            StartCoroutine(DamageMelee());
        }
        if(other.gameObject.tag == "Boss" && invTimeReal < 0 && !bossHealthScript.isDead)
        {
            StartCoroutine(ContactDamage());
        }
        if(other.gameObject.tag == "Fireball" && invTimeReal < 0 && !bossHealthScript.isDead)
        {
            StartCoroutine(FireballDamage());
        }
    }

    IEnumerator DamageMelee()
    {
        invTimeReal = invTime;
        elapsedTime = 0;
        currentHP -= bossBehaviorScript.meleeDamage;
        theNum = bossBehaviorScript.meleeDamage;
        if (currentHP <= 0)
        {
            isDead = true;  
            yield return new WaitForSeconds(0.25f);
            manager.ReloadScene(false);
        }
    }

    IEnumerator ContactDamage()
    {
        invTimeReal = invTime;
        elapsedTime = 0;
        currentHP -= 10;
        theNum = 10;
        if (currentHP <= 0)
        {
            isDead = true;
            yield return new WaitForSeconds(0.25f);
            manager.ReloadScene(false);
        }
    }

    IEnumerator FireballDamage()
    {
        invTimeReal = invTime / 2;
        elapsedTime = 0;
        currentHP -= 5;
        theNum = 5;
        if (currentHP <= 0)
        {
            isDead = true;
            yield return new WaitForSeconds(0.25f);
            manager.ReloadScene(false);
        }
    }
}

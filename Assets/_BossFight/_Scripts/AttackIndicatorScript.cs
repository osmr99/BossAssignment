using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class AttackIndicatorScript : MonoBehaviour
{
    [SerializeField] Material[] colors;
    MeshRenderer meshRenderer;
    public float myTime;
    Vector3 smal;
    Vector3 biG;
    float elapsedTime;
    float percentageComplete;
    int attackId = 0;


    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        smal = new Vector3(0.0f, 0.0f, 0.0f);
        biG = new Vector3(2f, 2f, 2f);
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        switch (attackId)
        {
            case 0:
                transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                break;
            case 1:
                percentageComplete = elapsedTime / myTime;
                meshRenderer.material = colors[3];
                transform.localScale = Vector3.Lerp(smal, biG, percentageComplete);
                //meshRenderer.material.Lerp(colors[1], colors[0], percentageComplete);
                break;
            case 2:
                percentageComplete = elapsedTime / myTime;
                meshRenderer.material = colors[2];
                transform.localScale = Vector3.Lerp(smal, biG, percentageComplete);
                //meshRenderer.material.Lerp(colors[2], colors[0], percentageComplete);
                break;
            case 3:
                percentageComplete = elapsedTime / myTime;
                meshRenderer.material = colors[1];
                transform.localScale = Vector3.Lerp(smal, biG, percentageComplete);
                //meshRenderer.material.Lerp(colors[3], colors[0], percentageComplete);
                break;
        }

        
    }

    public void theIndicator(int id)
    {
        switch(id)
        {
            case 1:
                StartCoroutine(Melee());
                break;
            case 2:
                StartCoroutine(Charge());
                break;
            case 3:
                StartCoroutine(Barrage());
                break;
        }
    }

    IEnumerator Melee()
    {
        meshRenderer.material = colors[1];
        elapsedTime = 0;
        attackId = 1;
        yield return new WaitForSeconds(myTime * 0.95f);
        attackId = 0;
    }

    IEnumerator Charge()
    {
        meshRenderer.material = colors[2];
        elapsedTime = 0;
        attackId = 2;
        yield return new WaitForSeconds(myTime * 0.95f);
        attackId = 0;
    }

    IEnumerator Barrage()
    {
        meshRenderer.material = colors[3];
        elapsedTime = 0;
        attackId = 3;
        yield return new WaitForSeconds(myTime * 0.95f);
        attackId = 0;
    }
}

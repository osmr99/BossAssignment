using UnityEngine;

public class BossAnimEventsScript : MonoBehaviour
{
    BossBehaviorScript behaviorScript;

    private void Awake()
    {
        behaviorScript = GetComponentInParent<BossBehaviorScript>();
    }

    public void MeleeSphere()
    {
        behaviorScript.meleeSphere.SetActive(!behaviorScript.meleeSphere.activeInHierarchy);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    [SerializeField] GameObject YouWon;
    [SerializeField] GameObject YouLost;
    public void ReloadScene(bool wonOrLost)
    {
        StartCoroutine(Loading());
        if (wonOrLost)
            YouWon.SetActive(true);
        else
            YouLost.SetActive(true);
    }

    IEnumerator Loading()
    {
        yield return new WaitForSeconds(6f);
        SceneManager.LoadScene("bossArena01");
    }
}

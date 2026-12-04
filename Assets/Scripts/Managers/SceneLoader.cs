using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(LoadingScreenDelay(0.1f));
    }

    // IT'S TOO FAST
    private IEnumerator LoadingScreenDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadSceneAsync(GameManager.Instance.ScenePath);
    }
}

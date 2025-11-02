
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
public class Portal : MonoBehaviour
{
    [SerializeField] float secondsToLoad = 2f;
    public GameObject player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GetComponent<Animator>().SetTrigger("open");    
        StartCoroutine(WaitAndLoad());
}

private IEnumerator WaitAndLoad()
{
    yield return new WaitForSeconds(secondsToLoad);
    StartLoadingNextLevel();
}

    public void StartLoadingNextLevel()
    {
        if (player != null)
    {
        Destroy(player);
    }
        GetComponent<Animator>().SetTrigger("close");
        StartCoroutine(LoadNextLevel());
    }
    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(secondsToLoad);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = currentSceneIndex - 1;
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}
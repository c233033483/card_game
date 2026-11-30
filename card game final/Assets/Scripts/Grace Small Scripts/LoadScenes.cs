using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LoadScenes : MonoBehaviour
{

    [SerializeField] private string sceneName;

    public void LoadScene()
    {
        StartCoroutine(LoadSceneAfterDelay());
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene(sceneName);
    }
}
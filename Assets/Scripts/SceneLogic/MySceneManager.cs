using System.Collections;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class MySceneManager : MonoBehaviour
{
    [SerializeField] private ScriptableEvents transition;
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadNextScene(sceneName));
    }
    
    public void ReloadScene()
    {
        StartCoroutine(LoadNextScene(SceneManager.GetActiveScene().name));
    }

    public void QuitGame()
    {
        StartCoroutine(QuitTransition());
    }

    private IEnumerator LoadNextScene(string sceneName)
    {
        transition.Raise();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(sceneName);
    }
    private IEnumerator QuitTransition()
    {
        transition.Raise();
        yield return new WaitForSeconds(1);
        Application.Quit();
    }
    
}

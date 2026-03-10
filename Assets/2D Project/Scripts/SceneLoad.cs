using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void loadScene()
    {
        StartCoroutine(_loadScene());

        IEnumerator _loadScene()
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(1);
            while (!loadOperation.isDone) 
            {
            yield return null;
            }
        }
       
        GameObject playObj = GameObject.Find("Player");
    }

    public void loadCredits()
    {
        StartCoroutine(_loadCredits());
       
        IEnumerator _loadCredits()
        {
            SceneManager.LoadScene(3);
            yield return new WaitForSeconds(5f);
            SceneManager.LoadScene(0);

        }

    }

    public void loadMenu()
    {
        SceneManager.LoadScene(0);
    }
}

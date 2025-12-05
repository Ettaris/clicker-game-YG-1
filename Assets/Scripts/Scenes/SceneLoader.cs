using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;
    public TransitionFader fader;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

 

    public void LoadSceneSmooth(string sceneName)
    {
        if (fader == null) { fader = FindFirstObjectByType<TransitionFader>(); }
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        if (fader != null)
            yield return StartCoroutine(fader.FadeOut());

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // Wait until load is done
        while (asyncLoad.progress < 0.9f)
            yield return null;

        asyncLoad.allowSceneActivation = true;

        // Wait 1 frame so scene loads before fade in
        yield return null;

        //New scene loaded
        fader = FindFirstObjectByType<TransitionFader>();
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            GameManager.Instance.SetAllNecessaryVariables();
            StoreManager.Instance.SetAllNecessaryVariables();
        }
        if (fader != null)
            yield return StartCoroutine(fader.FadeIn());
    }
}


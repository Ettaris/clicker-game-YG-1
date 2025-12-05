using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChangeSceneButton : MonoBehaviour
{
    private int currentSceneIndex = 0;
    public Button sceneChangerButton;


    private void Start()
    {
        sceneChangerButton.onClick.AddListener(ChangeScene);
    }

    public void ChangeScene()
    {
        SetCurrentSceneIndex();
        if (currentSceneIndex == 1) GoToMainScene();
        else GoToAdditionalScene();
    }

    public void GoToMainScene()
    {
        SceneLoader.Instance.LoadSceneSmooth("MainScene");
    }

    public void GoToAdditionalScene()
    {
        SceneLoader.Instance.LoadSceneSmooth("AdditionalScene");
    }

    public void SetCurrentSceneIndex()
    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

}

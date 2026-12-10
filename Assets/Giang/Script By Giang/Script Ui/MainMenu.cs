using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;


public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "SceneByGiang";

    public void StartGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void ExitGame()
    {

    }
}
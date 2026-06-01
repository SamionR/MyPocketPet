using UnityEngine;
using UnityEngine.SceneManagement;

public class UGUIMainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Match3Game";

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
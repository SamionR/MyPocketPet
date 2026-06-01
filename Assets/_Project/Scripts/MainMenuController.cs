using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Match3Game";

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>()?.rootVisualElement;
        if (root == null) return;

        var playBtn = root.Q<Button>("PlayButton");
        if (playBtn != null)
        {
            playBtn.clicked += OnPlayButtonClicked;
        }
    }

    private void OnDisable()
    {
        var root = GetComponent<UIDocument>()?.rootVisualElement;
        if (root == null) return;

        var playBtn = root.Q<Button>("PlayButton");
        if (playBtn != null)
        {
            playBtn.clicked -= OnPlayButtonClicked;
        }
    }

    public void OnPlayButtonClicked()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
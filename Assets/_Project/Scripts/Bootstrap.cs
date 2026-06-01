using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    void Start()
    {
        Button playButton = GetComponentInChildren<Button>();
        if (playButton != null)
        {
            playButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("Match3Game");
            });
        }
    }
}
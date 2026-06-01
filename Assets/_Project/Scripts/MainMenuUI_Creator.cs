using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class MainMenuUI_Creator
{
    [UnityEditor.MenuItem("Tools/Create MainMenu UI")]
    public static void Create()
    {
        GameObject canvasGO = new GameObject("MainMenuUI");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
            esGO.AddComponent<StandaloneInputModule>();
        }

        GameObject bgGO = new GameObject("Background", typeof(RectTransform));
        bgGO.transform.SetParent(canvasGO.transform, false);
        Image bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color32(80, 50, 120, 255);
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;

        GameObject btnGO = new GameObject("PlayButton", typeof(RectTransform));
        btnGO.transform.SetParent(canvasGO.transform, false);
        Button button = btnGO.AddComponent<Button>();
        Image btnImage = btnGO.AddComponent<Image>();
        btnImage.color = Color.green;
        RectTransform btnRect = btnGO.GetComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(250, 80);
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = Vector2.zero;

        GameObject txtGO = new GameObject("PlayText", typeof(RectTransform));
        txtGO.transform.SetParent(btnGO.transform, false);
        Text text = txtGO.AddComponent<Text>();
        text.text = "ИГРАТЬ";
        text.fontSize = 36;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        RectTransform txtRect = txtGO.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => {
            SceneManager.LoadScene("Match3Game");
        });
    }
}

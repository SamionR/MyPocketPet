using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom EditorWindow for editing the Match3Config asset.
/// Provides a dedicated inspector with serialized property fields
/// and full Undo support.
/// </summary>
public class Match3ConfigEditor : EditorWindow
{
    private SerializedObject serializedConfig;
    private SerializedProperty propScore3;
    private SerializedProperty propScore4;
    private SerializedProperty propScore5;
    private SerializedProperty propBonusCoins;
    private SerializedProperty propTimeLimit;

    private Match3Config config;

    /// <summary>
    /// Opens the Match3 Config Editor window via the Unity top menu (Match3 > Config Editor).
    /// </summary>
    [MenuItem("Match3/Config Editor")]
    public static void ShowWindow()
    {
        GetWindow<Match3ConfigEditor>("Match3 Config Editor");
    }

    /// <summary>
    /// Called when the window is first opened or recompiled.
    /// Locates the Match3Config asset and initializes serialized properties.
    /// </summary>
    private void OnEnable()
    {
        FindConfigAsset();
    }

    /// <summary>
    /// Locates the Match3Config asset in the project and sets up serialized properties.
    /// </summary>
    private void FindConfigAsset()
    {
        string[] guids = AssetDatabase.FindAssets("t:Match3Config");

        if (guids.Length == 0)
        {
            config = null;
            serializedConfig = null;
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        config = AssetDatabase.LoadAssetAtPath<Match3Config>(path);

        if (config != null)
        {
            serializedConfig = new SerializedObject(config);
            propScore3 = serializedConfig.FindProperty("score3");
            propScore4 = serializedConfig.FindProperty("score4");
            propScore5 = serializedConfig.FindProperty("score5");
            propBonusCoins = serializedConfig.FindProperty("bonusCoins");
            propTimeLimit = serializedConfig.FindProperty("timeLimit");
        }
    }

    /// <summary>
    /// Renders the editor GUI. Displays property fields for all Match3Config values,
    /// or a "not found" message if the asset is missing.
    /// Supports Undo via SerializedObject.ApplyModifiedProperties.
    /// </summary>
    private void OnGUI()
    {
        if (config == null)
        {
            EditorGUILayout.LabelField("Match3Config.asset not found", EditorStyles.boldLabel);
            return;
        }

        serializedConfig.Update();

        EditorGUILayout.LabelField("Match3 Config Editor", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(propScore3, new GUIContent("Score 3"));
        EditorGUILayout.PropertyField(propScore4, new GUIContent("Score 4"));
        EditorGUILayout.PropertyField(propScore5, new GUIContent("Score 5"));
        EditorGUILayout.PropertyField(propBonusCoins, new GUIContent("Bonus Coins"));
        EditorGUILayout.PropertyField(propTimeLimit, new GUIContent("Time Limit (s)"));

        serializedConfig.ApplyModifiedProperties();
        EditorUtility.SetDirty(config);
    }
}
using UnityEngine;

[CreateAssetMenu(fileName = "Match3Config", menuName = "Match3/Config")]
public class Match3Config : ScriptableObject
{
    public int score3 = 100;
    public int score4 = 200;
    public int score5 = 500;
    public int bonusCoins = 50;
    public float timeLimit = 180f;
}
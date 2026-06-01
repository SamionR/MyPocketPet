using UnityEngine;

public class ChipClickHandler : MonoBehaviour
{
    private int gridX;
    private int gridY;
    private Match3Manager manager;

    public void Init(int x, int y, Match3Manager mgr)
    {
        gridX = x;
        gridY = y;
        manager = mgr;
    }

    private void OnMouseDown()
    {
        if (manager != null)
        {
            manager.OnChipClicked(gridX, gridY);
        }
    }
}
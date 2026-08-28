using UnityEngine;
/// <summary>
/// This class represents an exit point in a maze. It can be opened or closed, controlling the visibility of the exit and wall GameObjects.
/// </summary>

// Cosmyth - For now I'm just enabling/disabling the gameobject, later we can add animations or other effects to make it more visually appealing.
public class MazeExitPoint : MonoBehaviour
{
    [SerializeField] private GameObject exit;
    [SerializeField] private GameObject wall;
    public int Exit;

    public void Open()
    {
        exit.SetActive(true);
        wall.SetActive(false);
    }

    public void Close()
    {
        exit.SetActive(false);
        wall.SetActive(true);
    }
}

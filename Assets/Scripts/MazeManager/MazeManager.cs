using UnityEngine;

public class MazeManager : MonoBehaviour
{
    // For now just hold the maze current exit.
    public int CurrentExit { get; private set; }   // Holds the current random exit data.

    // Cosmyth - Direct reference to the currently active exit point, so other systems
    // (e.g. MazeRoutePoint) can compare by reference instead of doing index lookups.
    public MazeExitPoint CurrentExitPoint { get; private set; }

    [SerializeField] private MazeExitRandomizer mazeRandomizer;
    private MazeFallingPoint[] fallingPoints;

    private void Awake()
    {
        GameObject[] trapPoints = GameObject.FindGameObjectsWithTag("Trap");

        fallingPoints = new MazeFallingPoint[trapPoints.Length];

        for (int i = 0; i < trapPoints.Length; i++)
        {
            fallingPoints[i] = trapPoints[i].GetComponent<MazeFallingPoint>();
        }
    }
    private void Start()
    {
        mazeRandomizer.RandomizeExit();
        CurrentExit = mazeRandomizer.CurrentExitIndex;
        CurrentExitPoint = mazeRandomizer.ExitPoints[CurrentExit];
        Debug.Log($"Current exit :{CurrentExit}");
    }
}

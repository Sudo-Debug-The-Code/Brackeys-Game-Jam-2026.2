using UnityEngine;
/// <summary>
/// This class is responsible for randomizing the exit point in a maze. It randomly selects one exit point to open and closes all others at the start of the game.
/// </summary>
public class MazeExitRandomizer : MonoBehaviour
{
    [SerializeField] private MazeExitPoint[] exitPoints;    // Array of exit points in the maze

    public int CurrentExitIndex { get; private set; }  // Property to hold the index of the current exit point

    // Cosmyth - Read-only access to the exit points so other systems (e.g. MazeRoutePoint)
    // can resolve a dragged-in MazeExitPoint reference back to its index. No behavior change.
    public MazeExitPoint[] ExitPoints => exitPoints;
    private void Awake()
    {
        GameObject[] exitObjects = GameObject.FindGameObjectsWithTag("Exit");

        exitPoints = new MazeExitPoint[exitObjects.Length];

        for (int i = 0; i < exitObjects.Length; i++)
        {
            exitPoints[i] = exitObjects[i].GetComponent<MazeExitPoint>();
        }
    }

    // Randomly selects one exit point to open and closes all others
    public void RandomizeExit()
    {
        // Initially Close all exit points at the start of the game
        foreach (var exitPoint in exitPoints)
        {
            exitPoint.Close();
        }
        // Then Randomly select one exit point to open
        int randomIndex = Random.Range(0, exitPoints.Length);
        exitPoints[randomIndex].Open();
        CurrentExitIndex = randomIndex;
    }
}

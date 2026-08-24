using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// This class is responsible for randomizing the exit point in a maze. It randomly selects one exit point to open and closes all others at the start of the game.
/// </summary>
public class MazeExitRandomizer : MonoBehaviour
{
    [SerializeField] private MazeExitPoint[] exitPoints;    // Array of exit points in the maze

    private void Start()
    {
        RandomizeExit();
    }

    // Randomly selects one exit point to open and closes all others
    private void RandomizeExit()
    {
        // Initially Close all exit points at the start of the game
        foreach (var exitPoint in exitPoints)
        {
            exitPoint.Close();
        }
        // Then Randomly select one exit point to open
        int randomIndex = Random.Range(0, exitPoints.Length);
        exitPoints[randomIndex].Open();
    }
}

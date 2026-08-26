using UnityEngine;
/// <summary>
/// Attach this to any junction/point in the maze whose "correctness" depends on
/// which exit was randomly selected for the current run.
/// </summary>

// Cosmyth - Kept intentionally minimal for the jam: compares directly against
// MazeManager's current exit point reference, no index lookups needed.
public class MazeRoutePoint : MonoBehaviour
{
    [Tooltip("Drag the MazeExitPoint this route point leads toward.")]
    [SerializeField] private MazeExitPoint targetExit;

    [Tooltip("Reference to the scene's MazeManager.")]
    [SerializeField] private MazeManager mazeManager;


    // True if this route point's target exit is the one currently selected as the real exit.
    public bool IsCorrectRoute()
    {
        if (targetExit == null || mazeManager == null)
        {
            Debug.LogWarning($"[MazeRoutePoint] {gameObject.name} is missing a reference (targetExit / mazeManager).", this);
            return false;
        }

        return targetExit == mazeManager.CurrentExitPoint;
    }

    // Right-click the component in the Inspector -> "Debug: Check Route" to test in the editor/at runtime.
    [ContextMenu("Debug: Check Route")]
    private void DebugCheckRoute()
    {
        bool correct = IsCorrectRoute();
        Debug.Log($"[MazeRoutePoint] '{gameObject.name}' -> target exit '{targetExit?.name}', " +
                  $"current exit '{mazeManager?.CurrentExitPoint?.name}' => {(correct ? "CORRECT" : "WRONG")}");
    }
}

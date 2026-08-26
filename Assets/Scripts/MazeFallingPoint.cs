using UnityEngine;

/// <summary>
/// Represents a location in the maze where the floor can collapse if the player
/// enters a route that does NOT lead toward the currently selected exit.
/// </summary>
public class MazeFallingPoint : MonoBehaviour
{
    [Tooltip("The exit this route leads toward.")]
    [SerializeField] private MazeExitPoint targetExit;

    [Tooltip("Reference to the scene's MazeManager.")]
    [SerializeField] private MazeManager mazeManager;

    [Tooltip("If enabled, this point only reacts the first time the player enters it.")]
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered;

    // Using trigger to decide collapse the floor.
    private void OnTriggerEnter(Collider other)
    {
        // player tag compare - only works on player
        if (!other.CompareTag("Player"))
            return;

        // if only trigger once is enabled and already triggred, do nothing.
        if (triggerOnce && hasTriggered)
            return;

        // if desired exit or manager is not set, return.
        if (targetExit == null || mazeManager == null)
            return;

        hasTriggered = true;

        if (targetExit != mazeManager.CurrentExitPoint)
        {
            gameObject.SetActive(false);
        }
    }

    // purpose : debugging code can be removed later.
    // Used to check safe route or not using inspector...
    [ContextMenu("Debug: Check Route")]
    private void DebugCheckRoute()
    {
        if (targetExit == null || mazeManager == null)
        {
            Debug.LogWarning("Missing reference.", this);
            return;
        }

        Debug.Log(
            targetExit == mazeManager.CurrentExitPoint
                ? "SAFE ROUTE"
                : "WRONG ROUTE - COLLAPSE"
        );
    }
}

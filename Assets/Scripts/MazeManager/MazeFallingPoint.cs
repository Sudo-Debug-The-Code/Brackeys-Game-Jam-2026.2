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

    [Tooltip("Identies for collapse points, increment the Id manually for every new traps but for corresponding maze layer traps keep it same.")]
    [SerializeField] private int collapsePointID;

    [Tooltip("Event raised when this point's floor collapses due to wrong route selection.")]
    [SerializeField] private CosmythMazeCollapseEvent mazeCollapseEvent;

    private bool hasTriggered;
    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
    }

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

        if (targetExit.Exit != mazeManager.CurrentExitID)
        {
            // Wrong route detected - collapse this floor
            gameObject.SetActive(false);

            // Raise the maze collapse event so other layers can respond
            if (mazeCollapseEvent != null)
                mazeCollapseEvent.Raise(collapsePointID);

            if (targetExit.Exit != mazeManager.CurrentExitID)
            {
                // Wrong route detected - collapse this floor
                gameObject.SetActive(false);

                // Tell the MazeManager that the player fell.
                if (mazeCollapseEvent != null)
                    mazeCollapseEvent.Raise(collapsePointID);

                mazeManager.PlayerFell();
            }
        }
    }


    // Returns this falling point's CollapsePointID.
    // Used by MazeCollapseEventListener to identify matching points.

    public int GetCollapsePointID()
    {
        return collapsePointID;
    }


    // Disables only the trigger collider component.
    // Called by MazeCollapseEventListener for matching points on other layers
    // to prevent re-triggering without hiding the physical floor.
 
    public void DisableTriggerCollider()
    {
        if (triggerCollider != null)
            triggerCollider.enabled = false;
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
            targetExit.Exit == mazeManager.CurrentExitID
                ? "SAFE ROUTE"
                : "WRONG ROUTE - COLLAPSE"
        );
    }
}

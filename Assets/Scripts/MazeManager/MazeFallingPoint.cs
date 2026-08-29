using UnityEngine;

/// <summary>
/// Represents a location in the maze where the floor can collapse if the player
/// enters a route that does NOT lead toward the currently selected exit.
/// </summary>
public class MazeFallingPoint : MonoBehaviour
{
    [Tooltip("The exit this route leads toward.")]
    [SerializeField] private MazeExitPoint targetExit;

    [SerializeField] private bool alwaysActive;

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
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("triggred");
        if (triggerOnce && hasTriggered)
        {
            Debug.Log("trigger once and has triggered already");
            return;
        }


        if (mazeManager == null)
            return;

        // Normal trap needs a target exit.
        // Static trap does not.
        if (!alwaysActive && targetExit == null)
        {
            Debug.Log("nothing");
            return;
        }
        hasTriggered = true;
        bool shouldCollapse = alwaysActive || targetExit.Exit != mazeManager.CurrentExitID;
        Debug.Log($"should collapse :{shouldCollapse}");
        if (shouldCollapse)
        {
            Debug.Log("Gameobject disabled");
            gameObject.SetActive(false);

            if (mazeCollapseEvent != null)
                mazeCollapseEvent.Raise(collapsePointID);
            mazeManager.PlayerFell();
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

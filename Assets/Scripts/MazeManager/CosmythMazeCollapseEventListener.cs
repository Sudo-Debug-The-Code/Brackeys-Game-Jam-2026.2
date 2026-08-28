using UnityEngine;

/// <summary>
/// Listens to MazeCollapseEvent and responds to collapse events.
/// When a collapse occurs at a CollapsePointID, this listener:
/// - Finds all MazeFallingPoints with the same CollapsePointID
/// - For the originating point (the one that triggered), nothing additional is done (it already disabled itself)
/// - For matching points on other layers, disables only their trigger Collider component
/// </summary>
public class CosmythMazeCollapseEventListener : MonoBehaviour
{
    [SerializeField] private CosmythMazeCollapseEvent collapseEvent;

    private MazeFallingPoint[] allFallingPoints;
    private bool isInitialized;

    private void OnEnable()
    {
        if (collapseEvent == null) return;
        collapseEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (collapseEvent == null) return;
        collapseEvent.UnregisterListener(this);
    }

    /// <summary>
    /// Called when a maze collapse event is raised.
    /// Discovers and disables the trigger colliders of matching MazeFallingPoints on other layers.
    /// </summary>
    public void OnCollapseEventRaised(int collapsePointID)
    {
        if (!isInitialized)
            InitializeFallingPoints();

        if (allFallingPoints == null || allFallingPoints.Length == 0)
            return;

        // Find all falling points with matching CollapsePointID and disable their colliders
        // (except the one that actually triggered, which already disabled its entire GameObject)
        foreach (var fallingPoint in allFallingPoints)
        {
            if (fallingPoint == null || !fallingPoint.gameObject.activeInHierarchy)
                continue;

            if (fallingPoint.GetCollapsePointID() == collapsePointID)
            {
                // Disable only the trigger collider, not the entire GameObject
                fallingPoint.DisableTriggerCollider();
            }
        }
    }

    /// <summary>
    /// Auto-discovers all MazeFallingPoints in the scene at runtime.
    /// </summary>
    private void InitializeFallingPoints()
    {
        GameObject[] trapPoints = GameObject.FindGameObjectsWithTag("Trap");
        allFallingPoints = new MazeFallingPoint[trapPoints.Length];

        for (int i = 0; i < trapPoints.Length; i++)
        {
            allFallingPoints[i] = trapPoints[i].GetComponent<MazeFallingPoint>();
        }

        isInitialized = true;
    }
}

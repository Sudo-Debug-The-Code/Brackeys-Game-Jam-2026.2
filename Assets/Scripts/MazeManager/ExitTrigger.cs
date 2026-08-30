using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private GameEvent onPlayerWon;

    private MazeExitPoint exitPoint;
    private MazeManager mazeManager;

    private void Awake()
    {
        exitPoint = GetComponentInParent<MazeExitPoint>();
        mazeManager = FindAnyObjectByType<MazeManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only the player can win
        if (!other.CompareTag("Player"))
            return;

        // Safety checks
        if (exitPoint == null || mazeManager == null)
            return;

        // Only the randomized correct exit can win
        if (exitPoint.Exit != mazeManager.CurrentExitID)
            return;

        if (onPlayerWon != null)
        {
            onPlayerWon.Raise();
            MenuManager.Instance?.WinGame();
        }

        Debug.Log("Player reached the correct exit!");
    }
}
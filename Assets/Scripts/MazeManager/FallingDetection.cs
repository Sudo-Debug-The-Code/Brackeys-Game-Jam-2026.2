using UnityEngine;

public class FallingDetection : MonoBehaviour
{
    [SerializeField]private MazeManager manager;
    private void Awake()
    {
        manager = FindAnyObjectByType<MazeManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }
        manager.PlayerFell();
    }
}

using System.Collections;
using UnityEngine;

public class MazeManager : MonoBehaviour
{
    // The logical exit selected for this maze run.
    public int CurrentExitID { get; private set; }

    // The layer the player is currently standing on.
    // Layer 1 = starting layer.
    public int CurrentLayer { get; private set; } = 1;

    [SerializeField] private MazeExitRandomizer mazeRandomizer;

    [Header("Impairment Events")]
    [SerializeField] private GameEvent onImpairmentSlow;
    [SerializeField] private GameEvent onImpairmentConfuse;
    [SerializeField] private GameEvent onDeath;

    private void Start()
    {
        mazeRandomizer.RandomizeExit();
        CurrentExitID = mazeRandomizer.CurrentExitID;
    }

    public void PlayerFell()
    {
        // Move to the next layer, but never go beyond Layer 3.
        if (CurrentLayer < 4)
        {
            CurrentLayer++;
        }

        switch (CurrentLayer)
        {
            case 2:
                // First fall: Layer 1 -> Layer 2
                if (onImpairmentSlow != null)
                    onImpairmentSlow.Raise();
                break;

            case 3:
                // Second fall: Layer 2 -> Layer 3
                if (onImpairmentConfuse != null)
                    onImpairmentConfuse.Raise();
                break;

            default:
                // Third fall and any later mistake on Layer 3.
                if (onDeath != null)
                {
                    StartCoroutine(LoseScreenDealy());
                }
                break;
        }
    }
    private IEnumerator LoseScreenDealy() 
    {
        yield return new WaitForSecondsRealtime(2f);
        onDeath.Raise();
        MenuManager.Instance?.LoseGame();
    }
}
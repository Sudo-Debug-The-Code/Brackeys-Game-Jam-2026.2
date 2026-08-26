using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A maze-specific event that carries a CollapsePointID parameter.
/// Raised when a player triggers a collapse at a wrong route.
/// This allows different layers to coordinate their collapse behavior.
/// </summary>
[CreateAssetMenu(menuName = "Maze/Collapse Event")]
public class CosmythMazeCollapseEvent : ScriptableObject
{
    private List<CosmythMazeCollapseEventListener> listeners = new List<CosmythMazeCollapseEventListener>();

    /// <summary>
    /// Raises the collapse event with the given CollapsePointID.
    /// </summary>
    public void Raise(int collapsePointID)
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i].OnCollapseEventRaised(collapsePointID);
    }

    public void RegisterListener(CosmythMazeCollapseEventListener listener)
    {
        if (listener == null) return;
        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void UnregisterListener(CosmythMazeCollapseEventListener listener)
    {
        if (listener == null) return;
        listeners.Remove(listener);
    }
}

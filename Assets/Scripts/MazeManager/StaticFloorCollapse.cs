using System.Runtime.CompilerServices;
using UnityEngine;
/// <summary>
/// This script is used for static floor collapse trap.
/// </summary>
public class StaticFloorCollapse : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // only collapse if player steps in.
        if (other.CompareTag("Player"))
        {
            // disable the GO, later can be swaped with animation.
            gameObject.SetActive(false);
        }
    }
}

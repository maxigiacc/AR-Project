using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class SelectionResetOnSpawn : MonoBehaviour
{
    public ARSelectionInteractable interactable;

    void OnEnable()
    {
        // Disabilita subito l’interactable
        interactable.enabled = false;
        StartCoroutine(Reenable());
    }

    IEnumerator Reenable()
    {
        yield return null; // aspetta 1 frame
        interactable.enabled = true; // ora è riselezionabile
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class TrackedImageSelectionFix : MonoBehaviour
{
    private ARTrackedImageManager imageManager;

    void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added)
        {
            var interactable = img.GetComponentInChildren<ARSelectionInteractable>();
            if (interactable != null)
                StartCoroutine(ResetSelection(interactable));
        }
    }

    IEnumerator ResetSelection(ARSelectionInteractable interactable)
    {
        interactable.enabled = false;
        yield return null;
        yield return null;
        interactable.enabled = true;
    }
}

using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Binder : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;

    public AssemblyUIManager uiManager;

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnImagesChanged;
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnImagesChanged;
    }

    private void OnImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added)
            TryRegister(img);

        foreach (var img in args.updated)
        {
            TryRegister(img);
        }
    }

    private void TryRegister(ARTrackedImage img)
    {
        var mobile = img.GetComponentInChildren<AssemblyState>(true);
        if (mobile == null) return;

        uiManager.RegisterMobile(mobile);
    }
}

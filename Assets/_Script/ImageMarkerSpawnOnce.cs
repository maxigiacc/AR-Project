using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ImageMarkerSpawnOnce : MonoBehaviour
{
    public ARTrackedImageManager imageManager;

    private bool spawned = false;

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
        if (spawned) return;

        foreach (var img in args.added)
        {
            // Il prefab viene già istanziato da ARTrackedImageManager
            // oppure è figlio dell'immagine

            spawned = true;

            // 🔴 PASSO CHIAVE
            imageManager.enabled = false;

            break;
        }
    }
}

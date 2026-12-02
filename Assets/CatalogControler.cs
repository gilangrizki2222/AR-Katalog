using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class CatalogController : MonoBehaviour
{
    [Header("UI Info")]
    public GameObject infoPanel;

    [Header("AR & Objek 3D")]
    public ARTrackedImageManager trackedImageManager;
    public GameObject signboardPrefab;
    public Transform editorPreviewPoint; // Opsional: titik di depan kamera untuk uji di Editor

    [Header("Rotasi Produk")]
    public float rotationStep = 30f;

    private Transform targetProduct;
    private GameObject spawnedObject;

    void Start()
    {
        // Saat di-Play di Editor (HP tidak support AR), tampilkan objek di titik preview jika diset
        #if UNITY_EDITOR
        if (signboardPrefab != null && editorPreviewPoint != null)
        {
            spawnedObject = Instantiate(signboardPrefab, editorPreviewPoint.position, editorPreviewPoint.rotation);
            targetProduct = spawnedObject.transform;
        }
        #endif
    }

    void Update()
    {
        if (trackedImageManager == null) return;

        foreach (var trackedImage in trackedImageManager.trackables)
        {
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                if (spawnedObject == null && signboardPrefab != null)
                {
                    spawnedObject = Instantiate(signboardPrefab, trackedImage.transform);
                    spawnedObject.transform.localPosition = Vector3.zero;
                    spawnedObject.transform.localRotation = Quaternion.identity;
                    targetProduct = spawnedObject.transform;
                }
                else if (spawnedObject != null)
                {
                    spawnedObject.SetActive(true);
                    spawnedObject.transform.SetParent(trackedImage.transform);
                    spawnedObject.transform.localPosition = Vector3.zero;
                    targetProduct = spawnedObject.transform;
                }
            }
            else if (spawnedObject != null && trackedImage.trackingState == TrackingState.None)
            {
                spawnedObject.SetActive(false);
            }
        }
    }

    public void ToggleInfoPanel()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(!infoPanel.activeSelf);
        }
    }

    public void RotateSignboard()
    {
        if (targetProduct != null)
        {
            targetProduct.Rotate(0f, rotationStep, 0f, Space.Self);
        }
    }
}
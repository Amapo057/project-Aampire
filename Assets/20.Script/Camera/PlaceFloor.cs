using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceFloor : MonoBehaviour
{
    [SerializeField] private Transform floor;
    [SerializeField] private GameObject marker;

    private ARRaycastManager arRayManager;
    private ARPlaneManager arPlaneManager;
    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private float detectTimer;
    private bool isPlace = false;

    void Start()
    {
        arRayManager = GetComponent<ARRaycastManager>();
        arPlaneManager = GetComponent<ARPlaneManager>();

        if (floor != null)
        {
            floor.gameObject.SetActive(false);
        }

        if (marker != null)
        {
            marker.SetActive(false);
        }
    }

    void Update()
    {
        if (!isPlace)
        {
            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            if (arRayManager != null && arRayManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
            {
                detectTimer += Time.deltaTime;
                marker.SetActive(true);
                marker.transform.position = hits[0].pose.position;

                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    Vector3 forward = Vector3.ProjectOnPlane(mainCam.transform.forward, Vector3.up);
                    if (forward.sqrMagnitude > 0.001f)
                    {
                        marker.transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
                    }
                }

                if (detectTimer >= 1.5f)
                {
                    PlaceFloorPosition();
                }
            }
            else
            {
                marker.SetActive(false);
                detectTimer = 0f;
            }
        }
    }

    public void PlaceFloorPosition()
    {
        if (!marker.activeSelf) return;
        isPlace = true;
        marker.SetActive(false);

        floor.SetPositionAndRotation(marker.transform.position, marker.transform.rotation);
        floor.gameObject.SetActive(true);

        NavMeshSurface navMeshSurface = floor.GetComponentInChildren<NavMeshSurface>();
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }

        if (arPlaneManager != null)
        {
            foreach (ARPlane plane in arPlaneManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }
            arPlaneManager.enabled = false;
        }
    }
}

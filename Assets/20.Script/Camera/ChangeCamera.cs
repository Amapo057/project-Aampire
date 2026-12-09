using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ChangeCamera : MonoBehaviour
{
    [SerializeField] private ARCameraManager arCam;
    [SerializeField] private float floorDepth = 3f;
    [SerializeField] private Transform floor;
    

    public void FlipCamera()
    {
        if(arCam == null) return;

        if (arCam.requestedFacingDirection == CameraFacingDirection.World)
        {
            arCam.requestedFacingDirection = CameraFacingDirection.User;
            StartCoroutine(ResetFloor(180f));
        }
        else
        {
            arCam.requestedFacingDirection = CameraFacingDirection.World;
            StartCoroutine(ResetFloor(0f));
        }

    }

    private IEnumerator ResetFloor(float angle)
    {
        yield return new WaitForSeconds(0.2f);
        Vector3 camPos = arCam.transform.position;
        floor.transform.SetPositionAndRotation(new Vector3(camPos.x, camPos.y - floorDepth, camPos.z), Quaternion.Euler(0, angle, 0));
    }

}

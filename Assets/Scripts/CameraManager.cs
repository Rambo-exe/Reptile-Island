using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public CinemachineCamera virtualCamera;

    public void SetCameraTarget(GameObject player)
    {
        if (player != null && virtualCamera != null)
        {
            virtualCamera.Follow = player.transform;
            Debug.Log("Kamera targetý: " + virtualCamera.Follow);
        }
        else
        {
            Debug.Log("Hata");
        }
    }
}

using UnityEngine;
using Unity.Cinemachine;

public class CameraFollow : MonoBehaviour
{
    //public Transform target;
    //public float smoothSpeed = 5f;
    //public Vector3 offset;


    //void LateUpdate()
    //{
    //    // Hedef yoksa etikete göre bul
    //    if (target == null)
    //    {
    //        GameObject player = GameObject.FindWithTag("Player");
    //        if (player != null)
    //            target = player.transform;
    //        else
    //            return; // Hedef hala yoksa çýk
    //    }

    //    // Ýstenen pozisyon
    //    Vector3 desiredPosition = target.position + offset;

    //    // Yumuþak geçiþ
    //    Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

    //    // Küçük titreþimleri azaltmak için pozisyonu yuvarla
    //    smoothedPosition.x = Mathf.Round(smoothedPosition.x * 100f) / 100f;
    //    smoothedPosition.y = Mathf.Round(smoothedPosition.y * 100f) / 100f;

    //    // Kamerayý yeni konuma taþý
    //    transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    //}

    public CinemachineCamera virtualCamera;

    void Start()
    {
        // Player instantiate edildikten sonra sahnede bulunmalý
        GameObject player = GameObject.FindWithTag("Player"); // Tag kullanmak mantýklý

        if (player != null && virtualCamera != null)
        {
            virtualCamera.Follow = player.transform;
            virtualCamera.LookAt = player.transform; // opsiyonel (2D’de genelde gerekmez)
        }
    }
    public void SetCameraTarget(GameObject player)
    {
        virtualCamera.Follow = player.transform;
    }
}

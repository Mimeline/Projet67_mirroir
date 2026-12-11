// Caméra de fond de l'interface : elle ne rend que si aucune autre caméra n'est active.
// Avec le décor chargé, sa caméra rend seule : deux caméras de base effacent l'interface l'une sur l'autre.
using UnityEngine;

namespace Project.Performance
{
    [RequireComponent(typeof(Camera))]
    public class FallbackCamera : MonoBehaviour
    {
        Camera own;

        void Awake()
        {
            own = GetComponent<Camera>();
        }

        void LateUpdate()
        {
            own.enabled = !OtherCameraActive();
        }

        bool OtherCameraActive()
        {
            foreach (var other in Camera.allCameras)
            {
                if (other != own)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

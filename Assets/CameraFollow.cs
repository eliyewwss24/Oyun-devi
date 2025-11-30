using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Takip Ayarları")]
    [SerializeField] private Transform target; // Player
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);
    
    [Header("Sınırlar (Opsiyonel)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX = -10f;
    [SerializeField] private float maxX = 10f;
    [SerializeField] private float minY = -5f;
    [SerializeField] private float maxY = 5f;
    
    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Kamera takip için target atanmamış!");
            return;
        }
        
        // Hedef pozisyon
        Vector3 desiredPosition = target.position + offset;
        
        // Yumuşak geçiş
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        
        // Sınırları uygula (eğer aktifse)
        if (useBounds)
        {
            smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minX, maxX);
            smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minY, maxY);
        }
        
        // Kamera pozisyonunu güncelle
        transform.position = smoothedPosition;
    }
}
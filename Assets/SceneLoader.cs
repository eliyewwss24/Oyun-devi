using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private static SceneLoader instance;
    private AudioSource audioSource;

    void Awake()
    {
        Debug.Log($"[SceneLoader] Awake başladı - Sahne: {SceneManager.GetActiveScene().name}, Obje: {gameObject.name}, Instance ID: {GetInstanceID()}");
        
        // Singleton pattern - ÖNCE kontrol et
        if (instance != null && instance != this)
        {
            Debug.LogWarning($"[SceneLoader] Duplicate bulundu! Mevcut instance: {instance.gameObject.name}, Yeni: {gameObject.name}");
            Debug.Log($"[SceneLoader] Yok ediliyor: {gameObject.name}");
            Destroy(gameObject);
            return;
        }
        
        // İlk instance ise kaydet
        if (instance == null)
        {
            Debug.Log($"[SceneLoader] İlk instance oluşturuluyor");
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"[SceneLoader] DontDestroyOnLoad uygulandı: {gameObject.name}");
            
            // AudioSource kontrolü
            audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                Debug.Log($"[SceneLoader] AudioSource bulundu - Clip: {(audioSource.clip != null ? audioSource.clip.name : "YOK")}, Loop: {audioSource.loop}, Playing: {audioSource.isPlaying}");
                
                // Eğer loop kapalıysa aç
                if (!audioSource.loop)
                {
                    audioSource.loop = true;
                    Debug.Log("[SceneLoader] AudioSource loop açıldı");
                }
                
                // Eğer çalmıyorsa başlat
                if (!audioSource.isPlaying && audioSource.clip != null)
                {
                    audioSource.Play();
                    Debug.Log("[SceneLoader] Müzik başlatıldı");
                }
            }
            else
            {
                Debug.LogError("[SceneLoader] AudioSource bulunamadı!");
            }
        }
        
        Debug.Log($"[SceneLoader] Awake tamamlandı - Aktif instance: {instance.gameObject.name}");
    }

    public void LoadSceneByName(string sceneName)
    {
        Debug.Log($"[SceneLoader] LoadSceneByName çağrıldı - Hedef: {sceneName}, Mevcut: {SceneManager.GetActiveScene().name}");
        
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[SceneLoader] Sahne adı boş!");
            return;
        }
        
        try
        {
            SceneManager.LoadScene(sceneName);
            Debug.Log($"[SceneLoader] Sahne yükleme komutu verildi: {sceneName}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SceneLoader] Sahne yüklenirken HATA: {e.Message}");
        }
    }

    public void QuitGame()
    {
        Debug.Log("[SceneLoader] QuitGame çağrıldı");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void StopMusic()
    {
        Debug.Log("[SceneLoader] StopMusic çağrıldı");
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            Debug.Log("[SceneLoader] Müzik durduruldu");
        }
    }

    public void PlayMusic()
    {
        Debug.Log("[SceneLoader] PlayMusic çağrıldı");
        if (audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
        {
            audioSource.Play();
            Debug.Log("[SceneLoader] Müzik başlatıldı");
        }
        else
        {
            Debug.Log($"[SceneLoader] Müzik başlatılamadı - AudioSource null: {audioSource == null}, Playing: {audioSource?.isPlaying}, Clip null: {audioSource?.clip == null}");
        }
    }

    private void OnDestroy()
    {
        Debug.Log($"[SceneLoader] OnDestroy - Obje: {gameObject.name}, Instance: {(instance == this ? "BU" : "BAŞKASI")}");
        if (instance == this)
        {
            instance = null;
        }
    }
}
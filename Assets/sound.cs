using UnityEngine;
using UnityEngine.UI;

public class MusicVolumeController : MonoBehaviour
{
    public Slider volumeSlider;
    private AudioSource musicSource;

    void Start()
    {
        // MusicManager veya SceneLoader objesini bul
        GameObject musicObject = GameObject.Find("MusicManager"); // veya "SceneLoader"
        
        if (musicObject != null)
        {
            musicSource = musicObject.GetComponent<AudioSource>();
        }

        // Slider varsa
        if (volumeSlider != null && musicSource != null)
        {
            // Mevcut ses seviyesini slider'a ata
            volumeSlider.value = musicSource.volume;
            
            // Slider değiştiğinde ses seviyesini güncelle
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
            
            // İsteğe bağlı: Ses seviyesini kaydet
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }
    }

    void OnDestroy()
    {
        // Memory leak önlemek için listener'ı kaldır
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
        }
    }
}
using UnityEngine;

public class HeavyCharacterEffects : MonoBehaviour
{
    [Header("Referanslar")]
    public CameraShaker shaker;
    
    // Bunları biz kodla otomatik bağlayacağız
    [HideInInspector] public AudioSource audioSource; 
    public AudioClip stepSound; 

    void Start()
    {
        // Hoparlörü otomatik bulur
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("Player üzerinde Audio Source yok! Add Component ile ekle.");
        }
    }

    public void TriggerStepShake()
    {
        // Sarsıntı (Çalışıyor demiştin)
        if (shaker != null)
        {
            shaker.Shake(0.1f, 0.05f);
        }

        // Ses Efekti (Yeni eklediğimiz kısım)
        if (audioSource != null && stepSound != null)
        {
            audioSource.pitch = Random.Range(0.85f, 1.15f);
            audioSource.PlayOneShot(stepSound);
            Debug.Log("SES ÇALINIYOR!"); 
        }
    }
}
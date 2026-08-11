using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlaySoundOnSpawn : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip spawnSound; // Kéo file âm thanh tiếng súng vào đây

    void Start()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        
        if (audioSource != null && spawnSound != null)
        {
            // Buộc hàm PlayOneShot phải nghe theo thanh Volume bạn chỉnh ở Inspector
            audioSource.PlayOneShot(spawnSound, audioSource.volume); 
        }
    }
}
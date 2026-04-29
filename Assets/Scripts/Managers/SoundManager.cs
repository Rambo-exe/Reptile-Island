using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource audioSource;
    public AudioSource SFXSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlaySound(AudioClip clip) 
    {
        SFXSource.PlayOneShot(clip); 
    }
    public void PlaySoundLoop(AudioClip clip, bool loop)
    {
        audioSource.loop = loop;
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StopSound()
    {
        audioSource.Stop();
    }
}

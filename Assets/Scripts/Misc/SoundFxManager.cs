using UnityEngine;

public class SoundFxManager : MonoBehaviour
{
    public static SoundFxManager instance;
    [SerializeField] private AudioSource soundFxObject;
    public float globalVolume;

    private void Awake()
    {
        if(instance == null) 
        {
            instance = this;
        }
    }


    public void PlaySoundEffect(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFxObject, spawnTransform.position, Quaternion.identity);
        
        audioSource.clip = audioClip;               //Assign the audio clip

        audioSource.volume = volume * globalVolume;                //Assign the volume

        audioSource.Play();

        float clipLenght = audioSource.clip.length;

        Destroy(audioSource.gameObject ,clipLenght); //Destroy after the clip ends
    }
    public void PlaySoundEffect(AudioClip audioClip, Transform spawnTransform, float volume, float pitch)
    {
        AudioSource audioSource = Instantiate(soundFxObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip;               //Assign the audio clip

        audioSource.volume = volume * globalVolume;                //Assign the volume

        audioSource.pitch = pitch;

        audioSource.Play();

        float clipLenght = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLenght); //Destroy after the clip ends
    }
}

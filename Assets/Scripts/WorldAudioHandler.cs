using UnityEngine;
using UnityEngine.AI;

public class WorldAudioHandler : MonoBehaviour
{
    public static WorldAudioHandler WorldAudio { get; private set; }

    private void Awake()
    {
        if (WorldAudioHandler.WorldAudio != null)
        {
            Destroy(this);
            return;
        }

        WorldAudioHandler.WorldAudio = this;
    }

    public void PlaySound(AudioClip Clip, Transform TargetPosition, AudioSource Source)
    {
        AudioSource localSource = Instantiate(Source);
        localSource.transform.position = TargetPosition.position;

        localSource.PlayOneShot(Clip);
        Destroy(localSource.gameObject, Clip.length);
    }

}

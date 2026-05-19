using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
    }

    public void PlayOneShotGlobal(AudioClip clip, float volume)
    {
        audioSource.PlayOneShot(clip, volume);
    }
}

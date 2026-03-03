using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] private AudioClip touchClip;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else { Instance = this; }
        DontDestroyOnLoad(gameObject);
    }

    public void ClickSound()
    {
        GetComponent<AudioSource>().PlayOneShot(touchClip);
    }
}

using System;
using System.Collections;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    public static AudioPlayer Instance { get; private set; }
    // [SerializeField] private AudioSource ambienceDefault;
    // [SerializeField] private AudioSource ambienceOne;
    // [SerializeField] private AudioSource ambienceTwo;
    // [SerializeField] private AudioSource ambienceThree;
    [SerializeField] private AudioSource pickup;
    [SerializeField] private AudioSource drop;
    [SerializeField] private AudioSource[] talking;
    [SerializeField] private AudioSource audio;

    [Header("Lab Warnings")]
    [SerializeField] private float timeWarningOne = 60f;
    [SerializeField] private float timeWarningTwo = 60f;
	[SerializeField] private float timeWarningThree = 20f;
    [SerializeField] private AudioClip[] firstWarnings;
    [SerializeField] private AudioClip[] secondWarnings;
	[SerializeField] private AudioClip lastWarning;

    private Coroutine playRoutine;
    private Coroutine warningRoutine;

    TimeSpan time = DateTime.Now.TimeOfDay;
    private double s;
    private int cd = 0;

    public void Start()
    {
        s = time.TotalSeconds;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ResetTimer()
    {
        if (warningRoutine != null)
        {
            StopCoroutine(warningRoutine);
        }
        warningRoutine = StartCoroutine(WarningTimerRoutine());
    }

    private IEnumerator WarningTimerRoutine()
    {
        // Wait for first warning
        yield return new WaitForSeconds(timeWarningOne);
        PlayRandomClip(firstWarnings);

        // Wait for second warning
        yield return new WaitForSeconds(timeWarningTwo);
        PlayRandomClip(secondWarnings);

        yield return new WaitForSeconds(timeWarningThree);
        PlaySound(lastWarning);

        warningRoutine = null;
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;

        int randomIndex = UnityEngine.Random.Range(0, clips.Length);
        PlaySound(clips[randomIndex]);
    }

    public void objectPickup()
    {
        pickup.Play();
    }

    public void objectDrop()
    {
        drop.Play();
    }

    public void PlaySound(AudioClip sound, Action onComplete = null)
    {
        if (AIOManager.Instance.currentScene == AIOManager.Instance.mainScene)
        {
            if (sound == null) return;

            StopSound();
            audio.clip = sound;
            audio.Play();

            if (onComplete != null)
            {
                playRoutine = StartCoroutine(WaitForClipEnd(sound.length, onComplete));
            }
        }
    }

    public void PlaySound(AudioClip[] sounds, Action onComplete = null)
    {
        if (AIOManager.Instance.currentScene == AIOManager.Instance.mainScene)
        {
            StopSound();
            playRoutine = StartCoroutine(PlayAllSounds(sounds, onComplete));
        }
    }

    private IEnumerator WaitForClipEnd(float duration, Action onComplete)
    {
        yield return new WaitForSeconds(duration);
        playRoutine = null;
        onComplete?.Invoke();
    }

    private IEnumerator PlayAllSounds(AudioClip[] sounds, Action onComplete = null)
    {
        if (sounds == null || sounds.Length == 0) yield break;

        for (int i = 0; i < sounds.Length; i++)
        {
            if (sounds[i] == null) continue;

            audio.clip = sounds[i];
            audio.Play();

            yield return new WaitForSeconds(sounds[i].length);
        }

        playRoutine = null;
        onComplete?.Invoke();
    }

    public void StopSound()
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
            playRoutine = null;
        }

        if (audio.isPlaying)
        {
            audio.Stop();
        }
    }
}
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Siren : MonoBehaviour
{
    [SerializeField] private float _maxVolume = 1.0f;
    [SerializeField] private float _minVolume = 0f;

    private AudioSource _audioSource;
    private Coroutine _soundOffRoutine;
    private Coroutine _soundOnRoutine;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void SetOn(float fadeTime)
    {
        if (_soundOffRoutine != null)
        {
            StopCoroutine(_soundOffRoutine);
            _soundOffRoutine = null;
        }

        _audioSource.Play();
        _soundOnRoutine = StartCoroutine(InterpolateVolume(fadeTime, _maxVolume));
    }

    public void SetOff(float fadeTime)
    {
        if (_soundOnRoutine != null)
        {
            StopCoroutine(_soundOnRoutine);
            _soundOnRoutine = null;
        }

        _soundOffRoutine = StartCoroutine(FadeOffVolume(fadeTime));
    }

    private IEnumerator FadeOffVolume(float fadeTime)
    {
        yield return InterpolateVolume(fadeTime, _minVolume);
        _audioSource.Stop();
    }

    private IEnumerator InterpolateVolume(float fadeTime, float targetVolume)
    {
        if (fadeTime == 0)
        {
            _audioSource.volume = targetVolume;
            yield break;
        }

        WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
        float startTime = Time.time;
        float endTime = Time.time + fadeTime;
        float startVolume = _audioSource.volume;
        
        while (Time.time < endTime)
        {
            float volumeProgress = 1 - ((endTime - Time.time) / fadeTime);
            _audioSource.volume = Mathf.MoveTowards(startVolume, targetVolume, volumeProgress);
            yield return waitForEndOfFrame;
        }
    }
}

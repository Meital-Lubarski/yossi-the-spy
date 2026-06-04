using UnityEngine;
using DG.Tweening;
using GeneralScripts.Sounds;

/// <summary>
/// Wrap wrapper for a poolable AudioSource component that implements IPoolable interface.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioSourcePoolable : MonoBehaviour, IPoolable
{
    private AudioSource _audioSource;
    public AudioSource Source => _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.spatialBlend = 1f;
    }

    /// <summary>
    /// Triggered automatically by your SimplePool when an item is retrieved (Get) from the stack.
    /// </summary>
    public void Reset()
    {
        // Kill any active volume tweens to avoid overlapping conflicts
        _audioSource.DOKill();
        _audioSource.Stop();
    
        _audioSource.pitch = 1f;
        _audioSource.volume = 1f;
        _audioSource.loop = false;
        _audioSource.clip = null;
    
        // Reparent cleanly to the pool container center
        if (AudioPool.Instance != null)
        {
            transform.SetParent(AudioPool.Instance.transform);
        }
        transform.localPosition = Vector3.zero;
    }
}
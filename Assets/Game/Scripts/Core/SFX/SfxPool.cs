using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.SFX
{
  /// <summary>
  /// Manages audio playback using a fixed circular buffer strategy.
  /// <para>
  /// Guarantees that the number of concurrent sounds never exceeds the defined limit
  /// by interrupting the oldest active sound when the buffer is full (Voice Stealing).
  /// This prevents audio engine crashes on mobile devices with limited hardware channels.
  /// </para>
  /// </summary>
  public class SfxPool : MonoBehaviour
  {
    public static SfxPool Instance { get; private set; }

    [System.Serializable]
    public class SoundConfig
    {
      public SfxType type;
      public AudioClip clip;
      [Range(0f, 1f)] public float volume = 1f;
      [Range(0.5f, 1.5f)] public float pitchVariance = 1f;
    }

    [Header("Configuration")]
    [SerializeField] private List<SoundConfig> soundLibrary;
    
    [Tooltip("Max number of simultaneous sounds. Default is 32 (standard limit for Android OpenSL/AAudio).")]
    [SerializeField] private int maxVoices = 32;

    private Dictionary<SfxType, SoundConfig> _library;
    private AudioSource[] _sources; 
    private int _headIndex = 0; 

    private void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }
      Instance = this;

      InitializeLibrary();
      InitializeAudioSources();
    }

    private void InitializeLibrary()
    {
      _library = new Dictionary<SfxType, SoundConfig>();
      foreach (var config in soundLibrary)
      {
        if (config.type != SfxType.None && !_library.ContainsKey(config.type))
        {
          _library.Add(config.type, config);
        }
      }
    }

    private void InitializeAudioSources()
    {
      _sources = new AudioSource[maxVoices];
      GameObject container = new GameObject("Audio_Voices");
      container.transform.SetParent(transform);

      for (int i = 0; i < maxVoices; i++)
      {
        GameObject obj = new GameObject($"Voice_{i}");
        obj.transform.SetParent(container.transform);
        
        AudioSource source = obj.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f; 
        
        _sources[i] = source;
      }
    }

    /// <summary>
    /// Plays a sound effect using the next available voice channel.
    /// </summary>
    /// <param name="type">The type of sound to play.</param>
    /// <param name="position">The world position for spatial audio.</param>
    public void PlaySfx(SfxType type, Vector3 position)
    {
      if (type == SfxType.None || !_library.ContainsKey(type)) return;

      SoundConfig config = _library[type];
      AudioSource source = GetNextSource();

      source.transform.position = position;
      source.clip = config.clip;
      source.volume = config.volume;
      
      if (config.pitchVariance != 1f)
      {
        float deviation = config.pitchVariance - 1f;
        source.pitch = Random.Range(1f - deviation, 1f + deviation);
      }
      else
      {
        source.pitch = 1f;
      }

      source.Play();
    }

    /// <summary>
    /// Retrieves the next available AudioSource.
    /// If all sources are busy, interrupts the oldest one (circular buffer).
    /// </summary>
    private AudioSource GetNextSource()
    {
      // 1. Try linear search for a free voice
      for (int i = 0; i < maxVoices; i++)
      {
        if (!_sources[i].isPlaying)
        {
          return _sources[i];
        }
      }

      // 2. All voices busy? Steal the "Head" voice and advance the pointer.
      AudioSource stolenSource = _sources[_headIndex];
      _headIndex = (_headIndex + 1) % maxVoices;
      
      return stolenSource;
    }
  }
}
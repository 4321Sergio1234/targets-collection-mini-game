using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.SFX
{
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
    [SerializeField] private int poolSize = 10;

    private Dictionary<SfxType, SoundConfig> _libraryDict;
    private List<AudioSource> _sourcePool;

    private void Awake()
    {
      Instance = this;
      InitializeLibrary();
      InitializePool();
    }

    private void InitializeLibrary()
    {
      _libraryDict = new Dictionary<SfxType, SoundConfig>();
      foreach (var config in soundLibrary)
      {
        if (config.type != SfxType.None && !_libraryDict.ContainsKey(config.type))
        {
          _libraryDict.Add(config.type, config);
        }
      }
    }

    private void InitializePool()
    {
      _sourcePool = new List<AudioSource>();
      GameObject poolGroup = new GameObject("AudioSources_Pool");
      poolGroup.transform.SetParent(transform);

      for (int i = 0; i < poolSize; i++)
      {
        GameObject obj = new GameObject($"SFX_Source_{i}");
        obj.transform.SetParent(poolGroup.transform);
        
        AudioSource source = obj.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        
        _sourcePool.Add(source);
      }
    }

    public void PlaySfx(SfxType type, Vector3 position)
    {
      if (type == SfxType.None || !_libraryDict.ContainsKey(type)) return;

      SoundConfig config = _libraryDict[type];
      AudioSource source = GetAvailableSource();

      source.transform.position = position;
      source.clip = config.clip;
      source.volume = config.volume;
      
      if (config.pitchVariance != 1f)
      {
        source.pitch = Random.Range(1f - (config.pitchVariance - 1f), config.pitchVariance);
      }
      else
      {
        source.pitch = 1f;
      }

      source.Play();
    }

    private AudioSource GetAvailableSource()
    {
      foreach (var source in _sourcePool)
      {
        if (!source.isPlaying) return source;
      }

      return _sourcePool[0];
    }
  }
}
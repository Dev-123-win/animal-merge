// ============================================================================
// ANIMAL MERGE: AUDIO MANAGER
// Centralized audio playback with pooling and control
// AAA-Quality Production Code
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using AnimalMerge.Core;

namespace AnimalMerge.Audio
{
    /// <summary>
    /// Manages all game audio - music, SFX, voice.
    /// Features audio pooling and dynamic volume control.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        #region Singleton
        
        private static AudioManager _instance;
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AudioManager>();
                    
                    if (_instance == null)
                    {
                        var audioObject = new GameObject("[AudioManager]");
                        _instance = audioObject.AddComponent<AudioManager>();
                        DontDestroyOnLoad(audioObject);
                    }
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Audio Mixer
        
        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private AudioMixerGroup _musicGroup;
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField] private AudioMixerGroup _uiGroup;
        
        #endregion
        
        #region Audio Sources
        
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _musicCrossfadeSource;
        [SerializeField] private int _sfxPoolSize = 10;
        
        private List<AudioSource> _sfxPool = new List<AudioSource>();
        private int _sfxPoolIndex = 0;
        
        #endregion
        
        #region Sound Libraries
        
        [Header("Sound Libraries")]
        [SerializeField] private SoundLibrary _sfxLibrary;
        [SerializeField] private MusicLibrary _musicLibrary;
        
        #endregion
        
        #region Settings
        
        [Header("Settings")]
        [SerializeField] private float _masterVolume = 1f;
        [SerializeField] private float _musicVolume = 0.7f;
        [SerializeField] private float _sfxVolume = 1f;
        [SerializeField] private float _crossfadeDuration = 1f;
        
        public float MasterVolume => _masterVolume;
        public float MusicVolume => _musicVolume;
        public float SFXVolume => _sfxVolume;
        
        #endregion
        
        #region State
        
        [SerializeField] private bool _isMusicMuted;
        [SerializeField] private bool _isSFXMuted;
        
        public bool IsMusicMuted => _isMusicMuted;
        public bool IsSFXMuted => _isSFXMuted;
        
        private Coroutine _crossfadeCoroutine;
        private string _currentMusicKey;
        
        #endregion
        
        #region Events
        
        /// <summary>Fired when volume settings change.</summary>
        public event Action<float, float, float> OnVolumeChanged;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeAudioSources();
        }
        
        private void Start()
        {
            LoadSettings();
            ApplyVolumes();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes audio sources and pools.
        /// </summary>
        private void InitializeAudioSources()
        {
            // Create music sources if needed
            if (_musicSource == null)
            {
                var musicObj = new GameObject("MusicSource");
                musicObj.transform.SetParent(transform);
                _musicSource = musicObj.AddComponent<AudioSource>();
                _musicSource.loop = true;
                _musicSource.playOnAwake = false;
                _musicSource.outputAudioMixerGroup = _musicGroup;
            }
            
            if (_musicCrossfadeSource == null)
            {
                var crossfadeObj = new GameObject("MusicCrossfadeSource");
                crossfadeObj.transform.SetParent(transform);
                _musicCrossfadeSource = crossfadeObj.AddComponent<AudioSource>();
                _musicCrossfadeSource.loop = true;
                _musicCrossfadeSource.playOnAwake = false;
                _musicCrossfadeSource.outputAudioMixerGroup = _musicGroup;
            }
            
            // Create SFX pool
            for (int i = 0; i < _sfxPoolSize; i++)
            {
                var sfxObj = new GameObject($"SFXSource_{i}");
                sfxObj.transform.SetParent(transform);
                var source = sfxObj.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.outputAudioMixerGroup = _sfxGroup;
                _sfxPool.Add(source);
            }
        }
        
        #endregion
        
        #region Music Playback
        
        /// <summary>
        /// Plays music by key with crossfade.
        /// </summary>
        public void PlayMusic(string key, bool crossfade = true)
        {
            if (key == _currentMusicKey && _musicSource.isPlaying)
            {
                return; // Already playing
            }
            
            AudioClip clip = _musicLibrary?.GetClip(key);
            if (clip == null)
            {
                Debug.LogWarning($"[AudioManager] Music not found: {key}");
                return;
            }
            
            _currentMusicKey = key;
            
            if (crossfade && _musicSource.isPlaying)
            {
                if (_crossfadeCoroutine != null)
                {
                    StopCoroutine(_crossfadeCoroutine);
                }
                _crossfadeCoroutine = StartCoroutine(CrossfadeMusic(clip));
            }
            else
            {
                _musicSource.clip = clip;
                _musicSource.Play();
            }
            
            Debug.Log($"[AudioManager] Playing music: {key}");
        }
        
        /// <summary>
        /// Plays music clip directly.
        /// </summary>
        public void PlayMusic(AudioClip clip, bool crossfade = true)
        {
            if (clip == null) return;
            
            if (clip == _musicSource.clip && _musicSource.isPlaying)
            {
                return;
            }
            
            _currentMusicKey = clip.name;
            
            if (crossfade && _musicSource.isPlaying)
            {
                if (_crossfadeCoroutine != null)
                {
                    StopCoroutine(_crossfadeCoroutine);
                }
                _crossfadeCoroutine = StartCoroutine(CrossfadeMusic(clip));
            }
            else
            {
                _musicSource.clip = clip;
                _musicSource.Play();
            }
        }
        
        /// <summary>
        /// Crossfades between music tracks.
        /// </summary>
        private IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            // Swap sources
            var oldSource = _musicSource;
            var newSource = _musicCrossfadeSource;
            
            newSource.clip = newClip;
            newSource.volume = 0f;
            newSource.Play();
            
            float elapsed = 0f;
            float startVolume = oldSource.volume;
            
            while (elapsed < _crossfadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _crossfadeDuration;
                
                oldSource.volume = Mathf.Lerp(startVolume, 0f, t);
                newSource.volume = Mathf.Lerp(0f, _musicVolume, t);
                
                yield return null;
            }
            
            oldSource.Stop();
            oldSource.volume = startVolume;
            
            // Swap references
            _musicSource = newSource;
            _musicCrossfadeSource = oldSource;
            
            _crossfadeCoroutine = null;
        }
        
        /// <summary>
        /// Stops music playback.
        /// </summary>
        public void StopMusic(bool fade = true)
        {
            if (_crossfadeCoroutine != null)
            {
                StopCoroutine(_crossfadeCoroutine);
                _crossfadeCoroutine = null;
            }
            
            if (fade)
            {
                StartCoroutine(FadeOutMusic());
            }
            else
            {
                _musicSource.Stop();
            }
            
            _currentMusicKey = null;
        }
        
        /// <summary>
        /// Fades out music.
        /// </summary>
        private IEnumerator FadeOutMusic()
        {
            float startVolume = _musicSource.volume;
            float elapsed = 0f;
            
            while (elapsed < _crossfadeDuration)
            {
                elapsed += Time.deltaTime;
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / _crossfadeDuration);
                yield return null;
            }
            
            _musicSource.Stop();
            _musicSource.volume = startVolume;
        }
        
        /// <summary>
        /// Pauses music.
        /// </summary>
        public void PauseMusic()
        {
            _musicSource.Pause();
        }
        
        /// <summary>
        /// Resumes music.
        /// </summary>
        public void ResumeMusic()
        {
            _musicSource.UnPause();
        }
        
        #endregion
        
        #region SFX Playback
        
        /// <summary>
        /// Plays SFX by key.
        /// </summary>
        public void PlaySFX(string key, float volumeScale = 1f, float pitchVariance = 0f)
        {
            if (_isSFXMuted) return;
            
            AudioClip clip = _sfxLibrary?.GetClip(key);
            if (clip == null)
            {
                Debug.LogWarning($"[AudioManager] SFX not found: {key}");
                return;
            }
            
            PlaySFX(clip, volumeScale, pitchVariance);
        }
        
        /// <summary>
        /// Plays SFX clip directly.
        /// </summary>
        public void PlaySFX(AudioClip clip, float volumeScale = 1f, float pitchVariance = 0f)
        {
            if (_isSFXMuted || clip == null) return;
            
            AudioSource source = GetAvailableSFXSource();
            
            source.clip = clip;
            source.volume = _sfxVolume * volumeScale;
            source.pitch = 1f + UnityEngine.Random.Range(-pitchVariance, pitchVariance);
            source.Play();
        }
        
        /// <summary>
        /// Plays SFX at world position (3D sound).
        /// </summary>
        public void PlaySFXAtPosition(string key, Vector3 position, float volumeScale = 1f)
        {
            if (_isSFXMuted) return;
            
            AudioClip clip = _sfxLibrary?.GetClip(key);
            if (clip == null) return;
            
            AudioSource.PlayClipAtPoint(clip, position, _sfxVolume * volumeScale);
        }
        
        /// <summary>
        /// Gets an available SFX source from pool.
        /// </summary>
        private AudioSource GetAvailableSFXSource()
        {
            // Find a non-playing source
            for (int i = 0; i < _sfxPool.Count; i++)
            {
                int index = (_sfxPoolIndex + i) % _sfxPool.Count;
                if (!_sfxPool[index].isPlaying)
                {
                    _sfxPoolIndex = (index + 1) % _sfxPool.Count;
                    return _sfxPool[index];
                }
            }
            
            // All busy, use next in rotation
            _sfxPoolIndex = (_sfxPoolIndex + 1) % _sfxPool.Count;
            return _sfxPool[_sfxPoolIndex];
        }
        
        #endregion
        
        #region Common Sound Keys
        
        /// <summary>
        /// Plays merge sound based on tier.
        /// </summary>
        public void PlayMergeSound(int tier)
        {
            string key = $"merge_tier_{Mathf.Clamp(tier, 1, 8)}";
            float volumeScale = 1f + (tier * 0.1f);
            PlaySFX(key, volumeScale, 0.05f);
        }
        
        /// <summary>
        /// Plays UI button click.
        /// </summary>
        public void PlayButtonClick()
        {
            PlaySFX(Constants.SFX_UI_BUTTON_CLICK, 0.8f);
        }
        
        /// <summary>
        /// Plays level complete fanfare.
        /// </summary>
        public void PlayLevelComplete(int stars)
        {
            string key = stars >= 3 ? Constants.SFX_LEVEL_COMPLETE_3STAR : Constants.SFX_LEVEL_COMPLETE;
            PlaySFX(key, 1f);
        }
        
        /// <summary>
        /// Plays level fail sound.
        /// </summary>
        public void PlayLevelFail()
        {
            PlaySFX(Constants.SFX_LEVEL_FAIL, 1f);
        }
        
        /// <summary>
        /// Plays powerup sound.
        /// </summary>
        public void PlayPowerupSound(PowerupType type)
        {
            string key = type switch
            {
                PowerupType.Hammer => Constants.SFX_POWERUP_HAMMER,
                PowerupType.Shuffle => Constants.SFX_POWERUP_SHUFFLE,
                PowerupType.Undo => Constants.SFX_POWERUP_UNDO,
                _ => Constants.SFX_POWERUP_GENERIC
            };
            PlaySFX(key, 1f);
        }
        
        #endregion
        
        #region Volume Control
        
        /// <summary>
        /// Sets master volume.
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
            SaveSettings();
            OnVolumeChanged?.Invoke(_masterVolume, _musicVolume, _sfxVolume);
        }
        
        /// <summary>
        /// Sets music volume.
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            _musicVolume = Mathf.Clamp01(volume);
            _musicSource.volume = _musicVolume;
            ApplyVolumes();
            SaveSettings();
            OnVolumeChanged?.Invoke(_masterVolume, _musicVolume, _sfxVolume);
        }
        
        /// <summary>
        /// Sets SFX volume.
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
            SaveSettings();
            OnVolumeChanged?.Invoke(_masterVolume, _musicVolume, _sfxVolume);
        }
        
        /// <summary>
        /// Toggles music mute.
        /// </summary>
        public void ToggleMusicMute()
        {
            _isMusicMuted = !_isMusicMuted;
            _musicSource.mute = _isMusicMuted;
            SaveSettings();
        }
        
        /// <summary>
        /// Toggles SFX mute.
        /// </summary>
        public void ToggleSFXMute()
        {
            _isSFXMuted = !_isSFXMuted;
            SaveSettings();
        }
        
        /// <summary>
        /// Applies volume settings to mixer.
        /// </summary>
        private void ApplyVolumes()
        {
            if (_audioMixer != null)
            {
                // Convert to decibels (-80 to 0)
                float masterDb = LinearToDecibel(_masterVolume);
                float musicDb = LinearToDecibel(_musicVolume);
                float sfxDb = LinearToDecibel(_sfxVolume);
                
                _audioMixer.SetFloat("MasterVolume", masterDb);
                _audioMixer.SetFloat("MusicVolume", musicDb);
                _audioMixer.SetFloat("SFXVolume", sfxDb);
            }
        }
        
        /// <summary>
        /// Converts linear volume to decibels.
        /// </summary>
        private float LinearToDecibel(float linear)
        {
            return linear > 0.0001f ? 20f * Mathf.Log10(linear) : -80f;
        }
        
        #endregion
        
        #region Settings Persistence
        
        /// <summary>
        /// Saves audio settings.
        /// </summary>
        private void SaveSettings()
        {
            PlayerPrefs.SetFloat(Constants.SAVE_KEY_MASTER_VOLUME, _masterVolume);
            PlayerPrefs.SetFloat(Constants.SAVE_KEY_MUSIC_VOLUME, _musicVolume);
            PlayerPrefs.SetFloat(Constants.SAVE_KEY_SFX_VOLUME, _sfxVolume);
            PlayerPrefs.SetInt("MusicMuted", _isMusicMuted ? 1 : 0);
            PlayerPrefs.SetInt("SFXMuted", _isSFXMuted ? 1 : 0);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Loads audio settings.
        /// </summary>
        private void LoadSettings()
        {
            _masterVolume = PlayerPrefs.GetFloat(Constants.SAVE_KEY_MASTER_VOLUME, 1f);
            _musicVolume = PlayerPrefs.GetFloat(Constants.SAVE_KEY_MUSIC_VOLUME, Constants.DEFAULT_MUSIC_VOLUME);
            _sfxVolume = PlayerPrefs.GetFloat(Constants.SAVE_KEY_SFX_VOLUME, Constants.DEFAULT_SFX_VOLUME);
            _isMusicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
            _isSFXMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;
            
            _musicSource.mute = _isMusicMuted;
        }
        
        #endregion
    }
    
    /// <summary>
    /// Library of SFX clips.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "AnimalMerge/Sound Library")]
    public class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public class SoundEntry
        {
            public string Key;
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume = 1f;
            [Range(0f, 0.3f)] public float PitchVariance = 0.05f;
        }
        
        [SerializeField] private List<SoundEntry> _sounds = new List<SoundEntry>();
        
        private Dictionary<string, SoundEntry> _lookup;
        
        private void OnEnable()
        {
            _lookup = new Dictionary<string, SoundEntry>();
            foreach (var sound in _sounds)
            {
                if (!string.IsNullOrEmpty(sound.Key))
                {
                    _lookup[sound.Key] = sound;
                }
            }
        }
        
        public AudioClip GetClip(string key)
        {
            if (_lookup == null) OnEnable();
            return _lookup.TryGetValue(key, out var entry) ? entry.Clip : null;
        }
        
        public SoundEntry GetEntry(string key)
        {
            if (_lookup == null) OnEnable();
            return _lookup.TryGetValue(key, out var entry) ? entry : null;
        }
    }
    
    /// <summary>
    /// Library of music tracks.
    /// </summary>
    [CreateAssetMenu(fileName = "MusicLibrary", menuName = "AnimalMerge/Music Library")]
    public class MusicLibrary : ScriptableObject
    {
        [Serializable]
        public class MusicEntry
        {
            public string Key;
            public AudioClip Clip;
            public ChapterTheme Chapter;
        }
        
        [SerializeField] private List<MusicEntry> _tracks = new List<MusicEntry>();
        
        private Dictionary<string, AudioClip> _lookup;
        
        private void OnEnable()
        {
            _lookup = new Dictionary<string, AudioClip>();
            foreach (var track in _tracks)
            {
                if (!string.IsNullOrEmpty(track.Key))
                {
                    _lookup[track.Key] = track.Clip;
                }
            }
        }
        
        public AudioClip GetClip(string key)
        {
            if (_lookup == null) OnEnable();
            return _lookup.TryGetValue(key, out var clip) ? clip : null;
        }
        
        public AudioClip GetChapterMusic(ChapterTheme chapter)
        {
            foreach (var track in _tracks)
            {
                if (track.Chapter == chapter)
                {
                    return track.Clip;
                }
            }
            return null;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseOfSecret
{
    [Serializable]
    public class AudioClipEntry
    {
        public string clipID;
        public AudioClip clip;
    }

    /// <summary>
    /// Separate BGM looping channel and SFX one-shot channel.
    /// Safely logs when placeholder clips are not yet assigned.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clip Registry")]
        [SerializeField] private List<AudioClipEntry> bgmClips = new List<AudioClipEntry>();
        [SerializeField] private List<AudioClipEntry> sfxClips = new List<AudioClipEntry>();

        public void ConfigureClips(List<AudioClipEntry> bgms, List<AudioClipEntry> sfxs)
        {
            bgmClips = bgms ?? new List<AudioClipEntry>();
            sfxClips = sfxs ?? new List<AudioClipEntry>();
        }

        private void Awake()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.volume = 0.65f;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.volume = 0.9f;
            }
        }

        public void HandleAudioRequest(bool isBgm, string clipID)
        {
            if (isBgm) PlayBgm(clipID);
            else PlaySfx(clipID);
        }

        public void PlayBgm(string clipID)
        {
            AudioClip clip = FindClip(bgmClips, clipID);
            if (clip == null)
            {
                Debug.Log($"[AudioManager] Placeholder BGM requested: {clipID}");
                return;
            }

            if (bgmSource.clip == clip && bgmSource.isPlaying) return;
            bgmSource.clip = clip;
            bgmSource.Play();
        }

        public void PlaySfx(string clipID)
        {
            AudioClip clip = FindClip(sfxClips, clipID);
            if (clip == null)
            {
                Debug.Log($"[AudioManager] Placeholder SFX requested: {clipID}");
                return;
            }

            sfxSource.PlayOneShot(clip);
        }

        private static AudioClip FindClip(List<AudioClipEntry> list, string id)
        {
            if (list == null || string.IsNullOrWhiteSpace(id)) return null;
            foreach (var entry in list)
            {
                if (string.Equals(entry.clipID, id, StringComparison.OrdinalIgnoreCase))
                    return entry.clip;
            }
            return null;
        }
    }
}

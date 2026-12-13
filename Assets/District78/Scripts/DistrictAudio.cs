using UnityEngine;

namespace District78
{
    public sealed class DistrictAudio : MonoBehaviour
    {
        public AudioSource music, ambience, sfx;
        public AudioClip step, success, hit, click;
        public void Play(AudioClip clip) { if (clip && sfx) sfx.PlayOneShot(clip); }
        public void Mix(float m, float s) { music.volume = m; ambience.volume = s * .3f; sfx.volume = s; }
    }
}

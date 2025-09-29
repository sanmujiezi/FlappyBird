using System;
using UnityEngine;

namespace QFramework
{
    public class PlayMusicWithClip
    {
        public static void Execute(AudioClip clip, bool loop = true, Action onBeganCallback = null,
            Action onEndCallback = null, float volume = 1f)
        {
            AudioManager.Instance.CheckAudioListener();
            var audioMgr = AudioManager.Instance;
            audioMgr.CurrentMusicName = "music" + clip.GetHashCode();

            Debug.Log(">>>>>> Start Play Music");
            AudioKit.MusicPlayer.VolumeScale(volume)
                .OnStart(onBeganCallback);
            AudioKit.MusicPlayer.SetAudioExt(audioMgr.gameObject, clip, audioMgr.CurrentMusicName, loop);
            AudioKit.MusicPlayer.OnFinish(onEndCallback);
        }
    }
}
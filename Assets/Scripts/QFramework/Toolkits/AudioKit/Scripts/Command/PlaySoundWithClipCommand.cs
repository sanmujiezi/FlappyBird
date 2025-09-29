using System;
using UnityEngine;

namespace QFramework
{
    internal class PlaySoundWithClipCommand
    {
        internal static AudioPlayer Execute(AudioClip clip, bool loop = false, Action<AudioPlayer> callBack = null,
            float volume = 1.0f,float pitch = 1)
        {
            AudioManager.Instance.CheckAudioListener();
            if (!AudioKit.Settings.IsSoundOn.Value) return null;
            if (!AudioKit.CanPlaySound(clip.name)) return null;

            var soundPlayer = AudioPlayer.Allocate(AudioKit.Settings.SoundVolume);
            soundPlayer.VolumeScale(volume)
                .SetAudioExt(AudioManager.Instance.gameObject, clip, "sound" + clip.GetHashCode(), loop);

            soundPlayer.Pitch(pitch);
            
            soundPlayer.OnFinish(() =>
            {
                callBack?.Invoke(soundPlayer);
            });
            
            soundPlayer.OnRelease(() =>
            {
                RemoveSoundPlayerFromPoolCommand.Execute(soundPlayer);
            });

            AddSoundPlayer2PoolCommand.Execute(soundPlayer);
            return soundPlayer;
        }
    }
}
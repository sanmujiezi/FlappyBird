using System;

namespace QFramework
{
    internal class PlaySoundCommand
    {
        internal static AudioPlayer Execute(string soundName, bool loop = false, Action<AudioPlayer> callBack = null,
            float volume = 1.0f,float pitch = 1)
        {
            AudioManager.Instance.CheckAudioListener();
            if (!AudioKit.Settings.IsSoundOn.Value) return null;
            if (!AudioKit.CanPlaySound(soundName)) return null;
            var soundPlayer = AudioPlayer.Allocate(AudioKit.Settings.SoundVolume);
            
            soundPlayer.VolumeScale(volume)
                .SetAudio(AudioManager.Instance.gameObject, soundName, loop);
            
            soundPlayer.Pitch(pitch);
            
            soundPlayer.OnFinish(() =>
            {
                callBack?.Invoke(soundPlayer);
                AudioKit.SoundFinish(soundName);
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
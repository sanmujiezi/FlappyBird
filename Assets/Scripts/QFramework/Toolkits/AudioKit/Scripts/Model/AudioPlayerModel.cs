using System;
using System.Collections.Generic;
using System.Linq;

namespace QFramework
{
    internal class AudioPlayerModel : AbstractModel
    {
        public Dictionary<string, List<AudioPlayer>> SoundPlayerInPlaying =
            new Dictionary<string, List<AudioPlayer>>(30);

        protected override void OnInit()
        {
        }
        
        internal void ClearAllPlayingSound() => SoundPlayerInPlaying.Clear();

        internal void RemoveSoundPlayerFromPool(AudioPlayer audioPlayer) =>
            SoundPlayerInPlaying[audioPlayer.GetName].Remove(audioPlayer);

        internal void AddSoundPlayer2Pool(AudioPlayer audioPlayer)
        {
            if (SoundPlayerInPlaying.ContainsKey(audioPlayer.GetName))
            {
                SoundPlayerInPlaying[audioPlayer.GetName].Add(audioPlayer);
            }
            else
            {
                SoundPlayerInPlaying.Add(audioPlayer.GetName, new List<AudioPlayer> { audioPlayer });
            }
        }

        public void ForEachAllSound(Action<AudioPlayer> operation)
        {
            var soundPlayerInPlaying =
                SoundPlayerInPlaying.SelectMany(keyValuePair => keyValuePair.Value);

            var pool = ListPool<AudioPlayer>.Get((SoundPlayerInPlaying.Count / 8 + 1) * 16);

            foreach (var audioPlayer in soundPlayerInPlaying)
            {
                pool.Add(audioPlayer);
            }

            foreach (var audioPlayer in pool)
            {
                operation(audioPlayer);
            }

            pool.Release2Pool();
        }
    }
}
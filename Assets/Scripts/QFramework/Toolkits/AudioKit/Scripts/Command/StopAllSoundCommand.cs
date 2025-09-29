namespace QFramework
{
    internal class StopAllSoundCommand
    {
        internal static void Execute()
        {
            AudioKitArchitecture.AudioPlayerModel.ForEachAllSound(player=>player.Stop());
            AudioKitArchitecture.AudioPlayerModel.ClearAllPlayingSound();
        }
    }
}
namespace QFramework
{
    internal class ForEachAllSoundCommand
    {
        internal static void Execute(System.Action<AudioPlayer> onEach)
        {
            AudioKitArchitecture.AudioPlayerModel.ForEachAllSound(onEach);
        }
    }
}
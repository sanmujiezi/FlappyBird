namespace QFramework
{
    public class RemoveSoundPlayerFromPoolCommand
    {
        internal static void Execute(AudioPlayer player)
        {
            AudioKitArchitecture.AudioPlayerModel.RemoveSoundPlayerFromPool(player);
        }
    }
}
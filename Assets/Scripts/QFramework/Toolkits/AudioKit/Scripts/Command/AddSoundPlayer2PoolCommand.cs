namespace QFramework
{
    public class AddSoundPlayer2PoolCommand
    {
        internal static void Execute(AudioPlayer player)
        {
            AudioKitArchitecture.AudioPlayerModel.AddSoundPlayer2Pool(player);
        }
    }
}
using QFramework;
using QFramework.FlappyBird;

namespace Game.Command
{
    public static class GameCommand
    {
        public class AddScoreCommand: AbstractCommand
        {
            protected override void OnExecute()
            {
                FlappyBird.Score.Value++;
                AudioKit.PlaySound("AddScore");
            }
        }
    }
}
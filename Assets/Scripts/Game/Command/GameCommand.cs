using System.Collections;
using QFramework;
using QFramework.FlappyBird;
using UnityEngine;


namespace Game.Command
{
    public static class GameCommand
    {
        public class AddScoreCommand : AbstractCommand
        {
            protected override void OnExecute()
            {
                FlappyBird.Score.Value++;
                AudioKit.PlaySound("AddScore");
                GameEvent.GameEvent.AddScoreEvent @event = new GameEvent.GameEvent.AddScoreEvent()
                {
                    Score = FlappyBird.Score.Value,
                };
                this.SendEvent(@event);
            }
        }

        public class StartGameCommmand : AbstractCommand
        {
            protected override void OnExecute()
            {
                UIKit.OpenPanel<UIStartPanel>();
                this.SendEvent<GameEvent.GameEvent.GameStart>();
            }
        }

        public class EnterGameCommand : AbstractCommand
        {
            public MonoBehaviour Behaviour;
            protected override void OnExecute()
            {
                UIKit.ClosePanel<UIStartPanel>();
                
                
                
                var sceneLoader = this.GetUtility<ScenesLoader>();
                sceneLoader.Init(Behaviour);
                sceneLoader.LoadSceneAsync("GameScene");
            }
            
        }
    }
}
using UnityEngine;

namespace QFramework.FlappyBird
{
    public enum GameStates
    {
        NotStart,
        Started,
        GameOver
    }

    public class FlappyBird : Architecture<FlappyBird>
    {
        private StorageUntility storageUntility;
        public static BindableProperty<int> BestScore = new BindableProperty<int>(0);
        public static BindableProperty<int> Score = new BindableProperty<int>(0);
        public static BindableProperty<GameStates> GameState = new BindableProperty<GameStates>(GameStates.NotStart);

        protected override void Init()
        {
            this.RegisterUtility(new StorageUntility());
            this.RegisterUtility(new ScenesLoader());
            this.RegisterSystem(new StageAniSystem());
            storageUntility = GetUtility<StorageUntility>();
            BestScore.Value = storageUntility.LoadInt(nameof(BestScore));

            
            GameState.RegisterWithInitValue(state =>
            {
                Debug.LogWarning("StateChange");
                if (state == GameStates.GameOver)
                {
                    Time.timeScale = 0;
                    Debug.Log("GameOver");
                    AudioKit.PlaySound("GameOver");
                    UIKit.ClosePanel<UIGameMainPanel>();
                    UIKit.OpenPanel<UIGameOverPanel>();
                }
                else if (state == GameStates.Started)
                {
                    Score.Value = 0;
                }
                else if (state == GameStates.NotStart)
                {
                    Time.timeScale = 1;
                    
                }
            });

            Score.RegisterWithInitValue(score =>
            {
                if (score > BestScore.Value)
                {
                    BestScore.Value = score;
                }
            });

            BestScore.Register(bestScore =>
            {
                storageUntility.SaveInt(nameof(BestScore), bestScore);
            });
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void InitFrameWork()
        {
            ResKit.Init();
            var flappBird = FlappyBird.Interface;
        }
    }
}
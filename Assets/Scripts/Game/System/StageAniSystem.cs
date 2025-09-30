using System.Collections.Generic;

namespace QFramework.FlappyBird
{
    public class StageAniSystem : AbstractSystem
    {
        public Dictionary<string, Dictionary<string, StagePlayer>> stageDic;

        protected override void OnInit()
        {
            stageDic = new Dictionary<string, Dictionary<string, StagePlayer>>();
        }

        /// <summary>
        /// 添加一个舞台节目，与节目演员
        /// </summary>
        /// <param name="stageName">节目名</param>
        /// <param name="_stagePlayer">演员表</param>
        public void AddStageDic(string stageName, StagePlayer _stagePlayer)
        {
            //节目是否存在
            if (stageDic.ContainsKey(stageName))
            {
                //核实演员
                
                    if (!stageDic[stageName].ContainsKey(_stagePlayer.stageName))
                    {
                        stageDic[stageName].Add(_stagePlayer.stageName, _stagePlayer);
                    }
                
            }
            else
            {
                stageDic.Add(stageName, new Dictionary<string, StagePlayer>()
                {
                    {_stagePlayer.stageName,_stagePlayer}
                });
            }
        }

        public void PlayStage(string stageName)
        {
            switch (stageName)
            {
                
            }
        }

        public void EnterGameStage()
        {
            var stagePlayers = stageDic[StageDefine.EnterGameState];
            StagePlayer startPlayer = stagePlayers["StartPlayer"];
        }
    }
}
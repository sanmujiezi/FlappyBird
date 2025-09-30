using System;
using System.Collections.Generic;
using UnityEngine;

namespace QFramework.FlappyBird
{
    public class StagePlayer : MonoBehaviour,ICanGetSystem
    {
        public string stageName;

        private void Awake()
        {
            var stageSystem = this.GetSystem<StageAniSystem>();
            stageSystem.AddStageDic(StageDefine.EnterGameState,this);
        }

        public IArchitecture GetArchitecture()
        {
            return FlappyBird.Interface;
        }
    }
}
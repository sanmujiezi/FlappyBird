using System;
using Game.Command;
using UnityEngine;
using QFramework;
using QFramework.Example;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace QFramework.FlappyBird
{
    public partial class Pipe : ViewController,ICanSendCommand
    {
        private SpriteRenderer _rendererTop;
        private SpriteRenderer _rendererBottom;
        private bool _canAdd = true;

        private void Start()
        {
            _rendererTop = transform.Find("PipeTop").GetComponent<SpriteRenderer>();
            _rendererBottom = transform.Find("PipeBottom").GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (transform.position.x <= -20)
            {
                PipeGenerator._pipPool.Recycle(this);
            }

            if (transform.position.x < -1 && _canAdd)
            {
                Debug.Log("加一分");
                this.SendCommand<GameCommand.AddScoreCommand>();
                _canAdd = false;
            }
        }

        public void PipReset(Transform initPos)
        {
            this.Hide();
            transform.position = initPos.position;
            _canAdd = true;
        }

        public IArchitecture GetArchitecture()
        {
            return FlappyBird.Interface;
        }
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;
using QFramework.FlappyBird;
using Unity.Mathematics;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace QFramework.Example
{
	public partial class PipeGenerator : ViewController
	{
		public static SimpleObjectPool<Pipe> _pipPool;
		public Transform pipesParent;
		public float minTime = 1.5f;
		public float maxTime = 3f;
		public float maxGeneraHeight = 3f;
		public float minGeneraHeight = -2.5f;
		private float _durationTime = 0f;
		private float _mGenerateTime = 0f;
		
		void Start()
		{
			PipeTemplete.Hide();
			_mGenerateTime = Time.time;
			_durationTime = UnityEngine.Random.Range(minTime, maxTime);
			_pipPool = new SimpleObjectPool<Pipe>(() =>
			{
				return Instantiate(PipeTemplete.gameObject,pipesParent).GetComponent<Pipe>().Hide();
			}, (pipe)=>
			{
				pipe.PipReset(PipeGenratorPos);
			},5);
		}

		private void Update()
		{
			if (FlappyBird.FlappyBird.GameState.Value == GameStates.Started)
			{
				if (Time.time - _mGenerateTime > _durationTime)
				{
					_mGenerateTime = Time.time;
					_durationTime = Random.Range(minTime, maxTime);
					var obj = _pipPool.Allocate();
					obj.transform.position = PipeGenratorPos.position;
					obj.transform.localRotation = quaternion.identity;
					obj.LocalPositionY(Random.Range(minGeneraHeight, maxGeneraHeight)).Show();
				}
			}
		}

		private void OnDestroy()
		{
			_pipPool = null;
		}
	}
}

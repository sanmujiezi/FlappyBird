using System;
using UnityEngine;
using QFramework;

namespace QFramework.QTest
{
	public class CounterAppModel : AbstractModel
	{
		private int _mCount;

		public int Count
		{
			get => _mCount;
			set
			{
				if (_mCount != value)
				{
					_mCount = value;
				}
			}
		}
		
		protected override void OnInit()
		{
			var storage = this.GetUtility<Storage>();
			Count = storage.LoadInt(nameof(Count));
			CounterApp.Interface.RegisterEvent<CountChangeEvent>(e =>
			{
				this.GetUtility<Storage>().SaveInt(nameof(Count),Count);
			});
		}
	}

	public class Storage : IUtility
	{
		public void SaveInt(string key, int value)
		{
			PlayerPrefs.SetInt(key,value);
		}

		public int LoadInt(string key,int defaultValue = 0)
		{
			return PlayerPrefs.GetInt(key, defaultValue);
		}
	}
	

	public struct CountChangeEvent
	{
		
	}

	public class CounterApp : Architecture<CounterApp>
	{
		protected override void Init()
		{
			this.RegisterModel(new CounterAppModel());
			this.RegisterUtility(new Storage());
		}
	}

	public class IncreaseCountCommand : AbstractCommand
	{
		protected override void OnExecute()
		{
			this.GetModel<CounterAppModel>().Count++;
			this.SendEvent<CountChangeEvent>();
		}
	}
	
	public class DecreaseCountCommand : AbstractCommand
	{
		protected override void OnExecute()
		{
			this.GetModel<CounterAppModel>().Count--;
			this.SendEvent<CountChangeEvent>();
		}
	}
	
	public partial class AddView : ViewController,IController
	{
		private CounterAppModel _mModel;
		void Start()
		{
			_mModel = this.GetModel<CounterAppModel>();
			
			AddBtn.onClick.AddListener(() =>
			{
				this.SendCommand<IncreaseCountCommand>();
			});

			ReduceBtn.onClick.AddListener(() =>
			{
				this.SendCommand<DecreaseCountCommand>();
			});
			
			UpdateView();

			this.RegisterEvent<CountChangeEvent>(e =>
			{
				UpdateView();
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}

		private void UpdateView()
		{
			CountText.text = _mModel.Count.ToString();
		}

		public IArchitecture GetArchitecture()
		{
			return CounterApp.Interface;
		}

		private void OnDestroy()
		{
			_mModel = null;
		}
		
	}
}

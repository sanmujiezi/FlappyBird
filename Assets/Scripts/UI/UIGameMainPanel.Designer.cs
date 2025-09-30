using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
	// Generate Id:c78c683a-ae8f-4ba1-aa0e-3be092f12589
	public partial class UIGameMainPanel
	{
		public const string Name = "UIGameMainPanel";
		
		[SerializeField]
		public TMPro.TextMeshProUGUI BestScoreText;
		[SerializeField]
		public TMPro.TextMeshProUGUI ScoreText;
		[SerializeField]
		public TMPro.TextMeshProUGUI TipsText;
		[SerializeField]
		public UnityEngine.Animator mAddScoreEffect;
		
		private UIGameMainPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			BestScoreText = null;
			ScoreText = null;
			TipsText = null;
			mAddScoreEffect = null;
			
			mData = null;
		}
		
		public UIGameMainPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIGameMainPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIGameMainPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}

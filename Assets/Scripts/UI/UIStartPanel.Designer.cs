using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
	// Generate Id:81a38f6a-1bed-4e36-8ba0-e07009a5edef
	public partial class UIStartPanel
	{
		public const string Name = "UIStartPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button InteractBtn;
		[SerializeField]
		public UnityEngine.UI.Slider m_StartSlider;
		[SerializeField]
		public UnityEngine.UI.Button m_SettingsBtn;
		
		private UIStartPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			InteractBtn = null;
			m_StartSlider = null;
			m_SettingsBtn = null;
			
			mData = null;
		}
		
		public UIStartPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIStartPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIStartPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}

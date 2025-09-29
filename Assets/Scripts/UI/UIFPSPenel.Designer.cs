using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
	// Generate Id:825da4db-9e9d-4839-b564-87a57e736162
	public partial class UIFPSPenel
	{
		public const string Name = "UIFPSPenel";
		
		[SerializeField]
		public TMPro.TextMeshProUGUI FpsText;
		
		private UIFPSPenelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			FpsText = null;
			
			mData = null;
		}
		
		public UIFPSPenelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIFPSPenelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIFPSPenelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}

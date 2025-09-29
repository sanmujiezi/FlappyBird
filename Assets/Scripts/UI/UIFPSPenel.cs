using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
	public class UIFPSPenelData : UIPanelData
	{
	}
	public partial class UIFPSPenel : UIPanel
	{
		private IEnumerator _updateFpsIE;
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIFPSPenelData ?? new UIFPSPenelData();
			// please add init code here
			_updateFpsIE = UpdateFPSText();
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
			StartCoroutine(_updateFpsIE);
		}
		
		protected override void OnShow()
		{
		}

		protected override void OnHide()
		{
			StopCoroutine(_updateFpsIE);
		}
		
		protected override void OnClose()
		{
		}

		IEnumerator UpdateFPSText()
		{
			while (true)
			{
				yield return new WaitForSeconds(1f);
				FpsText.text = "FPS: " + (int) (1f / Time.deltaTime);
			}
		}
		
		
	}
}

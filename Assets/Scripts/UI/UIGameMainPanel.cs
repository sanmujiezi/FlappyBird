using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
	public class UIGameMainPanelData : UIPanelData
	{
	}
	public partial class UIGameMainPanel : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIGameMainPanelData ?? new UIGameMainPanelData();
			// please add init code here
			FlappyBird.Score.RegisterWithInitValue(score =>
			{
				ScoreText.text = score.ToString();
			}).UnRegisterWhenGameObjectDestroyed(gameObject);

			FlappyBird.BestScore.RegisterWithInitValue(score =>
			{
				BestScoreText.text = "Best: " + score.ToString();
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
		}
		
		protected override void OnShow()
		{
		}

		private void Update()
		{
			if (FlappyBird.GameState.Value == GameStates.NotStart)
			{
				TipsText.Show();
			}
			else
			{
				TipsText.Hide();
			}
		}

		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
		}
	}
}

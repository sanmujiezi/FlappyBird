using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UnityEngine.SceneManagement;

namespace QFramework.FlappyBird
{
	public class UIGameOverPanelData : UIPanelData
	{
	}
	public partial class UIGameOverPanel : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIGameOverPanelData ?? new UIGameOverPanelData();
			// please add init code here
			Debug.Log("Oninit");
			RestartBtn.onClick.AddListener(() =>
			{
				CloseSelf();
				FlappyBird.GameState.Value = GameStates.NotStart;
				UIKit.ClosePanel<UIGameOverPanel>();
				AudioKit.PlaySound("Restart");
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			});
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
			Debug.Log("OnOpen");
		}
		
		protected override void OnShow()
		{
			Debug.Log("OnShow");
		}
		
		protected override void OnHide()
		{
			Debug.Log("OnHide");
		}
		
		protected override void OnClose()
		{
			Debug.Log("OnClose");
		}
	}
}

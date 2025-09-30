using System;
using Game.GameEvent;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.FlappyBird
{
    public class UIStartPanelData : UIPanelData
    {
    }

    public partial class UIStartPanel : UIPanel,ICanSendEvent
    {
        public float sliderSpeed = 0.5f;
        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as UIStartPanelData ?? new UIStartPanelData();
            // please add init code here
            m_StartSlider.value = 0;
            m_StartSlider.maxValue = 1;
            m_StartSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        private void OnSliderValueChanged(float arg0)
        {
            if (arg0 >= 1)
            {
                m_StartSlider.value = 1;
                this.SendEvent<GameEvent.EnterGame>();
            }
        }

        protected override void OnOpen(IUIData uiData = null)
        {
        }

        protected override void OnShow()
        {
        }

        private void Update()
        {
            if (m_StartSlider.value < 1)
            {
                m_StartSlider.value -= Time.deltaTime * sliderSpeed;
            }
        }

        protected override void OnHide()
        {
        }

        protected override void OnClose()
        {
        }

        public IArchitecture GetArchitecture()
        {
            return FlappyBird.Interface;
        }
    }
}
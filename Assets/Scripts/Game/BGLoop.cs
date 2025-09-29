using System;
using QFramework;
using QFramework.FlappyBird;
using UnityEngine;

namespace Game
{
    public class BGLoop : MonoBehaviour
    {
        public Transform bg01;
        public Transform bg02;
        public float speed = 4f;
        public float bgWidth = 20f;

        private float _lastMoveXBg01;
        private float _lastMoveXBg02;

        private void Start()
        {
            _lastMoveXBg01 = bg01.localPosition.x;
            _lastMoveXBg02 = bg02.localPosition.x;
        }

        private void FixedUpdate()
        {
            if (FlappyBird.GameState.Value == GameStates.Started)
            {
                bg01.LocalPositionX(bg01.localPosition.x - speed * Time.fixedDeltaTime);
                bg02.LocalPositionX(bg02.localPosition.x - speed * Time.fixedDeltaTime);
                if (Mathf.Abs(bg01.localPosition.x - _lastMoveXBg01) >= bgWidth)
                {
                    bg01.transform.position =
                        new Vector3(_lastMoveXBg02, bg01.transform.position.y, bg01.transform.position.z);
                    bg02.transform.position =
                        new Vector3(_lastMoveXBg01, bg02.transform.position.y, bg02.transform.position.z);
                    (bg01, bg02) = (bg02, bg01);
                }
            }
        }
    }
}
using System;
using System.Collections;
using UnityEngine;
using QFramework;
using UnityEngine.InputSystem;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace QFramework.FlappyBird
{
    public partial class Player : ViewController
    {
        public float upForce = 1f;

        private Rigidbody2D _rigidbody2D;

        private SpriteRenderer _renderer;
        private bool _checkPlayerInScreen;

        IEnumerator Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();

            yield return new WaitForEndOfFrame();
            _checkPlayerInScreen = true;
            FlappyBird.GameState.RegisterWithInitValue(state =>
            {
                if (state == GameStates.NotStart)
                {
                    _rigidbody2D.bodyType = RigidbodyType2D.Static;
                }
                else
                {
                    _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            UIKit.OpenPanel<UIGameMainPanel>();
            UIKit.OpenPanel<UIFPSPenel>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                if (FlappyBird.GameState.Value == GameStates.NotStart)
                {
                    FlappyBird.GameState.Value = GameStates.Started;
                    Time.timeScale = 1;
                }

                if (FlappyBird.GameState.Value == GameStates.Started)
                {
                    _rigidbody2D.linearVelocity = Vector2.up * upForce;
                    AudioKit.PlaySound("Jump");
                }
            }

            if (_rigidbody2D.linearVelocity.y > 0)
            {
                var angleZ = Mathf.Lerp(0, 30, _rigidbody2D.linearVelocity.y / 5);
                transform.localEulerAngles = new Vector3(0,0, angleZ);
            }
            else
            {
                var angleZ = Mathf.Lerp(0, -30, Mathf.Abs(_rigidbody2D.linearVelocity.y / 5));
                transform.localEulerAngles = new Vector3(0,0, angleZ);
            }

            if (_checkPlayerInScreen && !_renderer.isVisible)
            {
                GameOver();
            }
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Pipe"))
            {
                GameOver();
            }
        }

        private void GameOver()
        {
            if (FlappyBird.GameState.Value == GameStates.Started)
            {
                FlappyBird.GameState.Value = GameStates.GameOver;
            }
        }
    }
}
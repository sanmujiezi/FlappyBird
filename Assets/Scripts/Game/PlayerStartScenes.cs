using System.Collections;
using UnityEngine;

namespace QFramework.FlappyBird
{
    public partial class PlayerStartScenes : ViewController
    {
        private static readonly int IsPlay = Animator.StringToHash("IsPlay");

        public float upForce = 1f;
        public float autoJumpInterval = 0.5f;
        public float autoJumpHeight = 0;
        public float damp = 0.1f;

        private Rigidbody2D _rigidbody2D;
        private Animator _animator;

        private bool _isAutoJump = false;

        private float _autoJumpTime;
        private bool _isStage;
        private Vector3 initPos;

        private void Start()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            initPos = transform.position;
        }

        private void Update()
        {
            if (!_isStage && transform.position.y <= autoJumpHeight)
            {
                _rigidbody2D.bodyType = RigidbodyType2D.Static;
                _animator.enabled = true;
                transform.position = initPos;
            }

            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                _animator.enabled = false;
                _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
                AddUpForce();
                AudioKit.PlaySound("Jump");
            }

            if (_rigidbody2D.linearVelocity.y > 0)
            {
                var angleZ = Mathf.Lerp(0, 30, _rigidbody2D.linearVelocity.y / 5);
                transform.localEulerAngles = new Vector3(0, 0, angleZ);
            }
            else
            {
                var angleZ = Mathf.Lerp(0, -30, Mathf.Abs(_rigidbody2D.linearVelocity.y / 5));
                transform.localEulerAngles = new Vector3(0, 0, angleZ);
            }
        }

        public void AutoJump(float protectHeight)
        {
            _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
            if (!_isAutoJump && transform.position.y <= protectHeight)
            {
                //AddUpForce();
                AddUpAndForwardForce();
                _isAutoJump = true;
                _autoJumpTime = autoJumpInterval;
            }

            if (_isAutoJump && _autoJumpTime > 0)
            {
                _autoJumpTime -= Time.deltaTime;
            }
            else if (_isAutoJump && _autoJumpTime <= 0)
            {
                _autoJumpTime = 0;
                _isAutoJump = false;
            }
        }

        private void AddUpForce()
        {
            _rigidbody2D.linearVelocity = Vector2.up * upForce;
        }

        private void AddUpAndForwardForce()
        {
            _rigidbody2D.linearVelocity = new Vector2(1, 1) * upForce;
        }
    }
}
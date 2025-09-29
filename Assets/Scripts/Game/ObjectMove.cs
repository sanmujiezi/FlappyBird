using UnityEngine;

namespace QFramework.FlappyBird
{
    public class ObjectMove : MonoBehaviour
    {
        public float speed = 3f;
        private void FixedUpdate()
        {
            if (FlappyBird.GameState.Value == GameStates.Started)
            {
                transform.LocalPositionX(transform.localPosition.x - speed * Time.fixedDeltaTime);
            }
        }
    }
}
using UnityEngine;

namespace QFramework.FlappyBird
{
    public static class FPSUntility 
    {
        public static float GetFPS()
        {
            return Mathf.Round(1.0f / Time.deltaTime);
        }

        public static void SetFPS(int fps)
        {
            Application.targetFrameRate = fps;
        }
    }
}
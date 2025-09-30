using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QFramework.FlappyBird
{
    public class ScenesLoader : IUtility
    {
        private MonoBehaviour _behaviour;

        public void Init(MonoBehaviour behaviour)
        {
            _behaviour = behaviour;
        }

        public void LoadSceneAsync(string sceneName)
        {
            if (_behaviour)
            {
                _behaviour.StartCoroutine(LoadSceneCoroutine(sceneName));
            }
            else
            {
                Debug.LogError("未初始化成精加载器的 behavior");
            }
        }

        IEnumerator LoadSceneCoroutine(string sceneName)
        {
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            asyncOperation.allowSceneActivation = false;
            while (asyncOperation.progress < 0.9f)
            {
                Debug.Log("Loading progress: " + (asyncOperation.progress * 100) + "%");
                yield return null;
            }
        
            // 激活场景
            asyncOperation.allowSceneActivation = true;
        }
    }
}
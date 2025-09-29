using UnityEngine;

namespace QFramework
{
    internal class AudioKitArchitecture : Architecture<AudioKitArchitecture>
    {
        #region Model

        internal static AudioKitSettings Settings { get; } = new AudioKitSettings();
        internal static AudioPlayerModel AudioPlayerModel { get; } = new AudioPlayerModel();
        
        internal static AudioLoaderPoolModel AudioLoaderPoolModel { get; } = new AudioLoaderPoolModel();
        
        #endregion


        /// <summary>
        /// AutoInit
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void AutoInit()
        {
            InitArchitecture();
            LogKit.I("AudioKit.Architecture Inited");
        }

        protected override void Init()
        {
            RegisterModel(AudioPlayerModel);
            RegisterModel(AudioLoaderPoolModel);
            RegisterModel(Settings);
        }

    
    }
}
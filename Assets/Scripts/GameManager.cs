using System;
using Game.Command;
using Game.GameEvent;
using QFramework;
using QFramework.FlappyBird;
using UnityEngine;

public class GameManager : MonoBehaviour,IController
{
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
           
        
        this.SendCommand<GameCommand.StartGameCommmand>();
        
        this.RegisterEvent<GameEvent.EnterGame>((e) =>
        {
            this.SendCommand(new GameCommand.EnterGameCommand()
            {
                Behaviour = this
            });
            
        }).UnRegisterWhenGameObjectDestroyed(this);
        
        this.RegisterEvent<GameEvent.GameOver>((e) =>
        {
            
        }).UnRegisterWhenGameObjectDestroyed(this);
    }

    public IArchitecture GetArchitecture()
    {
        return FlappyBird.Interface;
    }
}
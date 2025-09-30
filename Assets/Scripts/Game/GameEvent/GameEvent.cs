namespace Game.GameEvent
{
    public static class GameEvent
    {
        public struct AddScoreEvent 
        {
            public int Score;
        }
        
        public struct GameStart {}
        public struct EnterGame {}
        public struct GameOver {}
        
    }
}
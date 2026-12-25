namespace FunAndGamesWithSharpDX.Engine
{
    public class MoveState
    {
        public bool Stop { get; set; }
        public bool MoveForward { get; set; }
        public bool MoveBackward { get; set; }
        public bool MoveLeft { get; set; }
        public bool MoveRight { get; set; }
        public bool RotateLeft { get; set; }
        public bool RotateRight { get; set; }
        public bool MoveUp { get; set; }
        public bool MoveDown { get; set; }
        public bool IncreaseSpeed { get; set; }
        public bool DecreaseSpeed { get; set; }
        public bool ResetPosition { get; set; }
    }
}

using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace PingPong;

public class PingPongGame : Game<PingPongGame>
{
    #region Constructors
    public PingPongGame(string gameMode) : base("Ping Pong", 1500, 1000, Color.Black)
    {
        Task.Run(() =>
        {
            var delay = 320f;
            for (var i = 0; i < 11; i++)
            {
                Current.PlaySound("Resources/ball-hit.mp3");
                Thread.Sleep((int)MathF.Round(delay));
                delay *= 0.9f;
            }
        });
        
        Current.ShowSplashScreen("Resources/splash.png", 2500);

        Console.WriteLine("Welcome to Ping Pong!");

        GameObjects.Add(new Table());

        ScoreKeeper = new ScoreKeeper();
        GameObjects.Add(ScoreKeeper);

        Console.Clear();
        CLib.Focus();
        while (true)
        {
            if (gameMode == "s")
            {
                LeftPaddle = new LeftPaddleComputer(new Vector2(50, Current.WindowHeight / 2f), Color.Green);
                RightPaddle = new RightPaddle(new Vector2(Current.WindowWidth - 50, Current.WindowHeight / 2f), Color.Red);
                break;
            }
            if (gameMode == "m")
            {
                LeftPaddle = new LeftPaddle(new Vector2(50, Current.WindowHeight / 2f), Color.Green);
                RightPaddle = new RightPaddle(new Vector2(Current.WindowWidth - 50, Current.WindowHeight / 2f), Color.Red);
                break;
            }
            if (gameMode == "d")
            {
                LeftPaddle = new LeftPaddleComputer(new Vector2(50, Current.WindowHeight / 2f), Color.Green);
                RightPaddle = new RightPaddleComputer(new Vector2(Current.WindowWidth - 50, Current.WindowHeight / 2f), Color.Red);
                break;
            }
            if (gameMode == "m2")
            {
                Communicator = new Communicator();
                GameObjects.Add(Communicator);

                if (Communicator.AmPlayingLeft)
                {
                    LeftPaddle = new LeftPaddle(new Vector2(50, Current.WindowHeight / 2f), Color.Green);
                    RightPaddle = new RightPaddleRemoteComputer(new Vector2(Current.WindowWidth - 50, Current.WindowHeight / 2f), Color.Red);
                    
                    LeftPaddle.UpKey = KeyboardKey.Up;
                    LeftPaddle.DownKey = KeyboardKey.Down;
                    
                    break;
                }
                else
                {
                    LeftPaddle = new LeftPaddleRemoteComputer(new Vector2(50, Current.WindowHeight / 2f), Color.Green);
                    RightPaddle = new RightPaddle(new Vector2(Current.WindowWidth - 50, Current.WindowHeight / 2f), Color.Red);
                    
                    LeftPaddle.UpKey = KeyboardKey.Up;
                    LeftPaddle.DownKey = KeyboardKey.Down;
                    
                    break;
                }
            }
            Console.Write("Invalid Input. ");
        }
        GameObjects.Add(LeftPaddle);
        GameObjects.Add(RightPaddle);

        CLib.Unfocus();

        Ball = new Ball(Vector2.Zero).InitForServing(LeftPaddle);
        GameObjects.Add(Ball);
    }
    #endregion

    #region Properties
    public Paddle LeftPaddle { get; }
    public Paddle RightPaddle { get; }

    public Ball Ball { get; }

    public Communicator? Communicator { get; }

    public ScoreKeeper ScoreKeeper { get; }
    #endregion
}

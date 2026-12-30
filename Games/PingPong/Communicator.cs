using FSCSharp;
using PingPong.Api;
using PingPong.Api.ApiClient;
using PingPong.Api.ApiServer;
using Supermodel.ApiClient.Models;

namespace PingPong;

public class Communicator : GameObject
{
    #region Overrides

    public override void Update(float delta)
    {
        //do nothing
    }
    public override void PostUpdate(float delta)
    {
        if (HasToken)
        {
            //Console.WriteLine($"{DateTime.UtcNow.Ticks}: Sending update...");
            SendUpdate();
            HasToken = false;
        }
        else
        {
            if (LastUnprocessedTokenInput != null)
            {
                // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
                if (PingPongGame.Current.Ball != null && 
                    PingPongGame.Current.RightPaddle != null && 
                    PingPongGame.Current.LeftPaddle != null)
                {
                    if (LastUnprocessedTokenInput.BallServingState == Ball.Serving.None || PingPongGame.Current.Ball.ServingState == Ball.Serving.None)
                    {
                        PingPongGame.Current.Ball.ServingState = Ball.Serving.None;
                    }
                    else
                    {
                        PingPongGame.Current.Ball.ServingState = LastUnprocessedTokenInput.BallServingState;
                    }
            
                    PingPongGame.Current.Ball.Location = LastUnprocessedTokenInput.BallLocation.ToVector2();
                    PingPongGame.Current.Ball.Velocity = LastUnprocessedTokenInput.BallVelocity.ToVector2();

                    if (AmPlayingLeft) PingPongGame.Current.RightPaddle.Location = LastUnprocessedTokenInput.PaddleLocation.ToVector2();
                    else PingPongGame.Current.LeftPaddle.Location = LastUnprocessedTokenInput.PaddleLocation.ToVector2();
                }
                // ReSharper restore ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract

                HasToken = true;
                NoUpdatesDelta = 0;
                LastUnprocessedTokenInput = null;
            }
            else
            {
                NoUpdatesDelta += delta;
                if (AmPlayingLeft && NoUpdatesDelta > 0.25f) HasToken = true;
            }
        }
    }
    #endregion

    #region Methods
    public void ProcessRemoteUpdate(TokenInput input)
    {
        //Console.WriteLine($"{DateTime.UtcNow.Ticks}: Receiving update...");
        LastUnprocessedTokenInput = input;
    }
    public void SendUpdate()
    {
        var myPaddle = AmPlayingLeft ? PingPongGame.Current.LeftPaddle : PingPongGame.Current.RightPaddle;

        _ = WebApiDataContext.TokenAsync(new TokenInput
        {
            BallServingState = PingPongGame.Current.Ball.ServingState,
            BallLocation = PingPongGame.Current.Ball.Location.ToVector2AsClass(),
            BallVelocity = PingPongGame.Current.Ball.Velocity.ToVector2AsClass(),
            PaddleLocation = myPaddle.Location.ToVector2AsClass(),
        });
    }
    #endregion

    #region Properties
    public TokenInput? LastUnprocessedTokenInput { get; set; }

    public PingPongWebApiDataContext WebApiDataContext { get; } = new();
    private float NoUpdatesDelta { get; set; }
    
    public static bool AmPlayingLeft { get; set; }
    public static bool HasToken { get; set; }
    #endregion
}
